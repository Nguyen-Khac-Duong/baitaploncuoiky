import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { XacThucService } from '../../he-thong/dich-vu/xac-thuc.service';
import { GiaoDichKDpay } from '../../shared/mo-hinh/du-lieu.model';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzButtonModule } from 'ng-zorro-antd/button';

@Component({
  selector: 'app-vi-kdpay',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    RouterLink,
    NzModalModule,
    NzSelectModule,
    NzInputModule,
    NzButtonModule
  ],
  templateUrl: './vi-kdpay.component.html',
  styleUrl: './vi-kdpay.component.scss'
})
export class ViKdpayComponent implements OnInit {
  readonly duLieuService = inject(DuLieuService);
  readonly xacThucService = inject(XacThucService);
  private readonly message = inject(NzMessageService);
  private readonly fb = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  readonly wallet = this.duLieuService.viKDpaySignal;
  readonly dangTai = signal<boolean>(false);
  readonly dangKichHoat = signal<boolean>(false);
  readonly returnUrl = signal<string | null>(null);
  readonly filterLoai = signal<string>('all');
  readonly danhSachGiaoDich = signal<GiaoDichKDpay[]>([]);

  readonly formKichHoat: FormGroup = this.fb.group({
    soDienThoai: ['', [Validators.required, Validators.pattern(/^(0|\+84)[0-9]{8,10}$/)]],
    maPin: ['', [Validators.required, Validators.pattern(/^\d{6}$/)]],
    tenNganHang: [''],
    soTaiKhoanNganHang: [''],
    tenChuTaiKhoan: ['']
  });

  // === MODAL NẠP TIỀN (VIETQR) ===
  hienModalNapTien: boolean = false;
  dangNapTien: boolean = false;
  soTienNap: number = 500000;
  readonly cacMucNapNhanh = [100000, 200000, 500000, 1000000, 2000000, 5000000];

  // === MODAL RÚT TIỀN (CƠ CHẾ A - STEPPER CHUYỂN TIẾP) ===
  hienModalRutTien: boolean = false;
  dangRutTien: boolean = false;
  buocRutTien = signal<1 | 2 | 3>(1);
  soTienRut: number = 100000;
  readonly cacMucRutNhanh = [500000, 2000000, 5000000, 10000000, 20000000];
  soTaiKhoanRut: string = '';
  tenNganHangRut: string = 'MBBank (Ngân Hàng Quân Đội)';
  tenChuTaiKhoanRut: string = '';
  maPinRut: string = '';
  maOtpRut: string = '';
  dangGuiOtp = signal<boolean>(false);
  otpCountdown = signal<number>(0);
  otpThongBao = signal<string>('');
  private otpTimerId: ReturnType<typeof setInterval> | null = null;

  // === MODAL QUẢN LÝ MÃ PIN ===
  hienModalPin: boolean = false;
  dangLuuPin = signal<boolean>(false);
  pinMode = signal<'setup' | 'change' | 'forgot'>('setup');

  readonly formThietLapPin: FormGroup = this.fb.group({
    maPin: ['', [Validators.required, Validators.pattern(/^\d{6}$/)]],
    xacNhanPin: ['', [Validators.required, Validators.pattern(/^\d{6}$/)]]
  });

  readonly formDoiPin: FormGroup = this.fb.group({
    maPinCu: ['', [Validators.required, Validators.pattern(/^\d{6}$/)]],
    maPinMoi: ['', [Validators.required, Validators.pattern(/^\d{6}$/)]],
    xacNhanPinMoi: ['', [Validators.required, Validators.pattern(/^\d{6}$/)]]
  });

  readonly formQuenPin: FormGroup = this.fb.group({
    matKhauDangNhap: ['', [Validators.required, Validators.minLength(4)]],
    maPinMoi: ['', [Validators.required, Validators.pattern(/^\d{6}$/)]],
    xacNhanPinMoi: ['', [Validators.required, Validators.pattern(/^\d{6}$/)]]
  });

