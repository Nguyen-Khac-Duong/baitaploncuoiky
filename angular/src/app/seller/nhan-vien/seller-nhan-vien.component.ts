import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzPopconfirmModule } from 'ng-zorro-antd/popconfirm';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { ThongBaoService } from '../../he-thong/dich-vu/thong-bao.service';
import { layThongTinVaiTroLog } from '../services/nhat-ky-helper';
import { NhanVienCuaHang, NhatKyHoatDongShop, ThongKeNhanVien } from '../../shared/mo-hinh/du-lieu.model';

@Component({
  selector: 'app-seller-nhan-vien',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    NzTableModule,
    NzButtonModule,
    NzTagModule,
    NzModalModule,
    NzInputModule,
    NzIconModule,
    NzPopconfirmModule,
    NzSelectModule
  ],
  templateUrl: './seller-nhan-vien.component.html',
  styleUrl: './seller-nhan-vien.component.scss'
})
export class SellerNhanVienComponent implements OnInit {
  private readonly duLieuService = inject(DuLieuService);
  private readonly thongBaoService = inject(ThongBaoService);
  private readonly fb = inject(FormBuilder);

  readonly danhSach = signal<NhanVienCuaHang[]>([]);
  readonly dangTai = signal<boolean>(true);
  readonly dangLuu = signal<boolean>(false);
  readonly matKhauHien = signal<Set<string>>(new Set());

  readonly tabHienTai = signal<'tai-khoan' | 'nhat-ky'>('tai-khoan');
  readonly nhatKyShop = signal<NhatKyHoatDongShop[]>([]);
  readonly thongKeNhanVien = signal<ThongKeNhanVien[]>([]);
  readonly dangTaiNhatKy = signal<boolean>(false);
  readonly layThongTinVaiTroLog = layThongTinVaiTroLog;

  locNguoiThucHienId: string | null = null;
  locLoaiDoiTuong: string = 'all';
  locTuKhoa: string = '';

  hienModal = false;
  hienModalDoiMk = false;
  nvDangDoiMk: NhanVienCuaHang | null = null;

  readonly form: FormGroup = this.fb.group({
    hoTen: ['', [Validators.required, Validators.minLength(2)]],
    email: ['', [Validators.required, Validators.pattern(/^[a-zA-Z0-9._@-]{3,64}$/)]],
    matKhau: ['', [Validators.required, Validators.minLength(6)]]
  });

  readonly formDoiMk: FormGroup = this.fb.group({
    matKhauMoi: ['', [Validators.required, Validators.minLength(6)]]
  });

  ngOnInit(): void {
    this.taiDanhSach();
  }

  taiDanhSach(): void {
    this.dangTai.set(true);
    this.duLieuService.getMyStaffList().subscribe({
      next: (res) => {
        this.danhSach.set(res);
        this.dangTai.set(false);
      },
      error: (err) => {
        this.dangTai.set(false);
        this.thongBaoService.thatBai(err?.error?.error?.message || 'Không thể tải danh sách nhân viên.');
      }
    });
  }

  moModalThem(): void {
    this.form.reset();
    this.hienModal = true;
  }

  luuNhanVien(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.dangLuu.set(true);
    this.duLieuService.taoNhanVienCuaHang(this.form.value).subscribe({
      next: (nv) => {
        this.dangLuu.set(false);
        this.hienModal = false;
        this.danhSach.update(list => [nv, ...list]);
        this.thongBaoService.thanhCong(`Đã cấp tài khoản nhân viên "${nv.email}" thành công!`);
      },
      error: (err) => {
        this.dangLuu.set(false);
        this.thongBaoService.thatBai(err?.error?.error?.message || 'Không thể tạo nhân viên mới.');
      }
    });
  }

