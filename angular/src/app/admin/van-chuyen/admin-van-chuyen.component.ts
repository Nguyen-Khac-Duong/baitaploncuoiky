import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzPopconfirmModule } from 'ng-zorro-antd/popconfirm';
import { NzMessageService } from 'ng-zorro-antd/message';

import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { NhanVienVanChuyen } from '../../shared/mo-hinh/du-lieu.model';
import { trichXuatThongBaoLoi } from '../../he-thong/tien-ich/loi-api.helper';

@Component({
  selector: 'app-admin-van-chuyen',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    NzTableModule,
    NzTagModule,
    NzButtonModule,
    NzInputModule,
    NzSelectModule,
    NzPopconfirmModule
  ],
  templateUrl: './admin-van-chuyen.component.html',
  styleUrl: './admin-van-chuyen.component.scss'
})
export class AdminVanChuyenComponent implements OnInit {
  private readonly duLieuService = inject(DuLieuService);
  private readonly message = inject(NzMessageService);

  readonly dangTai = signal<boolean>(true);
  readonly danhSach = signal<NhanVienVanChuyen[]>([]);
  readonly tuKhoa = signal<string>('');
  readonly vaiTroLoc = signal<'all' | 'CarrierLead' | 'CarrierShipper'>('all');
  readonly dvvcLoc = signal<string>('all');

  readonly danhSachLoc = computed(() => {
    const kw = this.tuKhoa().trim().toLowerCase();
    const role = this.vaiTroLoc();
    const dvvc = this.dvvcLoc();

    return this.danhSach().filter(item => {
      const matchKw = !kw ||
        item.hoTen.toLowerCase().includes(kw) ||
        item.email.toLowerCase().includes(kw) ||
        item.donViVanChuyen.toLowerCase().includes(kw);
      const matchRole = role === 'all' || item.vaiTro === role;
      const matchDvvc = dvvc === 'all' || item.donViVanChuyen === dvvc;
      return matchKw && matchRole && matchDvvc;
    });
  });

  ngOnInit(): void {
    this.taiDanhSach();
  }

  taiDanhSach(): void {
    this.dangTai.set(true);
    this.duLieuService.getAllCarriersForAdmin().subscribe({
      next: (list) => {
        this.danhSach.set(list || []);
        this.dangTai.set(false);
      },
      error: (err) => {
        this.dangTai.set(false);
        this.message.error(trichXuatThongBaoLoi(err, 'Không thể tải danh sách đối tác vận chuyển!'));
      }
    });
  }

  doiTrangThai(item: NhanVienVanChuyen): void {
    this.duLieuService.adminToggleCarrierStatus(item.id).subscribe({
      next: (updated) => {
        this.danhSach.update(list => list.map(x => x.id === item.id ? updated : x));
        this.message.success(updated.dangHoatDong
          ? `Đã mở khóa tài khoản "${updated.hoTen}"`
          : `Đã khóa tài khoản "${updated.hoTen}"`);
      },
      error: (err) => {
        this.message.error(trichXuatThongBaoLoi(err, 'Không thể cập nhật trạng thái!'));
      }
    });
  }
}
