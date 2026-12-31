import { AnhKienComponent } from '../../shared/anh-kien.component';
import { watchOrders } from '../../shared/order-updates';
import { BangKeComponent } from '../../shared/bang-ke.component';
import { stages } from '../../shared/models/kd-express';
import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';


import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { SellerStateService } from '../services/seller-state.service';
import { layThongTinVaiTroLog } from '../services/nhat-ky-helper';
import { DonHang, NhatKyHoatDongShop, TrangThaiDonHang } from '../../shared/mo-hinh/du-lieu.model';
import { trichXuatThongBaoLoi } from '../../he-thong/tien-ich/loi-api.helper';

@Component({
  selector: 'app-seller-don-hang',
  standalone: true,
  imports: [AnhKienComponent,BangKeComponent,
    CommonModule,
    FormsModule,
    NzTableModule,
    NzTagModule,
    NzButtonModule,
    NzIconModule,
    NzModalModule,
    NzInputModule,
    NzCheckboxModule,

  ],
  templateUrl: './seller-don-hang.component.html',
  styleUrl: './seller-don-hang.component.scss'
})
export class SellerDonHangComponent implements OnInit {
  private readonly orderUpdates = watchOrders(() => this.taiDanhSach());
  private readonly duLieuService = inject(DuLieuService);
  readonly sellerState = inject(SellerStateService);
  private readonly route = inject(ActivatedRoute);
  readonly stages = stages;
  readonly dangDieuPhoi = signal(false);

  dieuPhoi(dh: DonHang, action: string, amount = 0, orders = [dh]): void {
    if (this.dangDieuPhoi()) return;
    this.dangDieuPhoi.set(true);
    this.duLieuService.dieuPhoi(orders, action, amount).subscribe({
      next: () => {
        this.dangDieuPhoi.set(false);
        this.message.success('Đã cập nhật vận đơn');
        this.taiDanhSach();
      },
      error: (err: unknown) => {
        this.dangDieuPhoi.set(false);
        this.message.error(trichXuatThongBaoLoi(err, 'Không thể cập nhật vận đơn'));
      }
    });
  }

  private readonly message = inject(NzMessageService);

  readonly danhSach = signal<DonHang[]>([]);
  readonly dangTai = signal<boolean>(true);
  readonly tabLoc = signal<string>('all');
  readonly tuKhoa = signal<string>('');

  readonly danhSachLoc = computed(() => {
    const tab = this.tabLoc();
    const kw = this.tuKhoa().trim().toLowerCase();

    return this.danhSach().filter(dh => {
      let matchTab = true;
      if (tab === 'da_huy_tra') {
        matchTab = dh.trangThai === 'da_huy' || dh.trangThai === 'tra_hang' || dh.trangThai === 'tu_choi_tra_hang';
      } else if (tab !== 'all') {
        matchTab = dh.trangThai === tab;
      }

      const matchKw = !kw ||
        dh.maDon.toLowerCase().includes(kw) ||
        (dh.maVanDon || '').toLowerCase().includes(kw) ||
        dh.tenKhachHang.toLowerCase().includes(kw) ||
        (dh.soDienThoai || '').includes(kw);

      return matchTab && matchKw;
    });
  });

  readonly selectedIds = signal<Set<string>>(new Set());
  readonly donViVanChuyenMacDinh = 'KDExpress';
  dangTaoVanDon = false;
  dangGiaLapWebhook = false;

  readonly soDonChoXuLyDaChon = computed(() => {
    const ids = this.selectedIds();
    return this.danhSach().filter(dh => ids.has(dh.id) && dh.trangThai === 'cho_xu_ly').length;
  });

  isAllChecked(data: readonly DonHang[]): boolean {
    return data.length > 0 && data.every(dh => this.selectedIds().has(dh.id));
  }

  isIndeterminate(data: readonly DonHang[]): boolean {
    const selectedCount = data.filter(dh => this.selectedIds().has(dh.id)).length;
    return selectedCount > 0 && selectedCount < data.length;
  }

  onAllChecked(data: readonly DonHang[], checked: boolean): void {
    this.selectedIds.update(set => {
      const next = new Set(set);
      data.forEach(dh => {
        if (checked) next.add(dh.id);
        else next.delete(dh.id);
      });
      return next;
    });
  }

  onItemChecked(id: string, checked: boolean): void {
    this.selectedIds.update(set => {
      const next = new Set(set);
      if (checked) next.add(id);
      else next.delete(id);
      return next;
    });
  }

  boChonTatCa(): void {
    this.selectedIds.set(new Set());
  }

