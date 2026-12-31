import { catchError, forkJoin, of } from 'rxjs';
import { AnhKienComponent } from '../shared/anh-kien.component';
import { SoDoiSoatComponent } from '../shared/so-doi-soat.component';
import { toSignal } from '@angular/core/rxjs-interop';
import { watchOrders } from '../shared/order-updates';
import { BienNhanCodComponent } from './bien-nhan-cod.component';

import { ButToan, stages } from '../shared/models/kd-express';
import { Component, OnInit, ViewChild, ElementRef, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzPopconfirmModule } from 'ng-zorro-antd/popconfirm';
import { NzMessageService } from 'ng-zorro-antd/message';
import JsBarcode from 'jsbarcode';
import { DuLieuService } from '../he-thong/dich-vu/du-lieu.service';
import { XacThucService } from '../he-thong/dich-vu/xac-thuc.service';
import { DonHang, NhanVienVanChuyen } from '../shared/mo-hinh/du-lieu.model';
import { trichXuatThongBaoLoi } from '../he-thong/tien-ich/loi-api.helper';

interface CsvParsedRow {
  maDon: string;
  tenKhachHang: string;
  soDienThoai: string;
  diaChi: string;
  cod: string;
}

@Component({
  selector: 'app-van-chuyen-portal',
  standalone: true,
  imports: [AnhKienComponent,SoDoiSoatComponent,
    CommonModule,
    BienNhanCodComponent,
    FormsModule,
    ReactiveFormsModule,
    RouterLink,
    NzButtonModule,
    NzSelectModule,
    NzTableModule,
    NzTagModule,
    NzInputModule,
    NzIconModule,
    NzModalModule,
    NzPopconfirmModule
  ],
  templateUrl: './van-chuyen-portal.component.html',
  styleUrl: './van-chuyen-portal.component.scss'
})
export class VanChuyenPortalComponent implements OnInit {
  private readonly orderUpdates = watchOrders(() => this.taiDuLieu());
  @ViewChild('barcodeCanvas') barcodeCanvas?: ElementRef<HTMLCanvasElement>;

  private readonly duLieuService = inject(DuLieuService);
  readonly xacThucService = inject(XacThucService);
  private readonly fb = inject(FormBuilder);
  readonly giaForm = this.fb.nonNullable.group({
    phienBan: 0,
    khuVucXa: ['', Validators.maxLength(512)],
    noiThanh: [0, [Validators.required, Validators.min(0), Validators.max(10000000), Validators.pattern(/^\d+$/)]],
    noiTinh: [0, [Validators.required, Validators.min(0), Validators.max(10000000), Validators.pattern(/^\d+$/)]],
    lienTinh: [0, [Validators.required, Validators.min(0), Validators.max(10000000), Validators.pattern(/^\d+$/)]],
    vungXa: [0, [Validators.required, Validators.min(0), Validators.max(10000000), Validators.pattern(/^\d+$/)]],
    buoc500G: [0, [Validators.required, Validators.min(0), Validators.max(10000000), Validators.pattern(/^\d+$/)]],
    giaoNhanh: [0, [Validators.required, Validators.min(0), Validators.max(10000000), Validators.pattern(/^\d+$/)]],
    congKenh: [0, [Validators.required, Validators.min(0), Validators.max(10000000), Validators.pattern(/^\d+$/)]],
    gioiHanGiao: [3, [Validators.required, Validators.min(1), Validators.max(10), Validators.pattern(/^[0-9]+$/)]],
    phiHoan: [0, [Validators.required, Validators.min(0), Validators.max(10000000), Validators.pattern(/^\d+$/)]],
  });

  taiGia(): void {
    this.duLieuService.bangCuoc().subscribe({
      next: data => this.giaForm.reset(data),
      error: () => this.message.error('Không tải được bảng giá')
    });
  }

  luuGia(): void {
    if (this.giaForm.invalid || !this.giaForm.controls.phienBan.value) return;
    this.duLieuService.luuBangCuoc(this.giaForm.getRawValue()).subscribe({
      next: data => {
        this.giaForm.reset(data);
        this.message.success('Bảng giá đã áp dụng cho đơn mới');
      },
      error: (err: unknown) => this.message.error(trichXuatThongBaoLoi(err, 'Không lưu được bảng giá'))
    });
  }

