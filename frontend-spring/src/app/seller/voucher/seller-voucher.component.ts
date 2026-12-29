import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzSwitchModule } from 'ng-zorro-antd/switch';

import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { SellerStateService } from '../services/seller-state.service';
import { VoucherItem, TaoCapNhatVoucherInput } from '../../shared/mo-hinh/du-lieu.model';
import { trichXuatThongBaoLoi } from '../../he-thong/tien-ich/loi-api.helper';

@Component({
  selector: 'app-seller-voucher',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    NzTableModule,
    NzTagModule,
    NzButtonModule,
    NzModalModule,
    NzInputModule,
    NzSelectModule,
    NzIconModule,
    NzSwitchModule
  ],
  templateUrl: './seller-voucher.component.html',
  styleUrl: './seller-voucher.component.scss'
})
export class SellerVoucherComponent implements OnInit {
  private readonly duLieuService = inject(DuLieuService);
  readonly sellerState = inject(SellerStateService);
  private readonly fb = inject(FormBuilder);
  private readonly message = inject(NzMessageService);

  readonly danhSach = signal<VoucherItem[]>([]);
  readonly dangTai = signal<boolean>(true);

  readonly tongDangHoatDong = computed(() => this.danhSach().filter(x => x.kichHoat).length);
  readonly tongDaSuDung = computed(() => this.danhSach().reduce((sum, x) => sum + (x.soLuongDaDung || 0), 0));

  hienModal: boolean = false;
  dangSua: VoucherItem | null = null;
  dangLuu: boolean = false;
  form!: FormGroup;

  ngOnInit(): void {
    this.khoiTaoForm();
    this.taiDanhSach();
  }

  khoiTaoForm(): void {
    const today = new Date().toISOString().substring(0, 10);
    const nextYear = new Date(Date.now() + 365 * 24 * 3600 * 1000).toISOString().substring(0, 10);

    this.form = this.fb.group({
      maVoucher: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(20), Validators.pattern(/^[A-Za-z0-9_-]+$/)]],
      tieuDe: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(256)]],
      moTa: [''],
      loaiGiamGia: ['SoTien', [Validators.required]],
      giaTriGiam: [20000, [Validators.required, Validators.min(1)]],
      giaTriDonToiThieu: [100000, [Validators.required, Validators.min(0)]],
      giamToiDa: [null],
      soLuong: [100, [Validators.required, Validators.min(1)]],
      ngayBatDau: [today, [Validators.required]],
      ngayKetThuc: [nextYear, [Validators.required]]
    });
  }

  taiDanhSach(): void {
    this.dangTai.set(true);
    this.duLieuService.getMyStoreVouchers().subscribe({
      next: (list) => {
        this.danhSach.set(list || []);
        this.dangTai.set(false);
      },
      error: () => {
        this.dangTai.set(false);
      }
    });
  }

  moModalThem(): void {
    this.dangSua = null;
    this.khoiTaoForm();
    this.hienModal = true;
  }

  moModalSua(v: VoucherItem): void {
    this.dangSua = v;
    const startStr = v.ngayBatDau ? v.ngayBatDau.substring(0, 10) : '';
    const endStr = v.ngayKetThuc ? v.ngayKetThuc.substring(0, 10) : '';

    this.form.patchValue({
      maVoucher: v.maVoucher,
      tieuDe: v.tieuDe,
      moTa: v.moTa || '',
      loaiGiamGia: v.loaiGiamGia,
      giaTriGiam: v.giaTriGiam,
      giaTriDonToiThieu: v.giaTriDonToiThieu,
      giamToiDa: v.giamToiDa,
      soLuong: v.soLuong,
      ngayBatDau: startStr,
      ngayKetThuc: endStr
    });
    this.hienModal = true;
  }

  doiTrangThai(id: string): void {
    this.duLieuService.doiTrangThaiVoucher(id).subscribe({
      next: (updated) => {
        this.message.success(updated.kichHoat ? 'Đã bật mã khuyến mãi!' : 'Đã tạm khóa mã khuyến mãi!');
        this.taiDanhSach();
      },
      error: (err) => {
        this.message.error(trichXuatThongBaoLoi(err, 'Lỗi thay đổi trạng thái voucher!'));
      }
    });
  }

  luuVoucher(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      this.message.warning('Vui lòng kiểm tra lại thông tin mã voucher!');
      return;
    }

    this.dangLuu = true;
    const val: TaoCapNhatVoucherInput = {
      ...this.form.value,
      maVoucher: this.form.value.maVoucher.trim().toUpperCase(),
      giaTriGiam: Number(this.form.value.giaTriGiam || 0),
      giaTriDonToiThieu: Number(this.form.value.giaTriDonToiThieu || 0),
      giamToiDa: this.form.value.giamToiDa ? Number(this.form.value.giamToiDa) : undefined,
      soLuong: Number(this.form.value.soLuong || 100),
      ngayBatDau: new Date(this.form.value.ngayBatDau).toISOString(),
      ngayKetThuc: new Date(this.form.value.ngayKetThuc).toISOString()
    };

    if (this.dangSua) {
      this.duLieuService.capNhatVoucher(this.dangSua.id, val).subscribe({
        next: () => {
          this.dangLuu = false;
          this.hienModal = false;
          this.message.success('Cập nhật mã voucher thành công!');
          this.taiDanhSach();
        },
        error: (err) => {
          this.dangLuu = false;
          this.message.error(trichXuatThongBaoLoi(err, 'Lỗi cập nhật mã voucher!'));
        }
      });
    } else {
      this.duLieuService.taoVoucher(val).subscribe({
        next: () => {
          this.dangLuu = false;
          this.hienModal = false;
          this.message.success('Tạo mã voucher mới thành công!');
          this.taiDanhSach();
        },
        error: (err) => {
          this.dangLuu = false;
          this.message.error(trichXuatThongBaoLoi(err, 'Lỗi tạo mã voucher mới!'));
        }
      });
    }
  }

  xoaVoucher(id: string, ma: string): void {
    if (!confirm(`Bạn có chắc chắn muốn xóa mã voucher '${ma}'?`)) return;
    this.duLieuService.xoaVoucher(id).subscribe({
      next: () => {
        this.message.success(`Đã xóa mã voucher '${ma}'!`);
        this.taiDanhSach();
      },
      error: (err) => {
        this.message.error(trichXuatThongBaoLoi(err, 'Lỗi xóa voucher!'));
      }
    });
  }

  tinhPhanTramDung(daDung: number, tong: number): number {
    if (!tong || tong <= 0) return 0;
    return Math.min(100, Math.round((daDung / tong) * 100));
  }

  formatTien(gia: number | undefined | null): string {
    const val = Number(gia || 0);
    return new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(isNaN(val) ? 0 : val);
  }

  dinhDangSo(val: number | string | null | undefined): string {
    if (val === null || val === undefined || val === '') return '';
    const num = typeof val === 'number' ? val : Number(val.toString().replace(/[^0-9]/g, ''));
    if (isNaN(num)) return '';
    return num.toLocaleString('vi-VN');
  }

  onTienInput(event: Event, field: string): void {
    const input = event.target as HTMLInputElement;
    const rawVal = input.value.replace(/[^0-9]/g, '');
    const numVal = rawVal ? Number(rawVal) : 0;
    this.form.patchValue({ [field]: numVal }, { emitEvent: false });
    input.value = this.dinhDangSo(numVal);
  }
}
