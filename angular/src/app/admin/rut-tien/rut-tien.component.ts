import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { FormsModule } from '@angular/forms';

import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { YeuCauRutTien } from '../../shared/mo-hinh/du-lieu.model';
import { trichXuatThongBaoLoi } from '../../he-thong/tien-ich/loi-api.helper';

@Component({
  selector: 'app-admin-rut-tien',
  standalone: true,
  imports: [CommonModule, NzTableModule, NzTagModule, NzButtonModule, NzModalModule, FormsModule],
  templateUrl: './rut-tien.component.html',
  styleUrl: './rut-tien.component.scss'
})
export class AdminRutTienComponent implements OnInit {
  private readonly duLieuService = inject(DuLieuService);
  private readonly message = inject(NzMessageService);

  readonly dangTai = signal<boolean>(true);
  readonly danhSachRut = signal<YeuCauRutTien[]>([]);

  hienModalTuChoi = false;
  yeuCauDangXuLy: YeuCauRutTien | null = null;
  lyDoTuChoi = '';

  ngOnInit(): void {
    this.taiDanhSachRutTien();
  }

  taiDanhSachRutTien(): void {
    this.dangTai.set(true);
    this.duLieuService.getAdminPayoutRequests().subscribe({
      next: (res) => {
        this.danhSachRut.set(res.items || []);
        this.dangTai.set(false);
      },
      error: (err) => {
        this.dangTai.set(false);
        this.message.error(trichXuatThongBaoLoi(err, 'Lỗi nạp danh sách rút tiền!'));
      }
    });
  }

  duyetChuyenTien(item: YeuCauRutTien): void {
    if (!confirm(`Xác nhận bạn đã chuyển khoản ${this.formatTien(item.soTien)} cho ${item.tenChuTaiKhoan} (${item.tenNganHang})?`)) return;

    this.duLieuService.xuLyRutTien(item.id, { dongY: true }).subscribe({
      next: () => {
        this.message.success('Đã xác nhận chuyển tiền thành công!');
        this.taiDanhSachRutTien();
      },
      error: (err) => {
        this.message.error(trichXuatThongBaoLoi(err, 'Lỗi duyệt rút tiền!'));
      }
    });
  }

  moModalTuChoi(item: YeuCauRutTien): void {
    this.yeuCauDangXuLy = item;
    this.lyDoTuChoi = '';
    this.hienModalTuChoi = true;
  }

  xacNhanTuChoi(): void {
    if (!this.yeuCauDangXuLy) return;
    if (!this.lyDoTuChoi.trim()) {
      this.message.warning('Vui lòng nhập lý do từ chối!');
      return;
    }

    this.duLieuService.xuLyRutTien(this.yeuCauDangXuLy.id, {
      dongY: false,
      lyDoTuChoi: this.lyDoTuChoi
    }).subscribe({
      next: () => {
        this.hienModalTuChoi = false;
        this.message.success('Đã từ chối và hoàn tiền về ví của shop!');
        this.taiDanhSachRutTien();
      },
      error: (err) => {
        this.message.error(trichXuatThongBaoLoi(err, 'Lỗi từ chối rút tiền!'));
      }
    });
  }

  formatTien(soTien?: number): string {
    return new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(soTien || 0);
  }

  layMauTrangThai(tt: string): string {
    const map: Record<string, string> = {
      ChoDuyet: 'warning',
      DaChuyenTien: 'success',
      TuChoi: 'error'
    };
    return map[tt] || 'default';
  }

  layTenTrangThai(tt: string): string {
    const map: Record<string, string> = {
      ChoDuyet: 'Chờ Duyệt & Chuyển Tiền',
      DaChuyenTien: 'Đã Giải Ngân',
      TuChoi: 'Từ Chối'
    };
    return map[tt] || tt;
  }
}