  readonly nhanTien = this.fb.nonNullable.control(0, [Validators.required, Validators.min(1), Validators.pattern(/^\d+$/)]);
  readonly phieu = signal<DonHang | null>(null);

  readonly so = signal<ButToan[]>([]);
  readonly loiSo = signal(false);
  readonly timSo = this.fb.nonNullable.control('');
  private readonly tuKhoaSo = toSignal(this.timSo.valueChanges, { initialValue: '' });
  readonly lichSu = computed(() => {
    const key = this.tuKhoaSo().trim().toLowerCase();
    if (!key) return this.so();
    const ids = new Set(this.danhSach().filter(d => d.maVanDon?.toLowerCase().includes(key)).map(d => d.id));
    return this.so().filter(l => ids.has(l.donHangId) ||
      [l.maDon, l.chungTu, l.tenShop, l.loai].some(x => x?.toLowerCase().includes(key)));
  });
  readonly choKiem = computed(() => this.danhSach().filter(d => d.phieuCod && !d.daNopCod &&
    d.tongTien > (d.codDaNhan ?? 0) && !d.daQuyetToan && d.trangThai !== 'da_huy'));
  readonly tong = computed(() => {
    const cho = this.danhSach().filter(x => ['hoan_thanh', 'tu_choi_tra_hang'].includes(x.trangThai) && !x.daChotVanChuyen && !x.daQuyetToan);
    const totals = this.so().reduce((t, line) => {
      t.no += line.noShipper;
      t.thuBoiThuong += line.thuBoiThuong ?? 0;
      t.quy += line.quyCod;
      if (line.loai === 'RECEIVE') t.daNhan += line.quyCod;
      if (line.loai === 'EXCESS' || line.loai === 'EXCESS_RETURN') t.treo += line.quyCod;
      if (line.loai === 'LOSS' || line.loai === 'LOSS_STOCK') t.boiThuong += line.tienShop;
      if (line.loai === 'RETURN_FEE') t.hoan += line.cuoc;
      else t.cuoc += line.cuoc;

      return t;
    }, { no: 0, thuBoiThuong: 0, quy: 0, daNhan: 0, treo: 0, cuoc: 0, hoan: 0, boiThuong: 0 });
    return { ...totals,
      rong: totals.cuoc + totals.hoan + totals.thuBoiThuong - totals.boiThuong,
      codChoChot: this.choChot().reduce((n,d) => n + (d.phuongThucThanhToan === 'COD' ? d.tongTien : 0), 0),
      cuocChoChot: this.choChot().reduce((n,d) => n + (d.phiVanChuyen ?? 0) - (d.taiTroExpress ?? 0), 0),
      traSan: this.choChot().reduce((n,d) => n + Math.max(0, this.chuyenSan(d)), 0),
      sanTra: this.choChot().reduce((n,d) => n + Math.max(0, -this.chuyenSan(d)), 0),
      duKien: cho.reduce((n,d) => n + (d.phiVanChuyen ?? 0) - (d.taiTroExpress ?? 0), 0)
    };
  });

  moKiemDem(d: DonHang): void {
    if (this.dangDieuPhoi() || this.dangTai() || this.loiSo()) return;
    const current = this.choKiem().find(x => x.id === d.id);
    if (!current) return;
    this.nhanTien.reset(current.tongTien - (current.codDaNhan ?? 0));
    this.phieu.set(current);
  }

  duDieuKien(d: DonHang): boolean {
    return !d.ngoaiLeKho && ['hoan_thanh', 'tu_choi_tra_hang'].includes(d.trangThai) && !d.daChotVanChuyen && !d.daQuyetToan &&
      d.changVanChuyen === 'DELIVERED' && !d.trangThaiHoanTien && !d.dangThuHoi &&
      (d.phuongThucThanhToan === 'COD' ? !!d.daNopCod || d.tongTien === 0 : !!d.daThanhToan);
  }

