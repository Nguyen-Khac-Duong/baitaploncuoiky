import { SoDoiSoatComponent } from '../../shared/so-doi-soat.component';
import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzStatisticModule } from 'ng-zorro-antd/statistic';
import { NzGridModule } from 'ng-zorro-antd/grid';
import { NzCardModule } from 'ng-zorro-antd/card';

import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { SellerStateService } from '../services/seller-state.service';
import { GiaoDichVi, YeuCauRutTien } from '../../shared/mo-hinh/du-lieu.model';
import { trichXuatThongBaoLoi } from '../../he-thong/tien-ich/loi-api.helper';

@Component({
  selector: 'app-seller-vi-tien',
  standalone: true,
  imports: [SoDoiSoatComponent,
    CommonModule,
    RouterLink,
    ReactiveFormsModule,
    NzTableModule,
    NzTagModule,
    NzButtonModule,
    NzModalModule,
    NzInputModule,
    NzInputNumberModule,
    NzIconModule,
    NzStatisticModule,
    NzGridModule,
    NzCardModule
  ],
  templateUrl: './seller-vi-tien.component.html',
  styleUrl: './seller-vi-tien.component.scss'
})
export class SellerViTienComponent implements OnInit {
  private readonly duLieuService = inject(DuLieuService);
  readonly sellerState = inject(SellerStateService);
  private readonly fb = inject(FormBuilder);
  private readonly message = inject(NzMessageService);

  readonly giaoDichList = signal<GiaoDichVi[]>([]);
  readonly rutTienList = signal<YeuCauRutTien[]>([]);
  readonly dangTai = signal<boolean>(true);

  readonly tongTienDangChoDuyet = computed(() => {
    return this.rutTienList()
      .filter(item => item.trangThai === 'ChoDuyet')
      .reduce((sum, item) => sum + (Number(item.soTien) || 0), 0);
  });

  hienModalRutTien = false;
  dangRut = false;
  formRutTien!: FormGroup;

  hienModalNganHang = false;
  dangLuuNganHang = false;
  formNganHang!: FormGroup;

  ngOnInit(): void {
    this.khoiTaoForms();
    this.taiDuLieu();
  }

  khoiTaoForms(): void {
    this.formRutTien = this.fb.group({
      soTien: [100000, [Validators.required, Validators.min(50000)]],
      ghiChu: ['']
    });

    this.formNganHang = this.fb.group({
      tenNganHang: ['', [Validators.required]],
      soTaiKhoanNganHang: ['', [Validators.required]],
      tenChuTaiKhoan: ['', [Validators.required]]
    });
  }

  taiDuLieu(): void {
    this.dangTai.set(true);
    this.sellerState.taiDuLieuPhu();

    this.duLieuService.getMyTransactions().subscribe({
      next: (res) => this.giaoDichList.set(res?.items || []),
      error: (e) => console.warn('Lỗi giao dịch:', e)
    });

    this.duLieuService.getMyPayoutRequests().subscribe({
      next: (res) => {
        this.rutTienList.set(res?.items || []);
        this.dangTai.set(false);
      },
      error: (e) => {
        console.warn('Lỗi rút tiền:', e);
        this.dangTai.set(false);
      }
    });
  }

  chuyenDoanhThu(): void {
    const wallet = this.sellerState.viCuaHang();
    if (!wallet?.coTheChuyen || !wallet.phienBan || this.dangRut) return;
    if (!window.confirm('Chuyển ' + this.formatTien(wallet.coTheChuyen) + ' sang KDpay cá nhân?')) return;
    this.dangRut = true;
    this.duLieuService.chuyenDoanhThu(wallet.coTheChuyen, wallet.phienBan).subscribe({
      next: () => {
        this.dangRut = false;
        this.message.success('Đã chuyển doanh thu sang KDpay');
        this.taiDuLieu();
      },
      error: (err: unknown) => {
        this.dangRut = false;
        this.message.error(trichXuatThongBaoLoi(err, 'Không thể chuyển tiền'));
        this.taiDuLieu();
      }
    });
  }

  moModalRutTien(): void {
    this.formRutTien.reset({
      soTien: 100000,
      ghiChu: ''
    });
    this.hienModalRutTien = true;
  }

