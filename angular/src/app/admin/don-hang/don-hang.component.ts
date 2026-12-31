import { BangKeComponent } from '../../shared/bang-ke.component';
import { NzPopconfirmModule } from 'ng-zorro-antd/popconfirm';
import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormControl, ReactiveFormsModule, FormsModule } from '@angular/forms';
import { Observable, combineLatest } from 'rxjs';
import { map, startWith } from 'rxjs/operators';
import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { CuaHang, DonHang, NhatKyHoatDongShop, TrangThaiDonHang } from '../../shared/mo-hinh/du-lieu.model';
import { layThongTinVaiTroLog } from '../../seller/services/nhat-ky-helper';
import { trichXuatThongBaoLoi } from '../../he-thong/tien-ich/loi-api.helper';

// NG-ZORRO Modules
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzBadgeModule } from 'ng-zorro-antd/badge';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzTooltipModule } from 'ng-zorro-antd/tooltip';
import { NzCardModule } from 'ng-zorro-antd/card';
import { NzSpaceModule } from 'ng-zorro-antd/space';
import { NzDescriptionsModule } from 'ng-zorro-antd/descriptions';
import { NzMessageService } from 'ng-zorro-antd/message';

@Component({
  selector: 'app-don-hang',
  standalone: true,
  imports: [NzPopconfirmModule, BangKeComponent,
    CommonModule,
    ReactiveFormsModule,
    FormsModule,
    NzTableModule,
    NzButtonModule,
    NzInputModule,
    NzSelectModule,
    NzModalModule,
    NzTagModule,
    NzBadgeModule,
    NzIconModule,
    NzTooltipModule,
    NzCardModule,
    NzSpaceModule,
    NzDescriptionsModule,
  ],
  templateUrl: './don-hang.component.html',
  styleUrl: './don-hang.component.scss'
})
export class DonHangComponent implements OnInit {
  private readonly duLieuService = inject(DuLieuService);
  private readonly msg = inject(NzMessageService);

  readonly searchControl = new FormControl<string>('', { nonNullable: true });
  readonly statusFilterControl = new FormControl<string>('all', { nonNullable: true });
  readonly shopFilterControl = new FormControl<string>('all', { nonNullable: true });

  readonly dangHoan = signal(false);
  thuLaiPhiHoan(dh: DonHang): void {
    if (this.dangHoan() || dh.benChiuPhiHoan !== 'PLATFORM') return;
    this.dangHoan.set(true);
    this.duLieuService.dieuPhoi([dh], 'FEE_SHOP').subscribe({
      next: () => {
        this.dangHoan.set(false);
        this.duLieuService.taiLaiDonHangAdmin();
        this.msg.success('Sàn đã thu lại phí hoàn từ shop.');
      },
      error: (err: unknown) => {
        this.dangHoan.set(false);
        this.msg.error(trichXuatThongBaoLoi(err, 'Không thể thu lại phí hoàn'));
      }
    });
  }

  xacNhanHoan(dh: DonHang): void {
    if (this.dangHoan() || dh.trangThaiHoanTien !== 'CANCEL_BANK_PENDING') return;
    this.dangHoan.set(true);
    this.duLieuService.dieuPhoi([dh], 'CANCEL_REFUND', dh.tongTien).subscribe({
      next: () => {
        this.dangHoan.set(false);
        this.duLieuService.taiLaiDonHangAdmin();
        this.msg.success('Đã ghi nhận hoàn tiền đơn hủy');
      },
      error: (err: unknown) => {
        this.dangHoan.set(false);
        this.msg.error(trichXuatThongBaoLoi(err, 'Không thể ghi nhận hoàn tiền'));
      }
    });
  }

  readonly danhSachShop = signal<CuaHang[]>([]);
  readonly nhatKyDonHang = signal<NhatKyHoatDongShop[]>([]);
  readonly dangTaiNhatKy = signal<boolean>(false);
  readonly layThongTinVaiTroLog = layThongTinVaiTroLog;

  donHangHienThi$!: Observable<DonHang[]>;
  donHangChiTiet: DonHang | null = null;
  hienModalChiTiet: boolean = false;