  readonly choChot = computed(() => this.danhSach().filter(d => this.duDieuKien(d)));
  readonly khoGiu = computed(() => this.danhSach().filter(d => this.taiKho(d))
    .reduce((sum,d) => sum + (d.giaTriDangGiu ?? 0), 0));
  taiKho(d: DonHang): boolean {
    return ['WAREHOUSE', 'OUT_WAIT', 'RETURN_STOCK', 'RETURN_OUT_WAIT'].includes(d.changVanChuyen ?? '');
  }
  chuyenSan(d: DonHang): number {
    return (d.phuongThucThanhToan === 'COD' ? d.tongTien : 0) - (d.phiVanChuyen ?? 0) + (d.taiTroExpress ?? 0);
  }
  dongTien(d: DonHang): string {
    const amount = this.chuyenSan(d);
    if (!amount) return 'Không phát sinh chuyển tiền';
    return (amount > 0 ? 'Chuyển sàn ' : 'Sàn trả cước ') + Math.abs(amount).toLocaleString('vi-VN') + ' đ';
  }

  readonly stages = stages;
  readonly dangDieuPhoi = signal(false);

  dieuPhoi(dh: DonHang, action: string, amount = 0, orders = [dh]): void {
    if (this.dangDieuPhoi()) return;
    this.dangDieuPhoi.set(true);
    const reason = action === 'LOSS' || action === 'HOLD' || action === 'RESOLVE' || action.startsWith('FEE_') ? this.noiDung.value.trim() : undefined;
    this.duLieuService.dieuPhoi(orders, action, amount, reason).subscribe({
      next: count => {
        this.dangDieuPhoi.set(false);
        this.phieu.set(null);
        this.bienBan.set(null);

        if (action === 'RECEIVE' || action === 'RECEIVE_EXTRA') {
          const left = dh.tongTien - (dh.codDaNhan ?? 0) - amount;
          if (!count) this.message.warning('Khoản này đã được ghi nhận trước đó. Đang tải lại phiếu.');
          else if (left > 0) this.message.success(`Đã nhận ${amount.toLocaleString('vi-VN')} đ. Phiếu còn thiếu ${left.toLocaleString('vi-VN')} đ.`);
          else this.message.success(`Đã nhận đủ COD cho ${dh.maVanDon}. Phiếu đã đóng.`);
        } else this.message.success('Đã cập nhật vận đơn');
        this.taiDuLieu();
      },
      error: (err: unknown) => {
        this.dangDieuPhoi.set(false);
        this.message.error(trichXuatThongBaoLoi(err, 'Không thể cập nhật vận đơn'));
      }
    });
  }

  private readonly message = inject(NzMessageService);

  readonly authTab = signal<'login' | 'register'>('login');
  readonly activeTab = signal<'orders' | 'shippers'>('orders');
  readonly dangAuth = signal<boolean>(false);
  readonly profile = signal<NhanVienVanChuyen | null>(null);

  readonly tuKhoa = signal<string>('');
  readonly danhSach = signal<DonHang[]>([]);
  readonly maKiemKe = this.fb.nonNullable.control('');
  private readonly danhSachKiem = toSignal(this.maKiemKe.valueChanges, { initialValue: '' });
  readonly kiemKe = computed(() => {
    const expected = new Set(this.danhSach()
      .filter(d => ['WAREHOUSE', 'RETURN_STOCK', 'OUT_WAIT', 'RETURN_OUT_WAIT'].includes(d.changVanChuyen ?? ''))
      .map(d => d.maVanDon?.trim().toUpperCase() ?? '').filter(Boolean));
    const counted = new Set<string>();
    const duplicate = new Set<string>();
    for (const code of this.danhSachKiem().trim().toUpperCase().split(/[\s,;]+/).filter(Boolean)) {
      if (counted.has(code)) duplicate.add(code);
      counted.add(code);
    }
    return {
      expected: expected.size, counted: counted.size, duplicate: [...duplicate],
      missing: [...expected].filter(code => !counted.has(code)),
      extra: [...counted].filter(code => !expected.has(code))
    };
  });

  readonly danhSachShipper = signal<NhanVienVanChuyen[]>([]);
  readonly dangTai = signal<boolean>(false);
  readonly dangTaoVanDon = signal<boolean>(false);
  readonly csvRows = signal<CsvParsedRow[]>([]);
  readonly tenFileCsv = signal<string>('');