  readonly danhSachNganHang = [
    'MBBank (Ngân Hàng Quân Đội)',
    'Vietcombank (Ngoại Thương Việt Nam)',
    'Techcombank (Kỹ Thương Việt Nam)',
    'VietinBank (Công Thương Việt Nam)',
    'BIDV (Đầu Tư và Phát Triển)',
    'ACB (Á Châu)',
    'VPBank (Việt Nam Thịnh Vượng)',
    'TPBank (Tiên Phong)'
  ];

  readonly giaoDichLoc = computed(() => {
    const loai = this.filterLoai();
    const list = this.danhSachGiaoDich();
    if (loai === 'all') return list;
    return list.filter(g => g.loaiGiaoDich === loai);
  });

  readonly kichThuocTrang = 6;
  readonly trangHienTai = signal<number>(1);
  readonly tongSoTrang = computed(() => Math.max(1, Math.ceil(this.giaoDichLoc().length / this.kichThuocTrang)));
  readonly giaoDichHienThi = computed(() => {
    const page = Math.min(this.trangHienTai(), this.tongSoTrang());
    const start = (page - 1) * this.kichThuocTrang;
    return this.giaoDichLoc().slice(start, start + this.kichThuocTrang);
  });

  chonFilterLoai(loai: string): void {
    this.filterLoai.set(loai);
    this.trangHienTai.set(1);
  }

  doiTrangLichSu(trang: number): void {
    const clamped = Math.max(1, Math.min(trang, this.tongSoTrang()));
    this.trangHienTai.set(clamped);
  }

  ngOnInit(): void {
    this.returnUrl.set(this.route.snapshot.queryParamMap.get('returnUrl'));
    if (this.xacThucService.daDangNhap()) {
      this.taiThongTinVi();
    }
  }

  quayLaiTrangTruoc(): void {
    const url = this.returnUrl();
    if (url) {
      this.router.navigateByUrl(url);
    }
  }

  taiThongTinVi(): void {
    this.dangTai.set(true);
    this.duLieuService.getViKDpay().subscribe({
      next: (w) => {
        this.dangTai.set(false);
        this.danhSachGiaoDich.set(w.giaoDichGanNhat || []);
        if (w.soTaiKhoanNganHang) this.soTaiKhoanRut = w.soTaiKhoanNganHang;
        if (w.tenNganHang) this.tenNganHangRut = w.tenNganHang;
        if (w.tenChuTaiKhoan) this.tenChuTaiKhoanRut = w.tenChuTaiKhoan;
      },
      error: (err) => {
        this.dangTai.set(false);
        console.error('Lỗi tải ví KDpay:', err);
      }
    });
  }

  kichHoatVi(): void {
    if (this.formKichHoat.invalid) {
      this.formKichHoat.markAllAsTouched();
      this.message.warning('Vui lòng nhập SĐT hợp lệ và mã PIN gồm đúng 6 chữ số!');
      return;
    }

    const v = this.formKichHoat.value;
    this.dangKichHoat.set(true);
    this.duLieuService.kichHoatViKDpay({
      soDienThoai: v.soDienThoai,
      maPin: v.maPin,
      tenNganHang: v.tenNganHang || undefined,
      soTaiKhoanNganHang: v.soTaiKhoanNganHang || undefined,
      tenChuTaiKhoan: v.tenChuTaiKhoan || undefined
    }).subscribe({
      next: (w) => {
        this.dangKichHoat.set(false);
        this.danhSachGiaoDich.set(w.giaoDichGanNhat || []);
        this.message.success('🎉 Kích hoạt Ví Điện Tử KDpay thành công!');
      },
      error: (err) => {
        this.dangKichHoat.set(false);
        this.message.error(err?.error?.error?.message || 'Không thể kích hoạt Ví KDpay lúc này!');
      }
    });
  }

  // --- NẠP TIỀN ---
  moModalNapTien(): void {
    this.hienModalNapTien = true;
  }

  chonMucNap(muc: number): void {
    this.soTienNap = muc;
  }