  taoVanDonDonLe(dh: DonHang): void {
    this.dangTaoVanDon = true;
    this.duLieuService.taoVanDonHangLoat({
      donHangIds: [dh.id],
      donViVanChuyen: this.donViVanChuyenMacDinh
    }).subscribe({
      next: (res) => {
        this.dangTaoVanDon = false;
        const mvd = res[0]?.maVanDon || '';
        this.message.success(`Đã tạo vận đơn ${this.donViVanChuyenMacDinh}: ${mvd}`);
        this.taiDanhSach();
      },
      error: (err) => {
        this.dangTaoVanDon = false;
        this.message.error(trichXuatThongBaoLoi(err, 'Không thể tạo vận đơn!'));
      }
    });
  }

  taoVanDonHangLoat(): void {
    const ids = this.danhSach()
      .filter(dh => this.selectedIds().has(dh.id) && dh.trangThai === 'cho_xu_ly')
      .map(dh => dh.id);
    if (ids.length === 0) return;

    this.dangTaoVanDon = true;
    this.duLieuService.taoVanDonHangLoat({
      donHangIds: ids,
      donViVanChuyen: this.donViVanChuyenMacDinh
    }).subscribe({
      next: (res) => {
        this.dangTaoVanDon = false;
        this.boChonTatCa();
        this.message.success(`Đã tạo thành công ${res.length} mã vận đơn ${this.donViVanChuyenMacDinh}!`);
        this.taiDanhSach();
      },
      error: (err) => {
        this.dangTaoVanDon = false;
        this.message.error(trichXuatThongBaoLoi(err, 'Lỗi tạo vận đơn hàng loạt!'));
      }
    });
  }