  moModalNganHang(): void {
    const shop = this.sellerState.cuaHang();
    this.formNganHang.patchValue({
      tenNganHang: shop?.tenNganHang || '',
      soTaiKhoanNganHang: shop?.soTaiKhoanNganHang || '',
      tenChuTaiKhoan: shop?.tenChuTaiKhoan || ''
    });
    this.hienModalNganHang = true;
  }

  guiYeuCauRutTien(): void {
    if (this.formRutTien.invalid) {
      this.formRutTien.markAllAsTouched();
      this.message.warning('Số tiền rút tối thiểu là 50,000 VNĐ!');
      return;
    }

    const val = this.formRutTien.value;
    const soDu = this.sellerState.viCuaHang()?.soDuKhaDung || 0;
    if (val.soTien > soDu) {
      this.message.error('Số dư khả dụng của bạn không đủ để thực hiện yêu cầu rút tiền này!');
      return;
    }

    this.dangRut = true;
    this.duLieuService.taoYeuCauRutTien({ soTien: val.soTien, ghiChu: val.ghiChu }).subscribe({
      next: () => {
        this.dangRut = false;
        this.hienModalRutTien = false;
        this.message.success('Đã gửi yêu cầu rút tiền thành công! Admin sàn sẽ giải ngân sớm.');
        this.taiDuLieu();
      },
      error: (err) => {
        this.dangRut = false;
        this.message.error(trichXuatThongBaoLoi(err, 'Lỗi tạo yêu cầu rút tiền!'));
      }
    });
  }

  luuNganHang(): void {
    if (this.formNganHang.invalid) {
      this.formNganHang.markAllAsTouched();
      this.message.warning('Vui lòng điền đầy đủ thông tin tài khoản ngân hàng!');
      return;
    }

    this.dangLuuNganHang = true;
    this.duLieuService.capNhatNganHangCuaHang(this.formNganHang.value).subscribe({
      next: () => {
        this.dangLuuNganHang = false;
        this.hienModalNganHang = false;
        this.message.success('Cập nhật tài khoản ngân hàng thụ hưởng thành công!');
        this.sellerState.taiThongTinShop().subscribe();
      },
      error: (err) => {
        this.dangLuuNganHang = false;
        this.message.error(trichXuatThongBaoLoi(err, 'Lỗi cập nhật ngân hàng!'));
      }
    });
  }

  dinhDangSo(val: number | string | null | undefined): string {
    if (val === null || val === undefined || val === '') return '';
    const num = typeof val === 'number' ? val : parseInt(String(val).replace(/\D/g, ''), 10);
    if (isNaN(num)) return '';
    return num.toString().replace(/\B(?=(\d{3})+(?!\d))/g, '.');
  }

  onTienInput(event: Event, controlName: string): void {
    const input = event.target as HTMLInputElement;
    const originalValue = input.value;
    const selectionStart = input.selectionStart || originalValue.length;

    const digitsBeforeCursor = originalValue.slice(0, selectionStart).replace(/\D/g, '').length;

    let raw = originalValue.replace(/\D/g, '');
    if (raw.length > 1 && raw.startsWith('0')) {
      raw = raw.replace(/^0+/, '');
    }

    const num = raw ? parseInt(raw, 10) : 0;
    this.formRutTien.get(controlName)?.setValue(num, { emitEvent: false });
    this.formRutTien.get(controlName)?.markAsDirty();

    const formatted = raw ? raw.replace(/\B(?=(\d{3})+(?!\d))/g, '.') : '';
    input.value = formatted;

    let newCursorPos = formatted.length;
    if (digitsBeforeCursor < raw.length) {
      let digitCount = 0;
      for (let i = 0; i < formatted.length; i++) {
        if (/\d/.test(formatted[i])) {
          digitCount++;
        }
        if (digitCount === digitsBeforeCursor) {
          newCursorPos = i + 1;
          break;
        }
      }
    }
    input.setSelectionRange(newCursorPos, newCursorPos);
  }

  formatTien(gia: number | undefined | null): string {
    const val = Math.round(Number(gia || 0));
    return new Intl.NumberFormat('vi-VN').format(val) + ' đ';
  }

  layMauRut(trangThai: string): string {
    switch (trangThai) {
      case 'ChoDuyet': return 'warning';
      case 'DaChuyenTien': return 'success';
      case 'BiTuChoi': return 'error';
      default: return 'default';
    }
  }
}
