import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import { NzMessageService } from 'ng-zorro-antd/message';
import { RouterLink } from '@angular/router';

import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { CuaHang } from '../../shared/mo-hinh/du-lieu.model';
import { trichXuatThongBaoLoi } from '../../he-thong/tien-ich/loi-api.helper';

@Component({
  selector: 'app-admin-gian-hang',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    NzTableModule,
    NzTagModule,
    NzButtonModule,
    NzModalModule,
    NzInputNumberModule,
    RouterLink
  ],
  templateUrl: './gian-hang.component.html',
  styleUrl: './gian-hang.component.scss'
})
export class AdminGianHangComponent implements OnInit {
  private readonly duLieuService = inject(DuLieuService);
  private readonly message = inject(NzMessageService);

  readonly dangTai = signal<boolean>(true);
  readonly danhSachShop = signal<CuaHang[]>([]);

  hienModalHoaHong = false;
  shopDangChinhHoaHong: CuaHang | null = null;
  phanTramHoaHongMoi = 5;
  dangLuuHoaHong = false;

  ngOnInit(): void {
    this.taiDanhSachShop();
  }

  taiDanhSachShop(): void {
    this.dangTai.set(true);
    this.duLieuService.getDanhSachCuaHang().subscribe({
      next: (res) => {
        this.danhSachShop.set(res.items || []);
        this.dangTai.set(false);
      },
      error: (err) => {
        this.dangTai.set(false);
        this.message.error(trichXuatThongBaoLoi(err, 'Lỗi nạp danh sách gian hàng!'));
      }
    });
  }

  duyetShop(id: string): void {
    this.duLieuService.duyetShop(id).subscribe({
      next: () => {
        this.message.success('Đã phê duyệt mở gian hàng!');
        this.taiDanhSachShop();
      },
      error: (err) => {
        this.message.error(trichXuatThongBaoLoi(err, 'Lỗi phê duyệt gian hàng!'));
      }
    });
  }

  khoaShop(id: string): void {
    if (!confirm('Bạn có chắc muốn tạm khóa gian hàng này?')) return;
    this.duLieuService.khoaShop(id).subscribe({
      next: () => {
        this.message.success('Đã tạm khóa gian hàng!');
        this.taiDanhSachShop();
      },
      error: (err) => {
        this.message.error(trichXuatThongBaoLoi(err, 'Lỗi khóa gian hàng!'));
      }
    });
  }

  moKhoaShop(id: string): void {
    this.duLieuService.moKhoaShop(id).subscribe({
      next: () => {
        this.message.success('Đã mở khóa gian hàng!');
        this.taiDanhSachShop();
      },
      error: (err) => {
        this.message.error(trichXuatThongBaoLoi(err, 'Lỗi mở khóa!'));
      }
    });
  }

  moModalHoaHong(shop: CuaHang): void {
    this.shopDangChinhHoaHong = shop;
    this.phanTramHoaHongMoi = Number(shop.phanTramHoaHong ?? 5);
    this.hienModalHoaHong = true;
  }

  luuHoaHong(): void {
    if (!this.shopDangChinhHoaHong) return;
    if (this.phanTramHoaHongMoi < 0 || this.phanTramHoaHongMoi > 50) {
      this.message.warning('Hoa hồng sàn phải nằm trong khoảng 0% - 50%!');
      return;
    }

    this.dangLuuHoaHong = true;
    this.duLieuService.capNhatHoaHongShop(this.shopDangChinhHoaHong.id, this.phanTramHoaHongMoi).subscribe({
      next: () => {
        this.dangLuuHoaHong = false;
        this.hienModalHoaHong = false;
        this.message.success(`Đã cập nhật hoa hồng cho "${this.shopDangChinhHoaHong?.ten}" thành ${this.phanTramHoaHongMoi}%!`);
        this.taiDanhSachShop();
      },
      error: (err) => {
        this.dangLuuHoaHong = false;
        this.message.error(trichXuatThongBaoLoi(err, 'Không thể cập nhật hoa hồng!'));
      }
    });
  }

  layMauTrangThai(tt: string): string {
    const map: Record<string, string> = {
      ChoDuyet: 'warning',
      HoatDong: 'success',
      TamKhoa: 'error',
      BiTuChoi: 'default'
    };
    return map[tt] || 'default';
  }

  layTenTrangThai(tt: string): string {
    const map: Record<string, string> = {
      ChoDuyet: 'Chờ Duyệt Mở Shop',
      HoatDong: 'Đang Hoạt Động',
      TamKhoa: 'Đang Tạm Khóa',
      BiTuChoi: 'Từ Chối'
    };
    return map[tt] || tt;
  }
}