  readonly matKhauHien = signal<Set<string>>(new Set());
  hienModalThemShipper = false;
  hienModalDoiMk = false;
  dangLuuShipper = signal<boolean>(false);
  shipperDangSua: NhanVienVanChuyen | null = null;

  hienModalTem = false;
  donXemTem: DonHang | null = null;

  readonly formLogin: FormGroup = this.fb.group({
    email: ['', [Validators.required]],
    matKhau: ['', [Validators.required]]
  });

  readonly formRegister: FormGroup = this.fb.group({
    hoTen: ['', [Validators.required, Validators.minLength(2)]],
    donViVanChuyen: ['J&T Express', [Validators.required]],
    email: ['', [Validators.required, Validators.email]],
    matKhau: ['', [Validators.required, Validators.minLength(6)]]
  });

  readonly formShipper: FormGroup = this.fb.group({
    hoTen: ['', [Validators.required, Validators.minLength(2)]],
    email: ['', [Validators.required, Validators.email]],
    matKhau: ['', [Validators.required, Validators.minLength(6)]]
  });

  readonly formDoiMk: FormGroup = this.fb.group({
    matKhauMoi: ['', [Validators.required, Validators.minLength(6)]]
  });

  readonly danhSachShipperHoatDong = computed(() => this.danhSachShipper().filter(s => s.dangHoatDong));
  readonly maNhap = this.fb.nonNullable.control('', [Validators.required, Validators.maxLength(128)]);
  quetNhapKho(): void {
    if (this.dangDieuPhoi() || this.maNhap.invalid) return;
    const code = this.maNhap.value.trim().toUpperCase();
    const rows = this.danhSach().filter(d => d.maVanDon?.trim().toUpperCase() === code);
    if (!code || rows.length !== 1) {
      this.message.error('Không xác định được một vận đơn duy nhất của bưu cục');
      return;
    }
    const row = rows[0];
    const stage = row.changVanChuyen;
    if (row.ngoaiLeKho || (stage !== 'IN_WAIT' && stage !== 'RETURN_IN_WAIT')) {
      this.message.error('Kiện đang bị giữ hoặc chưa đến bước nhập kho');
      return;
    }
    this.maNhap.reset();
    this.dieuPhoi(row, stage === 'RETURN_IN_WAIT' ? 'RETURN_IN' : 'IN');
  }

  readonly locKho = signal('');
  readonly tuoiKho = signal(0);
  readonly soLanNhap = computed(() => {
    const counts = new Map<string, number>();
    for (const entry of this.so()) {
      if (entry.loai === 'IN') counts.set(entry.donHangId, (counts.get(entry.donHangId) ?? 0) + 1);
    }
    return counts;
  });
  gioTon(dh: DonHang): number {
    if (!dh.nhapKhoLuc || !['WAREHOUSE', 'RETURN_STOCK', 'OUT_WAIT', 'RETURN_OUT_WAIT'].includes(dh.changVanChuyen ?? '')) return -1;
    const time = Date.parse(dh.nhapKhoLuc);
    return Number.isFinite(time) ? Math.max(0, Math.floor((Date.now() - time) / 3600000)) : -1;
  }
  readonly benChiu = this.fb.nonNullable.control('PLATFORM', Validators.required);
  readonly bienBan = signal<DonHang | null>(null);
  readonly noiDung = this.fb.nonNullable.control('', [Validators.required, Validators.minLength(5), Validators.maxLength(500)]);
  readonly danhSachLoc = computed(() => {
    const kw = this.tuKhoa().trim().toLowerCase();
    const area = this.locKho();
    const hours = this.tuoiKho();
    const counts = this.soLanNhap();
    return this.danhSach().filter(dh => {
      if (hours > 0 && this.gioTon(dh) < hours) return false;
      if (!area) return true;
      if (area === 'HOLD') return !!dh.ngoaiLeKho;
      if (dh.ngoaiLeKho) return false;
      if (area === 'NEW' || area === 'REDISPATCH') {
        const arrivals = counts.get(dh.id) ?? 0;
        return ['WAREHOUSE', 'OUT_WAIT'].includes(dh.changVanChuyen ?? '') && (area === 'NEW' ? arrivals === 1 : arrivals > 1);
      }
      return dh.changVanChuyen === area;
    }).filter(dh =>
      !kw || (dh.tenCuaHang ?? '').toLowerCase().includes(kw) ||
      (dh.maVanDon || '').toLowerCase().includes(kw) ||
      dh.maDon.toLowerCase().includes(kw) ||
      dh.tenKhachHang.toLowerCase().includes(kw) ||
      (dh.soDienThoai || '').includes(kw)
    );
  });

