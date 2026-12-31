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

import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { VoucherItem, TaoCapNhatVoucherInput } from '../../shared/mo-hinh/du-lieu.model';
import { trichXuatThongBaoLoi } from '../../he-thong/tien-ich/loi-api.helper';

@Component({
  selector: 'app-admin-voucher',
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
    NzIconModule
  ],
  templateUrl: './admin-voucher.component.html',
  styleUrl: './admin-voucher.component.scss'
})
export class AdminVoucherComponent implements OnInit {
  private readonly duLieuService = inject(DuLieuService);
  private readonly fb = inject(FormBuilder);
  private readonly message = inject(NzMessageService);

  readonly danhSachTatCa = signal<VoucherItem[]>([]);
  readonly dangTai = signal<boolean>(true);
  readonly tabHienTai = signal<'san' | 'shop'>('san');

  readonly danhSachSan = computed(() => this.danhSachTatCa().filter(x => !x.cuaHangId));
  readonly danhSachShop = computed(() => this.danhSachTatCa().filter(x => !!x.cuaHangId));

  readonly tongDangHoatDong = computed(() => this.danhSachTatCa().filter(x => x.kichHoat).length);
  readonly tongLuotSuDung = computed(() => this.danhSachTatCa().reduce((sum, x) => sum + (x.soLuongDaDung || 0), 0));

  hienModal: boolean = false;
  dangSua: VoucherItem | null = null;
  dangLuu: boolean = false;
  form!: FormGroup;

  ngOnInit(): void {
    this.khoiTaoForm();
    this.taiDuLieu();
  }

  khoiTaoForm(): void {
    const today = new Date().toISOString().substring(0, 10);
    const nextYear = new Date(Date.now() + 365 * 24 * 3600 * 1000).toISOString().substring(0, 10);

    this.form = this.fb.group({
      maVoucher: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(20), Validators.pattern(/^[A-Za-z0-9_-]+$/)]],
      tieuDe: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(256)]],
      moTa: [''],
      loaiGiamGia: ['SoTien', [Validators.required]],
      giaTriGiam: [30000, [Validators.required, Validators.min(1)]],
      giaTriDonToiThieu: [100000, [Validators.required, Validators.min(0)]],
      giamToiDa: [null],
      nganSach: [0, [Validators.required, Validators.min(0), Validators.pattern(/^[0-9]{1,15}$/)]],
      tyLeExpress: [0, [Validators.required, Validators.min(0), Validators.max(100), Validators.pattern(/^[0-9]+$/)]],
      soLuong: [500, [Validators.required, Validators.min(1)]],
      ngayBatDau: [today, [Validators.required]],
      ngayKetThuc: [nextYear, [Validators.required]]
    });
  }

  taiDuLieu(): void {
    this.dangTai.set(true);
    this.duLieuService.getDanhSachVouchers().subscribe({
      next: (list) => {
        this.danhSachTatCa.set(list || []);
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
      nganSach: v.nganSach ?? 0,
      tyLeExpress: v.tyLeExpress ?? 0,
      soLuong: v.soLuong,
      ngayBatDau: startStr,
      ngayKetThuc: endStr
    });
    this.hienModal = true;
  }

  doiTrangThai(id: string): void {
    this.duLieuService.doiTrangThaiVoucher(id).subscribe({
      next: (updated) => {
        this.message.success(updated.kichHoat ? 'Đã kích hoạt mã khuyến mãi!' : 'Đã tạm khóa mã khuyến mãi!');
        this.taiDuLieu();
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
      nganSach: Number(this.form.value.nganSach),
      tyLeExpress: this.form.value.loaiGiamGia === 'Freeship' ? Number(this.form.value.tyLeExpress) : 0,
      soLuong: Number(this.form.value.soLuong || 100),
      ngayBatDau: new Date(this.form.value.ngayBatDau).toISOString(),
      ngayKetThuc: new Date(this.form.value.ngayKetThuc).toISOString(),
      cuaHangId: undefined // Admin tạo voucher toàn sàn
    };

    if (this.dangSua) {
      this.duLieuService.capNhatVoucher(this.dangSua.id, val).subscribe({
        next: () => {
          this.dangLuu = false;
          this.hienModal = false;
          this.message.success('Cập nhật mã voucher sàn thành công!');
          this.taiDuLieu();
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
          this.message.success('Phát hành voucher toàn sàn thành công!');
          this.taiDuLieu();
        },
        error: (err) => {
          this.dangLuu = false;
          this.message.error(trichXuatThongBaoLoi(err, 'Lỗi tạo mã voucher!'));
        }
      });
    }
  }

  xoaVoucher(id: string, ma: string): void {
    if (!confirm(`Bạn có chắc chắn muốn xóa mã voucher '${ma}'?`)) return;
    this.duLieuService.xoaVoucher(id).subscribe({
      next: () => {
        this.message.success(`Đã xóa mã voucher '${ma}'!`);
        this.taiDuLieu();
      },
      error: (err) => {
        this.message.error(trichXuatThongBaoLoi(err, 'Lỗi xóa voucher!'));
      }
    });
  }

  tinhPhanTram(daDung: number, tong: number): number {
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