  getQrNapTienUrl(): string {
    const user = this.xacThucService.currentUser();
    const memo = `NAP_KDPAY_${user?.id?.substring(0, 8) || 'USER'}`;
    const acc = '19008888KD';
    const name = encodeURIComponent('VI TRUNG GIAN SAN KD');
    return `https://img.vietqr.io/image/MB-${acc}-compact2.png?amount=${this.soTienNap}&addInfo=${encodeURIComponent(memo)}&accountName=${name}`;
  }

  xacNhanDaChuyenKhoanNapTien(): void {
    if (this.soTienNap < 10000) {
      this.message.warning('Số tiền nạp tối thiểu là 10.000đ!');
      return;
    }

    this.dangNapTien = true;
    this.duLieuService.napTienKDpay({
      soTien: this.soTienNap,
      moTa: `Nạp ${this.formatTien(this.soTienNap)} vào Ví KDpay qua VietQR`
    }).subscribe({
      next: (w) => {
        this.dangNapTien = false;
        this.hienModalNapTien = false;
        this.message.success(`🎉 Nạp thành công ${this.formatTien(this.soTienNap)} vào Ví KDpay! Số dư mới: ${this.formatTien(w.soDuKhaDung)}.`);
        this.taiThongTinVi();
      },
      error: (err) => {
        this.dangNapTien = false;
        this.message.error(err?.error?.error?.message || 'Có lỗi xảy ra khi nạp tiền!');
      }
    });
  }

  // --- RÚT TIỀN (CƠ CHẾ A - 3 TẦNG) ---
  moModalRutTien(): void {
    const w = this.wallet();
    if (!w || w.soDuKhaDung < 50000) {
      this.message.warning('Số dư khả dụng tối thiểu để rút tiền là 50.000đ!');
      return;
    }
    if (!w.daCoPin) {
      this.message.info('Ví của bạn chưa có Mã PIN 6 số. Vui lòng thiết lập Mã PIN trước khi rút tiền!');
      this.moModalPin('setup');
      return;
    }
    const user = this.xacThucService.currentUser();
    if (!this.tenChuTaiKhoanRut && user?.hoTen) {
      this.tenChuTaiKhoanRut = user.hoTen.toUpperCase();
    }
    this.buocRutTien.set(1);
    this.maPinRut = '';
    this.maOtpRut = '';
    this.otpThongBao.set('');
    this.hienModalRutTien = true;
  }

  chonMucRutNhanh(muc: number): void {
    const khaDung = this.wallet()?.soDuKhaDung || 0;
    this.soTienRut = Math.min(muc, khaDung);
  }

  sangBuoc2Pin(): void {
    const w = this.wallet();
    if (!w) return;

    if (this.soTienRut < 50000) {
      this.message.warning('Số tiền rút tối thiểu là 50.000đ!');
      return;
    }
    if (this.soTienRut > w.soDuKhaDung) {
      this.message.error(`Số dư khả dụng (${this.formatTien(w.soDuKhaDung)}) không đủ để rút ${this.formatTien(this.soTienRut)}!`);
      return;
    }
    if (!this.soTaiKhoanRut.trim() || !this.tenChuTaiKhoanRut.trim()) {
      this.message.warning('Vui lòng nhập đầy đủ Số tài khoản và Tên chủ tài khoản nhận tiền!');
      return;
    }
    this.buocRutTien.set(2);
  }

  tongRutCongDonNgay(): number {
    return (this.wallet()?.tongDaRutTrongNgay || 0) + Number(this.soTienRut || 0);
  }

  canEmailOtp(): boolean {
    return this.tongRutCongDonNgay() >= 10000000;
  }

  canAdminDuyet(): boolean {
    return this.tongRutCongDonNgay() >= 50000000;
  }

  sangBuoc3Otp(): void {
    if (!/^\d{6}$/.test(this.maPinRut.trim())) {
      this.message.warning('Vui lòng nhập đúng Mã PIN gồm 6 chữ số!');
      return;
    }
    this.buocRutTien.set(3);
    if (this.otpCountdown() === 0 && !this.otpThongBao()) {
      this.guiOtpRutTien();
    }
  }