  ngOnInit(): void {
      if (this.xacThucService.daDangNhap() && this.xacThucService.isCarrierLead()) {
        this.taiDuLieu();
      }
    }

    dangNhapLead(): void {
      if(this.formLogin.invalid) return;
      const { email, matKhau } = this.formLogin.value;
      this.dangAuth.set(true);
      this.xacThucService.dangNhap(email, matKhau).subscribe({
        next: (res) => {
          this.dangAuth.set(false);
          if (res && this.xacThucService.isCarrierLead()) {
            this.message.success('Đăng nhập Bưu cục thành công!');
            this.taiDuLieu();
          } else if (res) {
            this.xacThucService.dangXuat(true);
            this.message.error('Tài khoản này không có quyền Trưởng Bưu Cục (CarrierLead)!');
          } else {
            this.message.error('Sai tài khoản hoặc mật khẩu!');
          }
        },
        error: () => {
          this.dangAuth.set(false);
          this.message.error('Đăng nhập thất bại!');
        }
      });
    }

      dangKyLead(): void {
        if (this.formRegister.invalid) return;
        const val = this.formRegister.value;
        this.dangAuth.set(true);
        this.duLieuService.dangKyLeadVanChuyen(val).subscribe({
          next: () => {
            this.xacThucService.dangNhap(val.email, val.matKhau).subscribe({
              next: () => {
                this.dangAuth.set(false);
                this.message.success('Đã tạo tài khoản Trưởng Bưu Cục thành công!');
                this.taiDuLieu();
              },
              error: () => this.dangAuth.set(false)
            });
          },
          error: (err) => {
            this.dangAuth.set(false);
            this.message.error(trichXuatThongBaoLoi(err, 'Không thể đăng ký Trưởng Bưu Cục!'));
          }
        });
      }

  dangXuat(): void {
        this.xacThucService.dangXuat(true);
        this.profile.set(null);
        this.danhSach.set([]);
        this.danhSachShipper.set([]);
      }

        taiDuLieu(): void {
          this.dangTai.set(true);
          this.loiSo.set(false);
          this.duLieuService.getCarrierProfile().subscribe({
            next: (p) => this.profile.set(p)
          });
          forkJoin({ lines: this.duLieuService.soVanChuyen().pipe(catchError(() => {
            this.loiSo.set(true);
            return of<ButToan[]>([]);
          })), orders: this.duLieuService.getShipperOrders() })
            .subscribe({
              next: ({ lines, orders }) => {
                this.so.set(lines);
                this.danhSach.set(orders);
                this.dangTai.set(false);
              },
              error: () => {
                this.loiSo.set(true);
                this.dangTai.set(false);
                this.message.error('Không tải được sổ hoặc vận đơn. Vui lòng làm mới.');
              }
            });
          this.duLieuService.getMyShippers().subscribe({
            next: (list) => this.danhSachShipper.set(list)
          });
        }

        timNhanVienIdTheoUserId(userId ?: string): string | null {
          if (!userId) return null;
          const found = this.danhSachShipper().find(s => s.nguoiDungId === userId);
          return found ? found.id : null;
        }

        ganShipper(dh: DonHang, shipperNhanVienId: string | null): void {
          this.duLieuService.ganShipperChoDon({
            donHangId: dh.id,
            shipperNhanVienId
          }).subscribe({
            next: (res) => {
              this.danhSach.update(list => list.map(item =>
                item.id === dh.id ? { ...item, shipperId: res.shipperId, tenShipper: res.tenShipper } : item
              ));
              this.message.success(res.tenShipper ? `Đã điều phối cho Shipper ${res.tenShipper}` : 'Đã bỏ gán Shipper');
            },
            error: (err) => this.message.error(trichXuatThongBaoLoi(err, 'Không thể gán Shipper!'))
          });
        }