  doiTrangThai(nv: NhanVienCuaHang): void {
    this.duLieuService.doiTrangThaiNhanVien(nv.id).subscribe({
      next: (updated) => {
        this.danhSach.update(list => list.map(item => item.id === updated.id ? updated : item));
        const trangThaiText = updated.dangHoatDong ? 'mở khóa' : 'tạm khóa';
        this.thongBaoService.thanhCong(`Đã ${trangThaiText} quyền truy cập của nhân viên ${updated.hoTen}.`);
      },
      error: (err) => {
        this.thongBaoService.thatBai(err?.error?.error?.message || 'Không thể cập nhật trạng thái nhân viên.');
      }
    });
  }

  xoaNhanVien(id: string): void {
    this.duLieuService.xoaNhanVienCuaHang(id).subscribe({
      next: () => {
        this.danhSach.update(list => list.filter(item => item.id !== id));
        this.thongBaoService.thanhCong('Đã gỡ nhân viên khỏi gian hàng.');
      },
      error: (err) => {
        this.thongBaoService.thatBai(err?.error?.error?.message || 'Không thể xóa nhân viên.');
      }
    });
  }

  moModalDoiMatKhau(nv: NhanVienCuaHang): void {
    this.nvDangDoiMk = nv;
    this.formDoiMk.reset();
    this.hienModalDoiMk = true;
  }

  luuMatKhauMoi(): void {
    if (!this.nvDangDoiMk || this.formDoiMk.invalid) {
      this.formDoiMk.markAllAsTouched();
      return;
    }

    const nv = this.nvDangDoiMk;
    const matKhauMoi = String(this.formDoiMk.value.matKhauMoi || '');
    this.dangLuu.set(true);
    this.duLieuService.datLaiMatKhauNhanVien(nv.id, matKhauMoi).subscribe({
      next: () => {
        this.dangLuu.set(false);
        this.hienModalDoiMk = false;
        this.danhSach.update(list => list.map(item => item.id === nv.id ? { ...item, matKhau: matKhauMoi } : item));
        this.thongBaoService.thanhCong(`Đã đặt lại mật khẩu cho nhân viên ${nv.hoTen}!`);
      },
      error: (err) => {
        this.dangLuu.set(false);
        this.thongBaoService.thatBai(err?.error?.error?.message || 'Không thể đặt lại mật khẩu.');
      }
    });
  }

  toggleHienMatKhau(id: string): void {
    this.matKhauHien.update(set => {
      const next = new Set(set);
      if (next.has(id)) next.delete(id);
      else next.add(id);
      return next;
    });
  }

  copyThongTin(text: string, msg: string): void {
    if (typeof navigator !== 'undefined' && navigator.clipboard) {
      navigator.clipboard.writeText(text).then(() => {
        this.thongBaoService.thanhCong(msg);
      });
    }
  }

  moTabNhatKy(): void {
    this.tabHienTai.set('nhat-ky');
    if (this.nhatKyShop().length === 0 && this.thongKeNhanVien().length === 0) {
      this.taiDuLieuNhatKy();
    }
  }

  taiDuLieuNhatKy(): void {
    this.dangTaiNhatKy.set(true);
    this.duLieuService.getThongKeHieuSuatNhanVien().subscribe({
      next: (stats) => this.thongKeNhanVien.set(stats),
      error: () => {}
    });
    this.taiNhatKyChiTiet();
  }

  taiNhatKyChiTiet(): void {
    this.dangTaiNhatKy.set(true);
    this.duLieuService.getNhatKyHoatDongShop({
      nguoiThucHienId: this.locNguoiThucHienId || undefined,
      loaiDoiTuong: this.locLoaiDoiTuong,
      tuKhoa: this.locTuKhoa,
      maxResultCount: 200
    }).subscribe({
      next: (logs) => {
        this.nhatKyShop.set(logs);
        this.dangTaiNhatKy.set(false);
      },
      error: (err) => {
        this.dangTaiNhatKy.set(false);
        this.thongBaoService.thatBai(err?.error?.error?.message || 'Không thể tải nhật ký hoạt động của shop.');
      }
    });
  }

  locTheoNguoiThucHien(nguoiThucHienId?: string): void {
    this.locNguoiThucHienId = nguoiThucHienId || null;
    this.taiNhatKyChiTiet();
  }
}