  guiOtpRutTien(): void {
    if (!this.canEmailOtp()) {
      this.message.info('Tổng rút trong ngày dưới 10.000.000đ chỉ cần Mã PIN, không cần Email OTP!');
      return;
    }
    this.dangGuiOtp.set(true);
    this.duLieuService.guiOtpRutTienKDpay(this.soTienRut).subscribe({
      next: (res) => {
        this.dangGuiOtp.set(false);
        this.otpThongBao.set(res.thongBao);
        this.message.success(res.thongBao);
        this.batDauDemNguocOtp(60);
      },
      error: (err) => {
        this.dangGuiOtp.set(false);
        this.message.error(err?.error?.error?.message || 'Không thể gửi mã Email OTP!');
      }
    });
  }

  private batDauDemNguocOtp(giay: number): void {
    if (this.otpTimerId) clearInterval(this.otpTimerId);
    this.otpCountdown.set(giay);
    this.otpTimerId = setInterval(() => {
      const next = this.otpCountdown() - 1;
      this.otpCountdown.set(Math.max(0, next));
      if (next <= 0 && this.otpTimerId) {
        clearInterval(this.otpTimerId);
        this.otpTimerId = null;
      }
    }, 1000);
  }

  xacNhanRutTien(): void {
    const w = this.wallet();
    if (!w) return;

    if (this.soTienRut < 50000) {
      this.message.warning('Số tiền rút tối thiểu là 50.000đ!');
      return;
    }

    if (this.soTienRut > w.soDuKhaDung) {
      this.message.error(`Số dư khả dụng (${this.formatTien(w.soDuKhaDung)}) không đủ để rút ${this.formatTien(this.soTienRut)}!`);
      return;
    }

    if (!this.soTaiKhoanRut.trim() || !this.tenChuTaiKhoanRut.trim()) {
      this.message.warning('Vui lòng nhập đầy đủ Số tài khoản và Tên chủ tài khoản nhận tiền!');
      return;
    }

    if (!/^\d{6}$/.test(this.maPinRut.trim())) {
      this.message.warning('Vui lòng nhập đúng Mã PIN gồm 6 chữ số!');
      return;
    }

    if (this.canEmailOtp() && !/^\d{6}$/.test(this.maOtpRut.trim())) {
      this.message.warning('Tổng rút trong ngày từ 10.000.000đ trở lên bắt buộc nhập mã Email OTP gồm 6 chữ số!');
      return;
    }

    const soTien = this.soTienRut;
    const stk = this.soTaiKhoanRut.trim();
    const canOtp = this.canEmailOtp();
    const canAdmin = this.canAdminDuyet();
    this.dangRutTien = true;
    this.duLieuService.rutTienKDpay({
      soTien,
      soTaiKhoan: stk,
      tenNganHang: this.tenNganHangRut,
      tenChuTaiKhoan: this.tenChuTaiKhoanRut.trim().toUpperCase(),
      maPin: this.maPinRut.trim(),
      maOtp: canOtp ? this.maOtpRut.trim() : undefined
    }).subscribe({
      next: () => {
        this.dangRutTien = false;
        this.hienModalRutTien = false;
        this.maPinRut = '';
        this.maOtpRut = '';
        if (!canAdmin) {
          this.message.success(`🎉 Giải ngân tức thì thành công ${this.formatTien(soTien)} về tài khoản ${stk}!`);
        } else {
          this.message.success(`⏳ Đã tạo lệnh rút ${this.formatTien(soTien)} về tài khoản ${stk}! Tổng rút trong ngày >= 50tr đang chờ Admin duyệt giải ngân.`);
        }
        this.taiThongTinVi();
      },
      error: (err) => {
        this.dangRutTien = false;
        this.message.error(err?.error?.error?.message || 'Có lỗi xảy ra khi tạo lệnh rút tiền!');
      }
    });
  }

  // --- QUẢN LÝ MÃ PIN ---
  moModalPin(mode?: 'setup' | 'change' | 'forgot'): void {
    const daCoPin = !!this.wallet()?.daCoPin;
    this.pinMode.set(mode ?? (daCoPin ? 'change' : 'setup'));
    this.formThietLapPin.reset();
    this.formDoiPin.reset();
    this.formQuenPin.reset();
    this.hienModalPin = true;
  }