        moModalThemShipper(): void {
          this.formShipper.reset();
          this.hienModalThemShipper = true;
        }

        luuShipper(): void {
          if(this.formShipper.invalid) return;
          this.dangLuuShipper.set(true);
          this.duLieuService.taoShipper(this.formShipper.value).subscribe({
            next: (sp) => {
              this.dangLuuShipper.set(false);
              this.hienModalThemShipper = false;
              this.danhSachShipper.update(list => [sp, ...list]);
              this.message.success(`Đã cấp tài khoản Shipper ${sp.hoTen}!`);
            },
            error: (err) => {
              this.dangLuuShipper.set(false);
              this.message.error(trichXuatThongBaoLoi(err, 'Không thể tạo Shipper!'));
            }
          });
        }

        moModalDoiMkShipper(sp: NhanVienVanChuyen): void {
          this.shipperDangSua = sp;
          this.formDoiMk.reset();
          this.hienModalDoiMk = true;
        }

        luuMkMoiShipper(): void {
          if(!this.shipperDangSua || this.formDoiMk.invalid) return;
          const sp = this.shipperDangSua;
          const matKhauMoi = String(this.formDoiMk.value.matKhauMoi || '');
          this.dangLuuShipper.set(true);
          this.duLieuService.datLaiMatKhauShipper(sp.id, matKhauMoi).subscribe({
            next: () => {
              this.dangLuuShipper.set(false);
              this.hienModalDoiMk = false;
              this.danhSachShipper.update(list => list.map(x => x.id === sp.id ? { ...x, matKhau: matKhauMoi } : x));
              this.message.success(`Đã đổi mật khẩu cho Shipper ${sp.hoTen}!`);
            },
            error: (err) => {
              this.dangLuuShipper.set(false);
              this.message.error(trichXuatThongBaoLoi(err, 'Không thể đổi mật khẩu!'));
            }
          });
        }

        doiTrangThaiShipper(sp: NhanVienVanChuyen): void {
          this.duLieuService.doiTrangThaiShipper(sp.id).subscribe({
            next: (updated) => {
              this.danhSachShipper.update(list => list.map(x => x.id === updated.id ? updated : x));
              this.message.success(updated.dangHoatDong ? `Đã mở khóa ${updated.hoTen}` : `Đã khóa ${updated.hoTen}`);
            },
            error: (err) => this.message.error(trichXuatThongBaoLoi(err, 'Lỗi cập nhật trạng thái!'))
          });
        }

        xoaShipper(id: string): void {
          this.duLieuService.xoaShipper(id).subscribe({
            next: () => {
              this.danhSachShipper.update(list => list.filter(x => x.id !== id));
              this.message.success('Đã xóa Shipper!');
            },
            error: (err) => this.message.error(trichXuatThongBaoLoi(err, 'Không thể xóa Shipper!'))
          });
        }

        toggleHienMk(id: string): void {
          this.matKhauHien.update(set => {
            const next = new Set(set);
            if (next.has(id)) next.delete(id);
            else next.add(id);
            return next;
          });
        }

        copyText(text: string, msg: string): void {
          if(typeof navigator !== 'undefined' && navigator.clipboard) {
          navigator.clipboard.writeText(text).then(() => this.message.success(msg));
        }
      }

