import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzPopconfirmModule } from 'ng-zorro-antd/popconfirm';
import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { ThongBaoService } from '../../he-thong/dich-vu/thong-bao.service';
import { NhanVienCuaHang } from '../../shared/mo-hinh/du-lieu.model';

@Component({
  selector: 'app-seller-nhan-vien',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    NzTableModule,
    NzButtonModule,
    NzTagModule,
    NzModalModule,
    NzInputModule,
    NzIconModule,
    NzPopconfirmModule
  ],
  template: `
    <div class="seller-page-container">
      <div class="page-header">
        <div>
          <h2>👥 Quản Lý Nhân Viên Shop</h2>
          <p class="desc">
            Cấp tài khoản phụ cho nhân viên xử lý đơn hàng, tạo vận đơn J&T và chăm sóc khách hàng.
            Nhân viên <strong>bị chặn hoàn toàn</strong> quyền xem Ví tiền, Rút tiền và Cài đặt ngân hàng.
          </p>
        </div>
        <button nz-button nzType="primary" nzSize="large" (click)="moModalThem()">
          <span nz-icon nzType="user-add"></span> Thêm Nhân Viên Mới
        </button>
      </div>

      <div class="info-banner">
        <span class="banner-icon">🛡️</span>
        <div>
          <strong>Cơ chế Phân quyền 2 Tầng (Owner vs Staff):</strong>
          Tài khoản Nhân viên khi đăng nhập vào <code>/seller</code> chỉ thấy Tổng quan, Sản phẩm (không được Xóa SP), Đơn hàng (có ghi nhận tên người xử lý) và Đánh giá.
        </div>
      </div>

      <div class="table-card">
        <nz-table #nvTable [nzData]="danhSach()" [nzLoading]="dangTai()" [nzBordered]="true" [nzPageSize]="10">
          <thead>
            <tr>
              <th>Họ & Tên</th>
              <th>Email Đăng Nhập</th>
              <th>Mật Khẩu</th>
              <th>Trạng Thái</th>
              <th>Ngày Cấp</th>
              <th>Thao Tác</th>
            </tr>
          </thead>
          <tbody>
            @for (nv of nvTable.data; track nv.id) {
              <tr>
                <td><strong>{{ nv.hoTen }}</strong></td>
                <td>
                  <div style="display: flex; align-items: center; gap: 6px;">
                    <code>{{ nv.email }}</code>
                    <button nz-button nzType="text" nzSize="small" (click)="copyThongTin(nv.email, 'Đã copy email đăng nhập!')" title="Copy email">
                      📋
                    </button>
                  </div>
                </td>
                <td>
                  @if (nv.matKhau) {
                    <div style="display: flex; align-items: center; gap: 6px;">
                      <code>{{ matKhauHien().has(nv.id) ? nv.matKhau : '••••••••' }}</code>
                      <button
                        nz-button
                        nzType="text"
                        nzSize="small"
                        (click)="toggleHienMatKhau(nv.id)"
                        [title]="matKhauHien().has(nv.id) ? 'Ẩn mật khẩu' : 'Hiện mật khẩu'"
                      >
                        <span nz-icon [nzType]="matKhauHien().has(nv.id) ? 'eye-invisible' : 'eye'"></span>
                      </button>
                      @if (matKhauHien().has(nv.id)) {
                        <button nz-button nzType="text" nzSize="small" (click)="copyThongTin(nv.matKhau, 'Đã copy mật khẩu!')" title="Copy mật khẩu">
                          📋
                        </button>
                      }
                    </div>
                  } @else {
                    <span style="color: #94a3b8; font-size: 12px;">(Chưa lưu — bấm Đổi MK)</span>
                  }
                </td>
                <td>
                  @if (nv.dangHoatDong) {
                    <nz-tag nzColor="success">Đang Hoạt Động</nz-tag>
                  } @else {
                    <nz-tag nzColor="error">Đã Tạm Khóa</nz-tag>
                  }
                </td>
                <td>{{ nv.creationTime | date:'dd/MM/yyyy HH:mm' }}</td>
                <td>
                  <div class="action-btns">
                    <button
                      nz-button
                      nzSize="small"
                      nzType="default"
                      (click)="moModalDoiMatKhau(nv)"
                    >
                      🔑 Đổi MK
                    </button>
                    <button
                      nz-button
                      nzSize="small"
                      [nzType]="nv.dangHoatDong ? 'default' : 'primary'"
                      (click)="doiTrangThai(nv)"
                    >
                      {{ nv.dangHoatDong ? '🔒 Khóa Quyền' : '🔓 Mở Khóa' }}
                    </button>
                    <button
                      nz-button
                      nzSize="small"
                      nzDanger
                      nz-popconfirm
                      nzPopconfirmTitle="Gỡ nhân viên này khỏi shop?"
                      (nzOnConfirm)="xoaNhanVien(nv.id)"
                    >
                      Xóa
                    </button>
                  </div>
                </td>
              </tr>
            }
          </tbody>
        </nz-table>
      </div>

      <nz-modal
        [(nzVisible)]="hienModal"
        nzTitle="➕ Cấp Tài Khoản Nhân Viên Mới"
        (nzOnCancel)="hienModal = false"
        (nzOnOk)="luuNhanVien()"
        [nzOkLoading]="dangLuu()"
        nzOkText="Tạo Tài Khoản"
        nzCancelText="Hủy"
      >
        <ng-container *nzModalContent>
          <form [formGroup]="form" class="staff-form">
            <div class="form-group">
              <label>Họ & Tên Nhân Viên *</label>
              <input nz-input formControlName="hoTen" placeholder="VD: Nguyễn Văn A" />
              @if (form.get('hoTen')?.touched && form.get('hoTen')?.errors) {
                <span class="err-msg">Vui lòng nhập họ tên (tối thiểu 2 ký tự).</span>
              }
            </div>

            <div class="form-group">
              <label>Email Đăng Nhập *</label>
              <input nz-input type="email" formControlName="email" placeholder="VD: nhanvien01@shop.vn" />
              @if (form.get('email')?.touched && form.get('email')?.errors) {
                <span class="err-msg">Email không đúng định dạng.</span>
              }
            </div>

            <div class="form-group">
              <label>Mật Khẩu Khởi Tạo *</label>
              <input nz-input type="password" formControlName="matKhau" placeholder="Tối thiểu 6 ký tự" />
              @if (form.get('matKhau')?.touched && form.get('matKhau')?.errors) {
                <span class="err-msg">Mật khẩu phải có ít nhất 6 ký tự.</span>
              }
            </div>
          </form>
        </ng-container>
      </nz-modal>

      <nz-modal
        [(nzVisible)]="hienModalDoiMk"
        [nzTitle]="'🔑 Đặt Lại Mật Khẩu: ' + (nvDangDoiMk?.hoTen || '')"
        (nzOnCancel)="hienModalDoiMk = false"
        (nzOnOk)="luuMatKhauMoi()"
        [nzOkLoading]="dangLuu()"
        nzOkText="Cập Nhật Mật Khẩu"
        nzCancelText="Hủy"
      >
        <ng-container *nzModalContent>
          <form [formGroup]="formDoiMk" class="staff-form">
            <div style="font-size: 13px; color: #475569;">
              Tài khoản đăng nhập: <code>{{ nvDangDoiMk?.email }}</code>
            </div>
            <div class="form-group">
              <label>Mật Khẩu Mới *</label>
              <input nz-input type="password" formControlName="matKhauMoi" placeholder="Tối thiểu 6 ký tự" />
              @if (formDoiMk.get('matKhauMoi')?.touched && formDoiMk.get('matKhauMoi')?.errors) {
                <span class="err-msg">Mật khẩu mới phải có ít nhất 6 ký tự.</span>
              }
            </div>
          </form>
        </ng-container>
      </nz-modal>
    </div>
  `,
  styles: [`
    .seller-page-container {
      display: flex;
      flex-direction: column;
      gap: 1.25rem;
    }
    .page-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      gap: 16px;
      flex-wrap: wrap;
      h2 {
        margin: 0 0 6px 0;
        font-size: 22px;
        font-weight: 700;
        color: var(--text-primary, #1e293b);
      }
      .desc {
        margin: 0;
        color: var(--text-secondary, #64748b);
        max-width: 720px;
      }
    }
    .info-banner {
      display: flex;
      align-items: center;
      gap: 12px;
      padding: 12px 16px;
      background: #eff6ff;
      border: 1px solid #bfdbfe;
      border-radius: 10px;
      color: #1e40af;
      font-size: 13.5px;
      .banner-icon {
        font-size: 20px;
      }
    }
    .cred-banner {
      display: flex;
      align-items: center;
      justify-content: space-between;
      gap: 12px;
      padding: 12px 16px;
      background: #ecfdf5;
      border: 1px solid #a7f3d0;
      border-radius: 10px;
      flex-wrap: wrap;
    }
    .table-card {
      background: var(--bg-card, #ffffff);
      border-radius: 12px;
      padding: 20px;
      box-shadow: 0 2px 8px rgba(0, 0, 0, 0.05);
      border: 1px solid var(--border-color, #e2e8f0);
    }
    .action-btns {
      display: flex;
      gap: 8px;
      flex-wrap: wrap;
    }
    .staff-form {
      display: flex;
      flex-direction: column;
      gap: 14px;
      .form-group {
        display: flex;
        flex-direction: column;
        gap: 6px;
        label {
          font-weight: 600;
          font-size: 13px;
          color: #334155;
        }
        .err-msg {
          color: #dc2626;
          font-size: 12px;
        }
      }
    }
  `]
})
export class SellerNhanVienComponent implements OnInit {
  private readonly duLieuService = inject(DuLieuService);
  private readonly thongBaoService = inject(ThongBaoService);
  private readonly fb = inject(FormBuilder);

  readonly danhSach = signal<NhanVienCuaHang[]>([]);
  readonly dangTai = signal<boolean>(true);
  readonly dangLuu = signal<boolean>(false);
  readonly matKhauHien = signal<Set<string>>(new Set());

  hienModal = false;
  hienModalDoiMk = false;
  nvDangDoiMk: NhanVienCuaHang | null = null;

  readonly form: FormGroup = this.fb.group({
    hoTen: ['', [Validators.required, Validators.minLength(2)]],
    email: ['', [Validators.required, Validators.email]],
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
}