  luuThietLapPin(): void {
    if (this.formThietLapPin.invalid) {
      this.formThietLapPin.markAllAsTouched();
      this.message.warning('Mã PIN phải gồm đúng 6 chữ số!');
      return;
    }
    const { maPin, xacNhanPin } = this.formThietLapPin.value;
    if (maPin !== xacNhanPin) {
      this.message.error('Xác nhận mã PIN không khớp!');
      return;
    }
    this.dangLuuPin.set(true);
    this.duLieuService.thietLapPinKDpay({ maPin }).subscribe({
      next: () => {
        this.dangLuuPin.set(false);
        this.hienModalPin = false;
        this.message.success('🔐 Thiết lập Mã PIN 6 số thành công!');
        this.taiThongTinVi();
      },
      error: (err) => {
        this.dangLuuPin.set(false);
        this.message.error(err?.error?.error?.message || 'Không thể thiết lập mã PIN!');
      }
    });
  }

  luuDoiPin(): void {
    if (this.formDoiPin.invalid) {
      this.formDoiPin.markAllAsTouched();
      this.message.warning('Vui lòng nhập đầy đủ PIN cũ và PIN mới gồm 6 chữ số!');
      return;
    }
    const { maPinCu, maPinMoi, xacNhanPinMoi } = this.formDoiPin.value;
    if (maPinMoi !== xacNhanPinMoi) {
      this.message.error('Xác nhận mã PIN mới không khớp!');
      return;
    }
    this.dangLuuPin.set(true);
    this.duLieuService.doiPinKDpay({ maPinCu, maPinMoi }).subscribe({
      next: () => {
        this.dangLuuPin.set(false);
        this.hienModalPin = false;
        this.message.success('🔐 Đổi Mã PIN thành công!');
      },
      error: (err) => {
        this.dangLuuPin.set(false);
        this.message.error(err?.error?.error?.message || 'Không thể đổi mã PIN!');
      }
    });
  }

  luuQuenPin(): void {
    if (this.formQuenPin.invalid) {
      this.formQuenPin.markAllAsTouched();
      this.message.warning('Vui lòng nhập mật khẩu đăng nhập và Mã PIN mới gồm 6 chữ số!');
      return;
    }
    const { matKhauDangNhap, maPinMoi, xacNhanPinMoi } = this.formQuenPin.value;
    if (maPinMoi !== xacNhanPinMoi) {
      this.message.error('Xác nhận mã PIN mới không khớp!');
      return;
    }
    this.dangLuuPin.set(true);
    this.duLieuService.datLaiPinBangMatKhauKDpay({ matKhauDangNhap, maPinMoi }).subscribe({
      next: () => {
        this.dangLuuPin.set(false);
        this.hienModalPin = false;
        this.message.success('🔐 Đặt lại Mã PIN mới thành công!');
        this.taiThongTinVi();
      },
      error: (err) => {
        this.dangLuuPin.set(false);
        this.message.error(err?.error?.error?.message || 'Không thể đặt lại mã PIN!');
      }
    });
  }

  formatTien(gia: number | undefined | null): string {
    const val = Number(gia || 0);
    return new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(isNaN(val) ? 0 : val);
  }

  getBadgeClass(loai: string): string {
    switch (loai) {
      case 'NapTien': return 'type-deposit';
      case 'ThanhToanDonHang': return 'type-payment';
      case 'HoanTienHuyDon': return 'type-refund';
      case 'NhanTienBanHang': return 'type-seller';
      case 'RutTien': return 'type-withdraw';
      default: return 'type-default';
    }
  }

  getLoaiText(loai: string): string {
    switch (loai) {
      case 'NapTien': return 'Nạp Tiền';
      case 'ThanhToanDonHang': return 'Thanh Toán Đơn';
      case 'HoanTienHuyDon': return 'Hoàn Tiền Hủy Đơn';
      case 'NhanTienBanHang': return 'Doanh Thu Bán Hàng';
      case 'RutTien': return 'Rút Tiền';
      default: return loai;
    }
  }
}
