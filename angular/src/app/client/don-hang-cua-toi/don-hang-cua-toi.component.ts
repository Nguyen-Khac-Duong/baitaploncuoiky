import { watchOrders } from '../../shared/order-updates';
import { NhatKyHoatDongShop } from '../../shared/mo-hinh/du-lieu.model';
import { stages } from '../../shared/models/kd-express';
import { Component, inject, OnInit, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, ActivatedRoute, Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { XacThucService } from '../../he-thong/dich-vu/xac-thuc.service';
import { DonHang, ChiTietDonHang, DanhGiaSanPham, SanPham } from '../../shared/mo-hinh/du-lieu.model';
import { trichXuatThongBaoLoi } from '../../he-thong/tien-ich/loi-api.helper';

// NG-ZORRO Modules
import { NzRateModule } from 'ng-zorro-antd/rate';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzBadgeModule } from 'ng-zorro-antd/badge';
import { NzPopconfirmModule } from 'ng-zorro-antd/popconfirm';

export type TabTrangThaiDon = 'tat_ca' | 'cho_xu_ly' | 'dang_giao' | 'hoan_thanh' | 'da_huy' | 'tra_hang';

@Component({
  selector: 'app-don-hang-cua-toi',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    FormsModule,
    NzRateModule,
    NzModalModule,
    NzButtonModule,
    NzInputModule,
    NzSelectModule,
    NzBadgeModule,
    NzPopconfirmModule
  ],
  templateUrl: './don-hang-cua-toi.component.html',
  styleUrl: './don-hang-cua-toi.component.scss'
})
export class DonHangCuaToiComponent implements OnInit {
  private readonly orderUpdates = watchOrders(() => this.taiDanhSachDonHang());
  readonly duLieuService = inject(DuLieuService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly message = inject(NzMessageService);
  readonly xacThucService = inject(XacThucService);

  // === STATE QUẢN LÝ DANH SÁCH & BỘ LỌC TABS ===
  readonly stages = stages;
  readonly hienHet = signal<Record<string, boolean>>({});
  moRong(id: string): void { this.hienHet.update(old => ({ ...old, [id]: !old[id] })); }
  readonly lichSu = signal<Record<string, NhatKyHoatDongShop[]>>({});
  readonly loiHanhTrinh = signal('');
  xemHanhTrinh(id: string): void {
    this.loiHanhTrinh.set('');
    this.duLieuService.getNhatKyDonHang(id).subscribe({
      next: list => this.lichSu.update(old => ({ ...old, [id]: [...list].reverse() })),
      error: () => this.loiHanhTrinh.set(id)
    });
  }

  readonly tatCaDonHang = signal<DonHang[]>([]);
  readonly dangTaiDonHang = signal<boolean>(false);
  readonly tuKhoaTraCuu = signal<string>('');
  readonly tabHienTai = signal<TabTrangThaiDon>('tat_ca');

  // Đếm số lượng cho từng Tab (computed)
  readonly soLuongTatCa = computed(() => this.tatCaDonHang().length);
  readonly soLuongChoXuLy = computed(() => this.tatCaDonHang().filter(dh => dh.trangThai === 'cho_xu_ly').length);
  readonly soLuongDangGiao = computed(() => this.tatCaDonHang().filter(dh => dh.trangThai === 'dang_giao').length);
  readonly soLuongHoanThanh = computed(() => this.tatCaDonHang().filter(dh => dh.trangThai === 'hoan_thanh').length);
  readonly soLuongDaHuy = computed(() => this.tatCaDonHang().filter(dh => dh.trangThai === 'da_huy').length);
  readonly soLuongTraHang = computed(() => this.tatCaDonHang().filter(dh => ['yeu_cau_tra_hang', 'tra_hang', 'tu_choi_tra_hang'].includes(dh.trangThai)).length);

  // Danh sách hiển thị sau khi áp dụng Tab & Từ khóa tìm kiếm
  readonly danhSachHienThi = computed(() => {
    const tab = this.tabHienTai();
    const tuKhoa = this.tuKhoaTraCuu().trim().toLowerCase();
    let list = this.tatCaDonHang();

    // Lọc theo Tab trạng thái
    if (tab === 'cho_xu_ly') {
      list = list.filter(dh => dh.trangThai === 'cho_xu_ly');
    } else if (tab === 'dang_giao') {
      list = list.filter(dh => dh.trangThai === 'dang_giao');
    } else if (tab === 'hoan_thanh') {
      list = list.filter(dh => dh.trangThai === 'hoan_thanh');
    } else if (tab === 'da_huy') {
      list = list.filter(dh => dh.trangThai === 'da_huy');
    } else if (tab === 'tra_hang') {
      list = list.filter(dh => ['yeu_cau_tra_hang', 'tra_hang', 'tu_choi_tra_hang'].includes(dh.trangThai));
    }

    // Lọc theo từ khóa tìm kiếm
    if (tuKhoa) {
      list = list.filter(dh =>
        dh.maDon.toLowerCase().includes(tuKhoa) ||
        (dh.maDonTong && dh.maDonTong.toLowerCase().includes(tuKhoa)) ||
        (dh.tenCuaHang && dh.tenCuaHang.toLowerCase().includes(tuKhoa)) ||
        dh.chiTiet.some(ct => ct.tenSanPham.toLowerCase().includes(tuKhoa))
      );
    }

    return list;
  });

  // === QUẢN LÝ ĐÁNH GIÁ SẢN PHẨM ===
  readonly danhGiaMap = signal<Record<string, DanhGiaSanPham>>({});
  hienModalDanhGia: boolean = false;
  dangGuiDanhGia: boolean = false;
  dangUploadDanhGia: boolean = false;
  spDangDanhGia: { donHang: DonHang; chiTiet: ChiTietDonHang } | null = null;
  soSao: number = 5;
  noiDung: string = '';
  hinhAnh: string = '';

  // === QUẢN LÝ TRẢ HÀNG & HOÀN TIỀN ===
  hienModalTraHang: boolean = false;
  dangGuiTraHang: boolean = false;
  dangUploadTraHang: boolean = false;
  donHangDangTra: DonHang | null = null;
  lyDoTraHang: string = 'Hàng bị hư hỏng / móp méo khi nhận';
  ghiChuTraHang: string = '';
  hinhAnhTraHang: string = '';

  readonly danhSachLyDoTraHang = [
    'Hàng bị hư hỏng / móp méo khi nhận',
    'Giao sai sản phẩm / kích thước / màu sắc',
    'Sản phẩm kém chất lượng, không giống mô tả',
    'Thiếu phụ kiện / quà tặng kèm theo',
    'Khác (ghi rõ trong phần mô tả)'
  ];

  // === QUẢN LÝ HỦY ĐƠN HÀNG (CHO BUYER) ===
  hienModalHuyDon: boolean = false;
  dangHuyDon: boolean = false;
  donHangDangHuy: DonHang | null = null;
  lyDoHuyDon: string = 'Tôi muốn thay đổi địa chỉ nhận hàng';
  ghiChuHuyDon: string = '';
  phuongThucHoanTienHuy: 'KDpay' | 'NganHang' = 'NganHang';
  tenNganHangHoan: string = '';
  soTaiKhoanHoan: string = '';
  tenChuTaiKhoanHoan: string = '';

  readonly danhSachLyDoHuy = [
    'Tôi muốn thay đổi địa chỉ nhận hàng',
    'Tôi muốn đổi phương thức thanh toán / voucher',
    'Tìm thấy sản phẩm giá tốt hơn ở nơi khác',
    'Thời gian giao hàng dự kiến quá lâu',
    'Đổi ý không còn nhu cầu mua nữa',
    'Lý do khác'
  ];

  // === MODAL CHI TIẾT HÓA ĐƠN ĐƠN HÀNG ===
  hienModalChiTiet: boolean = false;
  donHangChiTiet: DonHang | null = null;

  // === MODAL XEM MÃ QR CHUYỂN KHOẢN (VIETQR) ===
  hienModalVietQR: boolean = false;
  donHangXemQR: DonHang | null = null;
  dangXacNhanThanhToan: boolean = false;

  xacNhanChuyenKhoanTrongDanhSach(dh: DonHang): void {
    const idCanXacNhan = dh.donHangTongId || dh.id;
    this.dangXacNhanThanhToan = true;
    this.duLieuService.xacNhanThanhToanVietQr(idCanXacNhan).subscribe({
      next: () => {
        this.dangXacNhanThanhToan = false;
        this.message.success('Đã xác nhận chuyển khoản thành công! Đơn hàng được cập nhật ĐÃ THANH TOÁN (0đ khi nhận hàng).');
        this.dongModalQR();
        this.taiDanhSachDonHang();
      },
      error: (err) => {
        this.dangXacNhanThanhToan = false;
        console.error('Lỗi xác nhận chuyển khoản:', err);
        this.message.error(trichXuatThongBaoLoi(err, 'Lỗi kết nối xác nhận thanh toán!'));
      }
    });
  }

  ngOnInit(): void {
    // Đọc query param nếu khách vừa đặt hàng từ giỏ hàng sang hoặc truyền tab
    this.route.queryParams.subscribe(params => {
      if (params['tab']) {
        const tab = params['tab'];
        if (['tat_ca', 'cho_xu_ly', 'dang_giao', 'hoan_thanh', 'da_huy', 'tra_hang'].includes(tab)) {
          this.tabHienTai.set(tab as TabTrangThaiDon);
        }
      }
      if (params['maDon']) {
        this.tuKhoaTraCuu.set(params['maDon']);
      } else if (params['sdt']) {
        this.tuKhoaTraCuu.set(params['sdt']);
      }

      this.taiDanhSachDonHang();
      this.taiDanhSachDanhGia();
    });
  }

  doiTab(tab: TabTrangThaiDon): void {
    this.tabHienTai.set(tab);
  }

  taiDanhSachDonHang(): void {
    const user = this.xacThucService.currentUser();
    this.dangTaiDonHang.set(true);

    this.duLieuService.getDonHangCuaKhachHang(user?.id, user?.soDienThoai).subscribe({
      next: (list) => {
        this.tatCaDonHang.set(list || []);
        for (const dh of list || []) if (this.lichSu()[dh.id]) this.xemHanhTrinh(dh.id);
        this.dangTaiDonHang.set(false);
      },
      error: (err) => {
        console.warn('Lỗi tải danh sách đơn hàng:', err);
        this.tatCaDonHang.set([]);
        this.dangTaiDonHang.set(false);
      }
    });
  }

  taiDanhSachDanhGia(): void {
    if (!this.xacThucService.currentUser()) return;
    this.duLieuService.getDanhSachDanhGiaCuaToi().subscribe({
      next: (list) => {
        const map: Record<string, DanhGiaSanPham> = {};
        for (const item of list) {
          map[`${item.donHangId}_${item.sanPhamId}`] = item;
        }
        this.danhGiaMap.set(map);
      },
      error: (e) => console.warn('Lỗi tải đánh giá cá nhân:', e)
    });
  }

  getDanhGia(donHangId: string, sanPhamId: string): DanhGiaSanPham | undefined {
    return this.danhGiaMap()[`${donHangId}_${sanPhamId}`];
  }

  xoaTraCuu(): void {
    this.tuKhoaTraCuu.set('');
  }

  // === 1. CHI TIẾT ĐƠN HÀNG ===
  moModalChiTiet(dh: DonHang): void {
    this.donHangChiTiet = dh;
    this.hienModalChiTiet = true;
  }

  dongModalChiTiet(): void {
    this.hienModalChiTiet = false;
    this.donHangChiTiet = null;
  }

  // === 2. HỦY ĐƠN HÀNG (DÀNH CHO BUYER KHI CHỜ XỬ LÝ) ===
  moModalHuyDon(dh: DonHang): void {
    this.donHangDangHuy = dh;
    this.lyDoHuyDon = this.danhSachLyDoHuy[0];
    this.ghiChuHuyDon = '';
    const hasKDpay = !!this.duLieuService.viKDpaySignal()?.daKichHoat;
    this.phuongThucHoanTienHuy = hasKDpay ? 'KDpay' : 'NganHang';
    this.tenNganHangHoan = '';
    this.soTaiKhoanHoan = '';
    this.tenChuTaiKhoanHoan = '';
    this.hienModalHuyDon = true;
  }

  xacNhanHuyDon(): void {
    if (!this.donHangDangHuy) return;

    const lyDoDayDu = this.ghiChuHuyDon.trim() 
      ? `${this.lyDoHuyDon} (${this.ghiChuHuyDon.trim()})` 
      : this.lyDoHuyDon;

    this.dangHuyDon = true;
    this.duLieuService.huyDonHang(
      this.donHangDangHuy.id,
      lyDoDayDu,
      this.phuongThucHoanTienHuy,
      this.tenNganHangHoan || undefined,
      this.soTaiKhoanHoan || undefined,
      this.tenChuTaiKhoanHoan || undefined
    ).subscribe({
      next: () => {
        this.dangHuyDon = false;
        this.hienModalHuyDon = false;
        this.message.success('Đã hủy đơn hàng thành công. Sản phẩm đã được hoàn lại về kho!');
        this.taiDanhSachDonHang();
      },
      error: (err) => {
        this.dangHuyDon = false;
        this.message.error(trichXuatThongBaoLoi(err, 'Lỗi hủy đơn hàng! Vui lòng thử lại.'));
      }
    });
  }

  // === 3. XÁC NHẬN ĐÃ NHẬN ĐƯỢC HÀNG (KHI ĐANG GIAO) ===
  xacNhanDaNhanHang(dh: DonHang): void {
    this.duLieuService.xacNhanDaNhanHang(dh.id).subscribe({
      next: (donCapNhat) => {
        this.message.success('Cảm ơn bạn đã xác nhận nhận hàng thành công!');
        this.taiDanhSachDonHang();

        // Tự động mở modal đánh giá cho sản phẩm đầu tiên trong đơn
        if (donCapNhat.chiTiet && donCapNhat.chiTiet.length > 0) {
          this.moModalDanhGia(donCapNhat, donCapNhat.chiTiet[0]);
        }
      },
      error: (err) => {
        this.message.error(trichXuatThongBaoLoi(err, 'Lỗi xác nhận nhận hàng!'));
      }
    });
  }

  // === 4. MUA LẠI ĐƠN HÀNG (RE-ORDER) ===
  muaLai(dh: DonHang): void {
    if (!dh.chiTiet || dh.chiTiet.length === 0) {
      this.message.warning('Không tìm thấy sản phẩm nào trong đơn hàng để mua lại!');
      return;
    }

    let daThem = 0;
    const danhSachSpKho = this.duLieuService.sanPhamListSignal();

    for (const item of dh.chiTiet) {
      // Tìm sản phẩm gốc trong kho nếu có
      const spGoc = danhSachSpKho.find((s: SanPham) => s.id === item.sanPhamId);
      const spDeThem: SanPham = spGoc || {
        id: item.sanPhamId,
        maSp: 'SP-REORDER',
        ten: item.tenSanPham,
        gia: item.donGia,
        soLuongTon: 999,
        danhMuc: 'Công nghệ',
        hinhAnh: item.hinhAnh,
        ngayTao: new Date().toISOString(),
        cuaHangId: dh.cuaHangId,
        tenCuaHang: dh.tenCuaHang
      };

      const ok = this.duLieuService.themVaoGioHang(spDeThem, item.soLuong);
      if (ok) daThem++;
    }

    if (daThem > 0) {
      this.message.success(`Đã thêm ${daThem} sản phẩm từ đơn hàng #${dh.maDon} vào giỏ hàng!`);
      this.router.navigate(['/gio-hang']);
    }
  }

  // === 5. XEM MÃ QR CHUYỂN KHOẢN (VIETQR) ===
  getQrBankName(dh: DonHang): string {
    return dh.tenNganHang || 'MBBank (Ngân Hàng Quân Đội)';
  }

  getQrAccountNo(dh: DonHang): string {
    return dh.soTaiKhoanNganHang || '19008888KD';
  }

  getQrAccountName(dh: DonHang): string {
    return dh.tenChuTaiKhoan || (dh.tenCuaHang ? `SHOP ${dh.tenCuaHang.toUpperCase()}` : 'VI TRUNG GIAN SAN KD (ESCROW)');
  }

  getQrImageUrl(dh: DonHang): string {
    const acc = this.getQrAccountNo(dh);
    const name = encodeURIComponent(this.getQrAccountName(dh));
    return `https://img.vietqr.io/image/MB-${acc}-compact2.png?amount=${dh.tongTien}&addInfo=${encodeURIComponent(dh.maDon)}&accountName=${name}`;
  }

  moModalQR(dh: DonHang): void {
    this.donHangXemQR = dh;
    this.hienModalVietQR = true;
  }

  dongModalQR(): void {
    this.hienModalVietQR = false;
    this.donHangXemQR = null;
  }

  saoChep(text: string, loai: string): void {
    if (typeof navigator !== 'undefined' && navigator.clipboard) {
      navigator.clipboard.writeText(text).then(() => {
        this.message.success(`Đã sao chép ${loai}!`);
      });
    }
  }

  // === 6. ĐÁNH GIÁ SẢN PHẨM ===
  choPhepDanhGia(trangThai: string): boolean {
    return trangThai === 'hoan_thanh' || 
           trangThai === 'dang_giao' || 
           trangThai === 'tra_hang' || 
           trangThai === 'yeu_cau_tra_hang' || 
           trangThai === 'tu_choi_tra_hang';
  }

  moModalDanhGia(dh: DonHang, item: ChiTietDonHang): void {
    this.spDangDanhGia = { donHang: dh, chiTiet: item };
    this.soSao = 5;
    this.noiDung = '';
    this.hinhAnh = '';
    this.hienModalDanhGia = true;
  }

  onFileSelectedDanhGia(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (!input.files || input.files.length === 0) return;
    const file = input.files[0];
    if (file.size > 10 * 1024 * 1024) {
      this.message.warning('Dung lượng ảnh tối đa là 10MB!');
      return;
    }
    this.dangUploadDanhGia = true;
    this.duLieuService.uploadHinhAnh(file).subscribe({
      next: (res) => {
        this.dangUploadDanhGia = false;
        this.hinhAnh = res.url;
        this.message.success('Tải ảnh thực tế thành công!');
      },
      error: (err) => {
        this.dangUploadDanhGia = false;
        this.message.error(trichXuatThongBaoLoi(err, 'Lỗi tải ảnh lên máy chủ!'));
      }
    });
  }

  guiDanhGia(): void {
    if (!this.spDangDanhGia) return;
    if (!this.noiDung.trim()) {
      this.message.warning('Vui lòng nhập nội dung đánh giá sản phẩm!');
      return;
    }

    this.dangGuiDanhGia = true;
    this.duLieuService.taoDanhGia({
      sanPhamId: this.spDangDanhGia.chiTiet.sanPhamId,
      donHangId: this.spDangDanhGia.donHang.id,
      soSao: this.soSao,
      noiDung: this.noiDung.trim(),
      hinhAnh: this.hinhAnh.trim() || undefined
    }).subscribe({
      next: () => {
        this.dangGuiDanhGia = false;
        this.hienModalDanhGia = false;
        this.message.success('Cảm ơn bạn đã gửi đánh giá sản phẩm!');
        this.taiDanhSachDanhGia();
      },
      error: (err) => {
        this.dangGuiDanhGia = false;
        this.message.error(trichXuatThongBaoLoi(err, 'Lỗi gửi đánh giá sản phẩm!'));
      }
    });
  }

  // === 7. TRẢ HÀNG & HOÀN TIỀN ===
  choPhepTraHang(trangThai: string): boolean {
    return trangThai === 'hoan_thanh' || trangThai === 'dang_giao';
  }

  conHanTraHang(dh: DonHang): boolean {
    if (dh.trangThai !== 'hoan_thanh') return false;
    const moc = dh.thoiGianGiao || dh.lastModificationTime || dh.ngayTao;
    if (!moc) return false;
    const diffDays = (Date.now() - new Date(moc).getTime()) / (1000 * 60 * 60 * 24);
    return diffDays <= 7;
  }

  moModalTraHang(dh: DonHang): void {
    this.donHangDangTra = dh;
    this.lyDoTraHang = this.danhSachLyDoTraHang[0];
    this.ghiChuTraHang = '';
    this.hinhAnhTraHang = '';
    this.hienModalTraHang = true;
  }

  onFileSelectedTraHang(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (!input.files || input.files.length === 0) return;
    const file = input.files[0];
    if (file.size > 10 * 1024 * 1024) {
      this.message.warning('Dung lượng ảnh tối đa là 10MB!');
      return;
    }
    this.dangUploadTraHang = true;
    this.duLieuService.uploadHinhAnh(file).subscribe({
      next: (res) => {
        this.dangUploadTraHang = false;
        this.hinhAnhTraHang = res.url;
        this.message.success('Tải ảnh bằng chứng thành công!');
      },
      error: (err) => {
        this.dangUploadTraHang = false;
        this.message.error(trichXuatThongBaoLoi(err, 'Lỗi tải ảnh lên máy chủ!'));
      }
    });
  }

  guiYeuCauTraHang(): void {
    if (!this.donHangDangTra) return;
    if (!this.lyDoTraHang.trim()) {
      this.message.warning('Vui lòng chọn hoặc nhập lý do hoàn trả hàng!');
      return;
    }

    this.dangGuiTraHang = true;
    this.duLieuService.yeuCauTraHang(this.donHangDangTra.id, {
      lyDoTraHang: this.lyDoTraHang,
      ghiChuTraHang: this.ghiChuTraHang.trim() || undefined,
      hinhAnhTraHang: this.hinhAnhTraHang.trim() || undefined
    }).subscribe({
      next: () => {
        this.dangGuiTraHang = false;
        this.hienModalTraHang = false;
        this.message.success('Đã gửi yêu cầu trả hàng & hoàn tiền! Shop sẽ sớm xử lý cho bạn.');
        this.taiDanhSachDonHang();
      },
      error: (err) => {
        this.dangGuiTraHang = false;
        this.message.error(trichXuatThongBaoLoi(err, 'Lỗi gửi yêu cầu trả hàng!'));
      }
    });
  }

  // === TIỆN ÍCH HIỂN THỊ ===
  formatTien(gia: number | undefined | null): string {
    const val = Number(gia || 0);
    return new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(isNaN(val) ? 0 : val);
  }

  layTenTrangThai(trangThai: string): string {
    const mapTrangThai: Record<string, string> = {
      cho_xu_ly: 'Chờ xác nhận',
      cho_lay_hang: 'Chờ ĐVVC lấy hàng',
      dang_giao: 'Đang vận chuyển',
      hoan_thanh: 'Giao thành công',
      da_huy: 'Đã hủy',
      yeu_cau_tra_hang: 'Chờ duyệt trả hàng',
      tra_hang: 'Đã hoàn tiền & trả hàng',
      tu_choi_tra_hang: 'Từ chối trả hàng'
    };
    return mapTrangThai[trangThai] || trangThai;
  }
}
