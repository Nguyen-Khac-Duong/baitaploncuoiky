import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzTagModule } from 'ng-zorro-antd/tag';

import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { XacThucService } from '../../he-thong/dich-vu/xac-thuc.service';
import { SellerStateService } from '../services/seller-state.service';
import { trichXuatThongBaoLoi } from '../../he-thong/tien-ich/loi-api.helper';

@Component({
  selector: 'app-seller-dang-ky',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink, NzButtonModule, NzTagModule],
  templateUrl: './seller-dang-ky.component.html',
  styleUrl: './seller-dang-ky.component.scss'
})
export class SellerDangKyComponent implements OnInit {
  private readonly duLieuService = inject(DuLieuService);
  readonly xacThucService = inject(XacThucService);
  readonly sellerState = inject(SellerStateService);
  private readonly fb = inject(FormBuilder);
  private readonly message = inject(NzMessageService);
  private readonly router = inject(Router);

  form!: FormGroup;
  dangXuLy = false;

  ngOnInit(): void {
    this.khoiTaoForm();
    this.sellerState.taiThongTinShop().subscribe({
      next: (shop) => {
        if (shop && shop.trangThai === 'HoatDong') {
          this.router.navigate(['/seller/tong-quan']);
        }
      }
    });
  }

  khoiTaoForm(): void {
    const user = this.xacThucService.currentUser();
    const defaultName = user ? `${user.hoTen} Store` : '';
    const defaultSlug = user ? user.hoTen.toLowerCase().replace(/[^a-z0-9]/g, '-') + '-' + Math.floor(Math.random() * 1000) : '';

    this.form = this.fb.group({
      ten: [defaultName, [Validators.required, Validators.maxLength(256)]],
      slug: [defaultSlug, [Validators.required, Validators.pattern(/^[a-z0-9-]+$/)]],
      soDienThoai: [user?.soDienThoai || '', [Validators.required, Validators.maxLength(32)]],
      email: [user?.email || '', [Validators.required, Validators.email]],
      diaChi: [user?.diaChi || '', [Validators.required, Validators.maxLength(512)]],
      moTa: ['']
    });
  }

  xuLyDangKy(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      this.message.warning('Vui lòng kiểm tra lại thông tin gian hàng!');
      return;
    }

    this.dangXuLy = true;
    this.duLieuService.dangKyCuaHang(this.form.value).subscribe({
      next: () => {
        this.dangXuLy = false;
        this.message.success('Gửi hồ sơ mở gian hàng thành công! Vui lòng chờ Admin sàn duyệt.');
        this.sellerState.taiThongTinShop().subscribe();
      },
      error: (err) => {
        this.dangXuLy = false;
        this.message.error(trichXuatThongBaoLoi(err, 'Lỗi gửi hồ sơ đăng ký gian hàng!'));
      }
    });
  }

  kiemTraTrangThai(): void {
    this.sellerState.taiThongTinShop().subscribe({
      next: (shop) => {
        if (shop && shop.trangThai === 'HoatDong') {
          this.message.success('Chúc mừng! Gian hàng của bạn đã được phê duyệt hoạt động!');
          this.router.navigate(['/seller/tong-quan']);
        } else {
          this.message.info('Hồ sơ vẫn đang ở trạng thái Chờ Duyệt. Vui lòng thử lại sau ít phút!');
        }
      }
    });
  }
}