  xuatFileCsvDvvc(): void {
    const ids = this.selectedIds();
    const candidates = ids.size > 0
      ? this.danhSach().filter(dh => ids.has(dh.id))
      : this.danhSach().filter(dh => dh.trangThai === 'cho_xu_ly' || dh.trangThai === 'cho_lay_hang');

    const list = candidates.filter(dh => dh.trangThai === 'cho_xu_ly' &&
      (dh.phuongThucThanhToan === 'COD' || dh.daThanhToan));
    if (list.length !== candidates.length) {
      this.message.warning(`Bỏ qua ${candidates.length - list.length} đơn. Kiểm tra trạng thái đơn và xác nhận thanh toán trước khi xuất.`);
      if (!list.length) return;
    }
    if (list.length === 0) {
      this.message.warning('Không có đơn hàng nào để xuất file CSV!');
      return;
    }

    const esc = (v: string | number | undefined | null): string => {
      const s = String(v ?? '').replace(/"/g, '""');
      return `"${s}"`;
    };

    const header = ['MaDonHang', 'MaVanDon', 'DVVC', 'TenNguoiNhan', 'SDT', 'DiaChi', 'SanPham', 'TongSL', 'TienThuHoCOD', 'GhiChu'];
    const rows = list.map(dh => {
      const spText = dh.chiTiet.map(ct => `${ct.tenSanPham} x${ct.soLuong}`).join('; ');
      const tongSl = dh.chiTiet.reduce((sum, ct) => sum + ct.soLuong, 0);
      const cod = dh.phuongThucThanhToan === 'COD' ? dh.tongTien : 0;
      return [
        esc(dh.maDon),
        esc(dh.maVanDon || ''),
        esc(dh.donViVanChuyen || this.donViVanChuyenMacDinh),
        esc(dh.tenKhachHang),
        esc(dh.soDienThoai),
        esc(dh.diaChi),
        esc(spText),
        esc(tongSl),
        esc(cod),
        esc(dh.ghiChu || '')
      ].join(',');
    });

    const csvContent = '\uFEFF' + [header.join(','), ...rows].join('\r\n');
    const blob = new Blob([csvContent], { type: 'text/csv;charset=utf-8;' });
    const url = URL.createObjectURL(blob);
    const fileName = `don-hang-gui-dvvc-${new Date().toISOString().slice(0, 10)}.csv`;
    const a = document.createElement('a');
    a.href = url;
    a.download = fileName;
    a.click();
    URL.revokeObjectURL(url);

    this.duLieuService.ghiNhanXuatCsv({
      donHangIds: list.map(dh => dh.id),
      donViVanChuyen: this.donViVanChuyenMacDinh,
      tenFile: fileName
    }).subscribe({
      next: () => {
        this.taiDanhSach();
      },
      error: () => {
        // Không chặn trải nghiệm tải CSV nếu ghi log tạm thời lỗi
      }
    });

    this.message.success(`Đã xuất & ghi nhận chốt ${list.length} đơn ra file CSV! Hãy upload lên Web Bưu Cục ĐVVC (/van-chuyen).`);
  }

  giaLapWebhook(dh: DonHang, suKien: 'PICKED_UP' | 'DELIVERED' | 'DELIVERY_FAILED'): void {
    if (!dh.maVanDon) {
      this.message.warning('Đơn hàng này chưa có Mã vận đơn!');
      return;
    }

    this.dangGiaLapWebhook = true;
    this.duLieuService.xuLyWebhookVanChuyen({
      maVanDon: dh.maVanDon,
      suKien
    }).subscribe({
      next: () => {
        this.dangGiaLapWebhook = false;
        const msgMap: Record<string, string> = {
          PICKED_UP: `KDExpress đã lấy hàng cho vận đơn ${dh.maVanDon} -> Đang giao hàng!`,
          DELIVERED: `Webhook Giao thành công ${dh.maVanDon} -> Đã quyết toán Escrow vào ví Shop!`,
          DELIVERY_FAILED: `Webhook Giao thất bại ${dh.maVanDon} -> Đã hoàn kho và hủy đơn!`
        };
        this.message.success(msgMap[suKien]);
        this.taiDanhSach();
        this.sellerState.taiDuLieuPhu();
      },
      error: (err) => {
        this.dangGiaLapWebhook = false;
        this.message.error(trichXuatThongBaoLoi(err, 'Lỗi giả lập Webhook vận chuyển!'));
      }
    });
  }

  demTrangThai(trangThai: string): number {
    return this.danhSach().filter(x => x.trangThai === trangThai).length;
  }

  demHuyTra(): number {
    return this.danhSach().filter(x => x.trangThai === 'da_huy' || x.trangThai === 'tra_hang' || x.trangThai === 'tu_choi_tra_hang').length;
  }

  // Chi tiết đơn hàng & Nhật ký xử lý
  hienModalChiTiet: boolean = false;
  dhChiTiet: DonHang | null = null;
  readonly nhatKyDonHang = signal<NhatKyHoatDongShop[]>([]);
  readonly dangTaiNhatKy = signal<boolean>(false);
  readonly layThongTinVaiTroLog = layThongTinVaiTroLog;

  moModalChiTiet(dh: DonHang): void {
    this.dhChiTiet = dh;
    this.hienModalChiTiet = true;
    this.taiNhatKyDonHang(dh.id);
  }

  taiNhatKyDonHang(donHangId: string): void {
    this.dangTaiNhatKy.set(true);
    this.nhatKyDonHang.set([]);
    this.duLieuService.getNhatKyDonHang(donHangId).subscribe({
      next: (logs) => {
        this.nhatKyDonHang.set(logs);
        this.dangTaiNhatKy.set(false);
      },
      error: (err) => {
        this.dangTaiNhatKy.set(false);
        this.message.error(trichXuatThongBaoLoi(err, 'Không thể tải nhật ký đơn hàng!'));
      }
    });
  }

  // Xử lý hoàn trả
  hienModalDuyet: boolean = false;
  dhDangXetDuyet: DonHang | null = null;
  noiDungPhanHoiShop: string = '';
  dangXuLyTraHang: boolean = false;

  ngOnInit(): void {
    this.route.queryParamMap.subscribe(params => {
      const tab = params.get('tab');
      if (tab) {
        this.tabLoc.set(tab);
      }
    });
    this.taiDanhSach();
  }

  taiDanhSach(): void {
    this.dangTai.set(true);
    this.duLieuService.getMyStoreOrders().subscribe({
      next: (orders) => {
        this.danhSach.set(orders);
        this.dangTai.set(false);
      },
      error: (err) => {
        this.dangTai.set(false);
        this.message.error(trichXuatThongBaoLoi(err, 'Lỗi nạp danh sách đơn hàng!'));
      }
    });
  }

  moModalDuyetTraHang(dh: DonHang): void {
    this.dhDangXetDuyet = dh;
    this.noiDungPhanHoiShop = 'Shop đã tiếp nhận và đồng ý hoàn tiền cho bạn. Đơn vị vận chuyển sẽ liên hệ để thu hồi sản phẩm ạ.';
    this.hienModalDuyet = true;
  }

  kiemDinh(dh: DonHang, banLai: boolean): void {
    if (this.dangXuLyTraHang || !confirm(banLai
      ? 'Đã nhận hàng, nhập lại kho và hoàn tiền khách?'
      : 'Đã nhận hàng, hoàn tiền khách và giữ hàng ngoài tồn bán?')) return;
    this.dangXuLyTraHang = true;
    this.duLieuService.xuLyTraHang(dh.id, { dongY: true, banLai,
      phanHoi: banLai ? 'Hàng bán lại được' : 'Không nhập lại tồn bán' }).subscribe({
      next: () => {
        this.dangXuLyTraHang = false;
        this.message.success('Đã kiểm định và ghi nhận khoản hoàn theo nguồn thanh toán');
        this.taiDanhSach();
        this.sellerState.taiDuLieuPhu();
      },
      error: (err: unknown) => {
        this.dangXuLyTraHang = false;
        this.message.error(trichXuatThongBaoLoi(err, 'Không thể xác nhận kiểm định'));
      }
    });
  }

  xacNhanXuLyTraHang(dongY: boolean): void {
    if (!this.dhDangXetDuyet) return;

    const actionText = dongY ? 'chấp nhận trả hàng và hoàn tiền' : 'từ chối yêu cầu trả hàng';
    if (!confirm(`Bạn có chắc chắn muốn ${actionText} cho đơn #${this.dhDangXetDuyet.maDon}?`)) {
      return;
    }

    this.dangXuLyTraHang = true;
    this.duLieuService.xuLyTraHang(this.dhDangXetDuyet.id, {
      dongY,
      phanHoi: this.noiDungPhanHoiShop.trim() || undefined
    }).subscribe({
      next: () => {
        this.dangXuLyTraHang = false;
        this.hienModalDuyet = false;
        this.message.success(dongY ? 'Đã duyệt thu hồi. Chờ nhận và kiểm định hàng trước khi hoàn tiền.' : 'Đã từ chối yêu cầu trả hàng.');
        this.taiDanhSach();
        this.sellerState.taiDuLieuPhu();
      },
      error: (err) => {
        this.dangXuLyTraHang = false;
        this.message.error(trichXuatThongBaoLoi(err, 'Lỗi xử lý yêu cầu hoàn trả!'));
      }
    });
  }

  chuyenTrangThai(dh: DonHang, trangThaiMoi: TrangThaiDonHang): void {
    const textConfirm = trangThaiMoi === 'dang_giao'
      ? `Xác nhận bạn đã đóng gói và gửi đơn hàng #${dh.maDon} cho đơn vị vận chuyển?`
      : (trangThaiMoi === 'hoan_thanh'
        ? `Xác nhận giao thành công đơn #${dh.maDon}? Tiền bán hàng sẽ được quyết toán vào Số Dư Khả Dụng của bạn!`
        : `Bạn có chắc chắn muốn hủy đơn hàng #${dh.maDon}? Hàng sẽ được hoàn kho.`);

    if (!confirm(textConfirm)) return;

    this.duLieuService.doiTrangThaiDonHang(dh.id, trangThaiMoi).subscribe({
      next: () => {
        this.message.success(`Đã cập nhật trạng thái đơn #${dh.maDon} thành công!`);
        this.taiDanhSach();
        this.sellerState.taiDuLieuPhu();
      },
      error: (err) => this.message.error(trichXuatThongBaoLoi(err, 'Lỗi đổi trạng thái đơn hàng!'))
    });
  }

  formatTien(gia: number | undefined | null): string {
    return new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(gia || 0);
  }

  layTenTrangThai(trangThai: string): string {
    const map: Record<string, string> = {
      cho_xu_ly: 'Chờ xử lý',
      cho_lay_hang: 'Chờ ĐVVC lấy hàng',
      dang_giao: 'Đang giao hàng',
      hoan_thanh: 'Hoàn thành',
      da_huy: 'Đã hủy',
      yeu_cau_tra_hang: 'Chờ Duyệt Trả Hàng',
      tra_hang: 'Đã Hoàn Tiền',
      tu_choi_tra_hang: 'Từ Chối Trả Hàng'
    };
    return map[trangThai] || trangThai;
  }

  layMauTrangThai(trangThai: string): string {
    switch (trangThai) {
      case 'cho_xu_ly': return 'processing';
      case 'cho_lay_hang': return 'cyan';
      case 'dang_giao': return 'warning';
      case 'hoan_thanh': return 'success';
      case 'da_huy': return 'error';
      case 'yeu_cau_tra_hang': return 'magenta';
      case 'tra_hang': return 'purple';
      case 'tu_choi_tra_hang': return 'error';
      default: return 'default';
    }
  }
}
