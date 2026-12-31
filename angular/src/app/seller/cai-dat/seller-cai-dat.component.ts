import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzCardModule } from 'ng-zorro-antd/card';
import { NzTagModule } from 'ng-zorro-antd/tag';

import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { SellerStateService } from '../services/seller-state.service';
import { trichXuatThongBaoLoi } from '../../he-thong/tien-ich/loi-api.helper';

@Component({
  selector: 'app-seller-cai-dat',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, NzInputModule, NzButtonModule, NzCardModule, NzTagModule],
  templateUrl: './seller-cai-dat.component.html',
  styleUrl: './seller-cai-dat.component.scss'
})
export class SellerCaiDatComponent implements OnInit {
  private readonly duLieuService = inject(DuLieuService);
  readonly sellerState = inject(SellerStateService);
  private readonly fb = inject(FormBuilder);
  private readonly message = inject(NzMessageService);

  formShop!: FormGroup;
  formBank!: FormGroup;
  dangLuuShop = false;
  dangLuuBank = false;

  ngOnInit(): void {
    this.khoiTaoForms();
    this.sellerState.taiThongTinShop().subscribe({
      next: (shop) => {
        if (shop) {
          this.formShop.patchValue({
            ten: shop.ten,
            slug: shop.slug,
            soDienThoai: shop.soDienThoai,
            email: shop.email,
            diaChi: shop.diaChi,
            diaChiNhanHoan: shop.diaChiNhanHoan ?? '',
            moTa: shop.moTa || ''
          });

          this.formBank.patchValue({
            tenNganHang: shop.tenNganHang || '',
            soTaiKhoanNganHang: shop.soTaiKhoanNganHang || '',
            tenChuTaiKhoan: shop.tenChuTaiKhoan || ''
          });
        }
      }
    });
  }

  khoiTaoForms(): void {
    this.formShop = this.fb.group({
      ten: ['', [Validators.required, Validators.maxLength(256)]],
      slug: [''],
      soDienThoai: ['', [Validators.required]],
      email: ['', [Validators.required, Validators.email]],
      diaChi: ['', [Validators.required, Validators.maxLength(512)]],
      diaChiNhanHoan: ['', [Validators.maxLength(512)]],
      moTa: ['']
    });

    this.formBank = this.fb.group({
      tenNganHang: ['', [Validators.required]],
      soTaiKhoanNganHang: ['', [Validators.required]],
      tenChuTaiKhoan: ['', [Validators.required]]
    });
  }

  luuThongTinShop(): void {
    if (this.formShop.invalid) {
      this.formShop.markAllAsTouched();
      this.message.warning('Vui lòng kiểm tra lại thông tin gian hàng!');
      return;
    }

    const shop = this.sellerState.cuaHang();
    if (!shop) return;

    this.dangLuuShop = true;
    this.duLieuService.capNhatThongTinCuaHang(shop.id, this.formShop.value).subscribe({
      next: () => {
        this.dangLuuShop = false;
        this.message.success('Cập nhật thông tin gian hàng thành công!');
        this.sellerState.taiThongTinShop().subscribe();
      },
      error: (err) => {
        this.dangLuuShop = false;
        this.message.error(trichXuatThongBaoLoi(err, 'Lỗi lưu thông tin gian hàng!'));
      }
    });
  }

  luuNganHang(): void {
    if (this.formBank.invalid) {
      this.formBank.markAllAsTouched();
      this.message.warning('Vui lòng điền đầy đủ thông tin tài khoản ngân hàng!');
      return;
    }

    this.dangLuuBank = true;
    this.duLieuService.capNhatNganHangCuaHang(this.formBank.value).subscribe({
      next: () => {
        this.dangLuuBank = false;
        this.message.success('Cập nhật tài khoản ngân hàng thụ hưởng thành công!');
        this.sellerState.taiThongTinShop().subscribe();
      },
      error: (err) => {
        this.dangLuuBank = false;
        this.message.error(trichXuatThongBaoLoi(err, 'Lỗi cập nhật ngân hàng!'));
      }
    });
  }
}