  readonly danhSachTrangThai: { key: TrangThaiDonHang | 'all'; label: string }[] = [
    { key: 'all', label: 'Tất cả trạng thái' },
    { key: 'cho_xu_ly', label: 'Chờ xử lý' },
    { key: 'cho_lay_hang', label: 'Chờ lấy hàng' },
    { key: 'dang_giao', label: 'Đang giao' },
    { key: 'hoan_thanh', label: 'Hoàn thành' },
    { key: 'yeu_cau_tra_hang', label: 'Chờ duyệt trả' },
    { key: 'tra_hang', label: 'Đã hoàn tiền' },
    { key: 'da_huy', label: 'Đã hủy' }
  ];

  compareTongTien = (a: DonHang, b: DonHang): number => a.tongTien - b.tongTien;

  ngOnInit(): void {
    this.duLieuService.taiLaiDonHangAdmin();
    this.duLieuService.getDanhSachCuaHang().subscribe({
      next: (res) => this.danhSachShop.set(res?.items || []),
      error: () => {}
    });

    const search$ = this.searchControl.valueChanges.pipe(startWith(''));
    const status$ = this.statusFilterControl.valueChanges.pipe(startWith('all'));
    const shop$ = this.shopFilterControl.valueChanges.pipe(startWith('all'));

    this.donHangHienThi$ = combineLatest([
      this.duLieuService.getDanhSachDonHang(),
      search$,
      status$,
      shop$
    ]).pipe(
      map(([danhSach, tuKhoa, trangThai, shopId]) => {
        const kw = tuKhoa.trim().toLowerCase();
        return danhSach.filter(dh => {
          const matchTuKhoa = !kw ||
            dh.maDon.toLowerCase().includes(kw) ||
            (dh.maVanDon || '').toLowerCase().includes(kw) ||
            (dh.tenCuaHang || '').toLowerCase().includes(kw) ||
            dh.tenKhachHang.toLowerCase().includes(kw) ||
            (dh.soDienThoai || '').includes(kw);
          const matchTrangThai = trangThai === 'all' || dh.trangThai === trangThai;
          const matchShop = shopId === 'all' || dh.cuaHangId === shopId;
          return matchTuKhoa && matchTrangThai && matchShop;
        });
      })
    );
  }

  doiTrangThai(dh: DonHang, trangThaiMoi: string): void {
    if (dh.trangThai === 'hoan_thanh' || dh.trangThai === 'da_huy') {
      this.msg.warning(`Đơn hàng #${dh.maDon} đã ở trạng thái kết thúc, không thể thay đổi.`);
      return;
    }
    this.duLieuService.doiTrangThaiDonHang(dh.id, trangThaiMoi as TrangThaiDonHang).subscribe({
      next: () => {
        this.msg.success(`Đã cập nhật trạng thái đơn #${dh.maDon} sang "${this.layTenTrangThai(trangThaiMoi as TrangThaiDonHang)}"`);
      },
      error: (err) => {
        const msg = trichXuatThongBaoLoi(err, 'Có lỗi xảy ra khi đổi trạng thái đơn hàng!');
        this.msg.error(msg);
      }
    });
  }

  xemChiTiet(dh: DonHang): void {
    this.donHangChiTiet = dh;
    this.hienModalChiTiet = true;
    this.taiNhatKyDonHang(dh.id);
  }

  taiNhatKyDonHang(donHangId: string): void {
    this.dangTaiNhatKy.set(true);
    this.duLieuService.getNhatKyDonHang(donHangId).subscribe({
      next: (logs) => {
        this.nhatKyDonHang.set(logs || []);
        this.dangTaiNhatKy.set(false);
      },
      error: () => {
        this.nhatKyDonHang.set([]);
        this.dangTaiNhatKy.set(false);
      }
    });
  }

  dongModalChiTiet(): void {
    this.donHangChiTiet = null;
    this.hienModalChiTiet = false;
    this.nhatKyDonHang.set([]);
  }

  formatTien(gia: number): string {
    return new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(gia);
  }

  layTenTrangThai(trangThai: TrangThaiDonHang): string {
    const mapTrangThai: Record<TrangThaiDonHang, string> = {
      cho_xu_ly: 'Chờ xử lý',
      cho_lay_hang: 'Chờ lấy hàng',
      dang_giao: 'Đang giao',
      hoan_thanh: 'Hoàn thành',
      da_huy: 'Đã hủy',
      yeu_cau_tra_hang: 'Chờ duyệt trả hàng',
      tra_hang: 'Đã hoàn tiền',
      tu_choi_tra_hang: 'Từ chối trả hàng'
    };
    return mapTrangThai[trangThai] || trangThai;
  }

  getTrangThaiColor(trangThai: TrangThaiDonHang): string {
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