  onCsvSelected(event: Event): void {
        const input = event.target as HTMLInputElement;
        const file = input.files?.[0];
        if (!file) return;
        this.tenFileCsv.set(file.name);
        const reader = new FileReader();
        reader.onload = () => {
          const text = String(reader.result || '').replace(/^\uFEFF/, '');
          const lines = text.split(/\r?\n/).map(l => l.trim()).filter(l => l.length > 0);
          if (lines.length < 2) {
            this.message.warning('File CSV không có dữ liệu đơn hàng!');
            return;
          }
          const parsed: CsvParsedRow[] = [];
          for (let i = 1; i < lines.length; i++) {
            const cols = this.parseCsvLine(lines[i]);
            const maDon = (cols[0] || '').trim().replace(/^#/, '');
            if (!maDon) continue;
            parsed.push({
              maDon,
              tenKhachHang: cols[3] || '',
              soDienThoai: cols[4] || '',
              diaChi: cols[5] || '',
              cod: cols[8] || '0'
            });
          }
          this.csvRows.set(parsed);
        };
        reader.readAsText(file, 'utf-8');
        input.value = '';
      }

  private parseCsvLine(line: string): string[] {
        const result: string[] = [];
        let current = '';
        let inQuotes = false;
        for (let i = 0; i < line.length; i++) {
          const ch = line[i];
          if (ch === '"') {
          if (inQuotes && line[i + 1] === '"') { current += '"'; i++; }
          else inQuotes = !inQuotes;
        } else if(ch === ',' && !inQuotes) { result.push(current); current = ''; }
      else current += ch;
  }
    result.push(current);
    return result;
  }

xoaFileCsv(): void {
  this.csvRows.set([]);
  this.tenFileCsv.set('');
}

taoVanDonTuCsv(): void {
  const maDons = this.csvRows().map(r => r.maDon);
  if (!maDons.length || this.dangTaoVanDon()) return;
  this.dangTaoVanDon.set(true);
  this.duLieuService.taoVanDonTuMaDon({
    maDons,
      donViVanChuyen: 'KDExpress'
  }).subscribe({
    next: (res) => {
      this.dangTaoVanDon.set(false);
      const issued = new Set(res.map(d => d.maDon.toUpperCase()));
      const pending = this.csvRows().filter(row => !issued.has(row.maDon.trim().replace(/^#+/, '').toUpperCase()));
      if (pending.length) {
        this.csvRows.set(pending.map(row => ({ ...row, cod: 'Chưa xác minh' })));
        this.message.warning(`Đã cấp ${res.length} mã. Còn ${pending.length} đơn chưa cấp trong bảng. Kiểm tra mã đơn, trạng thái và xác nhận thanh toán.`);
      } else {
        this.xoaFileCsv();
        this.message.success(`Đã tiếp nhận và cấp ${res.length} mã vận đơn!`);
      }
      this.taiDuLieu();
    },
    error: (err) => {
      this.dangTaoVanDon.set(false);
      this.message.error(trichXuatThongBaoLoi(err, 'Không thể tạo vận đơn từ CSV!'));
    }
  });
}

moModalTem(dh: DonHang): void {
  this.donXemTem = dh;
  this.hienModalTem = true;
  setTimeout(() => {
  if (this.barcodeCanvas?.nativeElement && dh.maVanDon) {
    JsBarcode(this.barcodeCanvas.nativeElement, dh.maVanDon, {
          format: 'CODE128', lineColor: '#0f172a', width: 2.2, height: 72, displayValue: true, fontSize: 16, margin: 14
    });
  }
}, 50);
  }

taiAnhTem(): void {
  const canvas = this.barcodeCanvas?.nativeElement;
  if(!canvas || !this.donXemTem?.maVanDon) return;
const a = document.createElement('a');
a.href = canvas.toDataURL('image/png');
a.download = `tem-${this.donXemTem.maVanDon}.png`;
a.click();
  }

inTem(): void {
  window.print();
}

tinhTongSoLuong(dh: DonHang): number {
  return (dh.chiTiet || []).reduce((sum, ct) => sum + Number(ct.soLuong || 0), 0);
}

formatTien(gia: number | undefined | null): string {
  return new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(gia || 0);
}

layTenTrangThai(trangThai: string): string {
  const map: Record<string, string> = {
    cho_lay_hang: 'Chờ Shipper lấy hàng',
    dang_giao: 'Đang giao hàng',
    hoan_thanh: 'Giao thành công',
    da_huy: 'Hoàn hàng / Đã hủy'
  };
  return map[trangThai] || trangThai;
}

layMauTrangThai(trangThai: string): string {
  switch (trangThai) {
    case 'cho_lay_hang': return 'cyan';
    case 'dang_giao': return 'processing';
    case 'hoan_thanh': return 'success';
    case 'da_huy': return 'error';
    default: return 'default';
  }
}
}
