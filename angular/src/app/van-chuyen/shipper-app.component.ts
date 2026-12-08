import { Component, OnInit, OnDestroy, ViewChild, ElementRef, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { Html5Qrcode, Html5QrcodeSupportedFormats } from 'html5-qrcode';
import JsBarcode from 'jsbarcode';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzMessageService } from 'ng-zorro-antd/message';
import { DuLieuService } from '../he-thong/dich-vu/du-lieu.service';
import { XacThucService } from '../he-thong/dich-vu/xac-thuc.service';
import { DonHang, NhanVienVanChuyen } from '../shared/mo-hinh/du-lieu.model';
import { trichXuatThongBaoLoi } from '../he-thong/tien-ich/loi-api.helper';

interface ShipperSession {
  tenTaiXe: string;
  donViVanChuyen: string;
}

interface ScanHistoryItem {
  id: string;
  maVanDon: string;
  trangThai: 'success' | 'duplicate' | 'error';
  thongBao: string;
  thoiGian: Date;
}

interface ShopPickupGroup {
  tenShop: string;
  diaChiShop: string;
  orders: DonHang[];
}

const STORAGE_SHIPPER_SESSION = 'mock_shipper_session';

@Component({
  selector: 'app-shipper-app',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    RouterLink,
    NzButtonModule,
    NzTagModule,
    NzInputModule,
    NzSelectModule,
    NzIconModule,
    NzCheckboxModule
  ],
  templateUrl: './shipper-app.component.html',
  styleUrl: './shipper-app.component.scss'
})
export class ShipperAppComponent implements OnInit, OnDestroy {
  @ViewChild('shipperBillCanvas') shipperBillCanvas?: ElementRef<HTMLCanvasElement>;

  private readonly duLieuService = inject(DuLieuService);
  readonly xacThucService = inject(XacThucService);
  private readonly message = inject(NzMessageService);

  readonly profile = signal<NhanVienVanChuyen | null>(null);
  readonly dangDangNhap = signal<boolean>(false);
  emailShipper = '';
  matKhauShipper = '';

  readonly tab = signal<'lay_hang' | 'quet_ma' | 'giao_hang' | 'thu_ho_cod'>('lay_hang');
  readonly cheDoQuet = signal<'pickup' | 'delivery'>('pickup');
  readonly locGiaoHang = signal<'can_giao' | 'giao_lai' | 'da_xong' | 'all'>('can_giao');
  readonly danhSach = signal<DonHang[]>([]);
  readonly dangXuLy = signal<boolean>(false);

  // Scanner state
  readonly cameraDangChay = signal<boolean>(false);
  readonly loiCamera = signal<string>('');
  readonly scanBanner = signal<{ type: 'success' | 'duplicate' | 'error'; text: string } | null>(null);
  readonly lichSuQuet = signal<ScanHistoryItem[]>([]);
  maQuetThuCong = '';
  private html5QrCode: Html5Qrcode | null = null;
  private facingMode: 'environment' | 'user' = 'environment';
  private readonly lastScannedAt = new Map<string, number>();
  private bannerTimer: ReturnType<typeof setTimeout> | null = null;
  private audioCtx: AudioContext | null = null;

  tenTaiXeNhap = '';
  dvvcNhap = 'J&T Express';

  // Bottom sheet state
  readonly sheetMode = signal<'none' | 'success' | 'fail' | 'bill'>('none');
  readonly anhPodUrl = signal<string>('');
  donDangChon: DonHang | null = null;
  daThuDuCod = true;
  ghiChuGiaoHang = 'Đã giao tận tay khách hàng';
  lyDoThatBai = 'Khách không nghe máy';
  ghiChuThatBai = '';

  readonly donChoLay = computed(() => this.danhSach().filter(x => x.trangThai === 'cho_lay_hang'));
  readonly donCanGiao = computed(() => this.danhSach().filter(x => x.trangThai === 'dang_giao'));
  readonly donGiaoLai = computed(() => this.danhSach().filter(x => x.trangThai === 'dang_giao' && !!x.ghiChuVanChuyen));
  readonly donDaXong = computed(() => this.danhSach().filter(x => x.trangThai === 'hoan_thanh' || x.trangThai === 'da_huy'));

  readonly nhomShopLayHang = computed<ShopPickupGroup[]>(() => {
    const groups = new Map<string, ShopPickupGroup>();
    for (const dh of this.donChoLay()) {
      const tenShop = dh.tenCuaHang || 'Gian hàng';
      const existing = groups.get(tenShop);
      if (existing) {
        existing.orders.push(dh);
      } else {
        groups.set(tenShop, {
          tenShop,
          diaChiShop: dh.diaChiShop || 'Kho gian hàng',
          orders: [dh]
        });
      }
    }
    return Array.from(groups.values());
  });

  readonly danhSachGiaoHienThi = computed(() => {
    const f = this.locGiaoHang();
    if (f === 'can_giao') return this.donCanGiao();
    if (f === 'giao_lai') return this.donGiaoLai();
    if (f === 'da_xong') return this.donDaXong();
    return [...this.donCanGiao(), ...this.donDaXong()];
  });

  readonly soLuongQuetThanhCong = computed(() => this.lichSuQuet().filter(x => x.trangThai === 'success').length);
  readonly soDonThanhCong = computed(() => this.danhSach().filter(x => x.trangThai === 'hoan_thanh').length);
  readonly soDonHoan = computed(() => this.danhSach().filter(x => x.trangThai === 'da_huy').length);
  readonly donCodDaGiao = computed(() => this.danhSach().filter(x => x.trangThai === 'hoan_thanh' && !x.daThanhToan));
  readonly donCodChuaNop = computed(() => this.donCodDaGiao().filter(x => !x.daNopCod));
  readonly tongCodChuaNop = computed(() =>
    this.donCodChuaNop().reduce((sum, x) => sum + Number(x.tongTien || 0), 0)
  );

  ngOnInit(): void {
      if (this.xacThucService.daDangNhap() && this.xacThucService.isCarrier()) {
        this.taiDonHang();
      }
    }

    ngOnDestroy(): void {
      void this.dungCamera();
      if(this.bannerTimer) clearTimeout(this.bannerTimer);
    }

      dangNhapShipper(): void {
        if(!this.emailShipper.trim() || !this.matKhauShipper) {
        this.message.warning('Vui lòng nhập Email và Mật khẩu Shipper!');
        return;
      }
      this.dangDangNhap.set(true);
      this.xacThucService.dangNhap(this.emailShipper.trim(), this.matKhauShipper).subscribe({
        next: (res) => {
          this.dangDangNhap.set(false);
          if (res && this.xacThucService.isCarrier()) {
            this.message.success('Đăng nhập ca trực thành công!');
            this.taiDonHang();
          } else if (res) {
            this.xacThucService.dangXuat(true);
            this.message.error('Tài khoản này không phải tài khoản Shipper / ĐVVC!');
          } else {
            this.message.error('Sai email hoặc mật khẩu!');
          }
        },
        error: () => {
          this.dangDangNhap.set(false);
          this.message.error('Đăng nhập thất bại!');
        }
      });
    }

    dangXuat(): void {
      void this.dungCamera();
    this.xacThucService.dangXuat(true);
    this.profile.set(null);
    this.danhSach.set([]);
  }

  taiDonHang(): void {
      this.duLieuService.getCarrierProfile().subscribe({
        next: (p) => this.profile.set(p)
      });
      this.duLieuService.getShipperOrders().subscribe({
        next: (res) => this.danhSach.set(res),
        error: (err) => this.message.error(trichXuatThongBaoLoi(err, 'Không tải được đơn hàng ĐVVC!'))
      });
    }

  chuyenTab(t: 'lay_hang' | 'quet_ma' | 'giao_hang' | 'thu_ho_cod'): void {
      if(this.tab() === 'quet_ma' && t !== 'quet_ma') {
      void this.dungCamera();
    }
    this.tab.set(t);
    if (t === 'quet_ma') {
      setTimeout(() => void this.batCamera(), 150);
    }
  }

  chuyenSangQuet(mode: 'pickup' | 'delivery'): void {
    this.cheDoQuet.set(mode);
    this.chuyenTab('quet_ma');
  }

  async toggleCamera(): Promise<void> {
    if (this.cameraDangChay()) {
      await this.dungCamera();
    } else {
      await this.batCamera();
    }
  }

  async doiCamera(): Promise<void> {
    this.facingMode = this.facingMode === 'environment' ? 'user' : 'environment';
    await this.dungCamera();
    await this.batCamera();
  }

  async batCamera(): Promise<void> {
    if (this.cameraDangChay()) return;
    this.loiCamera.set('');
    try {
      const host = document.getElementById('kd-qr-reader');
      if (!host) return;
      this.html5QrCode = new Html5Qrcode('kd-qr-reader', {
        formatsToSupport: [Html5QrcodeSupportedFormats.CODE_128, Html5QrcodeSupportedFormats.QR_CODE],
        verbose: false
      });
      await this.html5QrCode.start(
        { facingMode: this.facingMode },
        { fps: 15, qrbox: { width: 280, height: 150 } },
        (decodedText) => this.onScanSuccess(decodedText),
        () => { /* ignore per-frame miss */ }
      );
      this.cameraDangChay.set(true);
    } catch {
      this.cameraDangChay.set(false);
      this.loiCamera.set('Không truy cập được Camera (kiểm tra quyền hoặc dùng ô nhập mã bên dưới).');
    }
  }

  async dungCamera(): Promise<void> {
    if (this.html5QrCode) {
      try {
        if (this.cameraDangChay()) {
          await this.html5QrCode.stop();
        }
        this.html5QrCode.clear();
      } catch {
        // ignore cleanup error
      }
      this.html5QrCode = null;
    }
    this.cameraDangChay.set(false);
  }

  async quetTuAnh(event: Event): Promise<void> {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) return;
    input.value = '';

    try {
      const tempScanner = new Html5Qrcode('kd-qr-file-tmp', {
        formatsToSupport: [Html5QrcodeSupportedFormats.CODE_128, Html5QrcodeSupportedFormats.QR_CODE],
        verbose: false
      });
      const decodedText = await tempScanner.scanFile(file, false);
      tempScanner.clear();
      this.onScanSuccess(decodedText);
    } catch {
      this.hienScanBanner('error', 'Không đọc được mã vạch từ ảnh này!');
      this.phatAmThanh(false);
    }
  }

  xuLyMaQuetThuCong(): void {
    const code = this.maQuetThuCong.trim();
    if (!code) return;
    this.maQuetThuCong = '';
    this.onScanSuccess(code);
  }

  private onScanSuccess(rawCode: string): void {
    const code = rawCode.trim().toUpperCase();
    if (!code) return;

    // Debounce 2 giây chống quét đúp liên thanh
    const now = Date.now();
    const prev = this.lastScannedAt.get(code);
    if (prev && now - prev < 2000) {
      return;
    }
    this.lastScannedAt.set(code, now);

    if (this.cheDoQuet() === 'delivery') {
      const found = this.danhSach().find(d => (d.maVanDon || '').toUpperCase() === code);
      if (!found) {
        this.phanHoiQuet(code, 'error', 'Không tìm thấy vận đơn trong ca trực');
        return;
      }
      this.phanHoiQuet(code, 'success', `Đã tìm thấy đơn #${found.maDon} — mở giao hàng`);
      this.chuyenTab('giao_hang');
      if (found.trangThai === 'dang_giao') {
        this.moSheetThanhCong(found);
      }
      return;
    }

    this.duLieuService.quetLayHang({
      maVanDon: code,
      shipperId: this.profile()?.hoTen
    }).subscribe({
      next: (updated) => {
        this.phanHoiQuet(code, 'success', `Đã lấy đơn #${updated.maDon} (${updated.tenKhachHang})`);
        this.taiDonHang();
      },
      error: (err) => {
        const errCode = err?.error?.error?.code || String(err?.status || '');
        const msg = trichXuatThongBaoLoi(err, 'Mã vận đơn không hợp lệ!');
        if (errCode === '409') {
          this.phanHoiQuet(code, 'duplicate', msg);
        } else {
          this.phanHoiQuet(code, 'error', msg);
        }
      }
    });
  }

  private phanHoiQuet(maVanDon: string, trangThai: 'success' | 'duplicate' | 'error', thongBao: string): void {
    if (trangThai === 'success') {
      this.lichSuQuet.update(list => [
        { id: `${Date.now()}-${Math.random()}`, maVanDon, trangThai, thongBao, thoiGian: new Date() },
        ...list
      ]);
    }
    this.hienScanBanner(trangThai, `${maVanDon}: ${thongBao}`);
    this.phatAmThanh(trangThai === 'success');
    this.rungThietBi(trangThai === 'success');
  }

  private hienScanBanner(type: 'success' | 'duplicate' | 'error', text: string): void {
    this.scanBanner.set({ type, text });
    if (this.bannerTimer) clearTimeout(this.bannerTimer);
    this.bannerTimer = setTimeout(() => this.scanBanner.set(null), 1500);
  }

  private phatAmThanh(thanhCong: boolean): void {
    try {
      if (typeof window === 'undefined') return;
      const AudioCtx = window.AudioContext || (window as unknown as { webkitAudioContext: typeof AudioContext }).webkitAudioContext;
      if (!AudioCtx) return;
      this.audioCtx ??= new AudioCtx();
      const ctx = this.audioCtx;
      if (thanhCong) {
        this.beep(ctx, 1000, 0.12, 0);
      } else {
        this.beep(ctx, 300, 0.1, 0);
        this.beep(ctx, 300, 0.1, 0.16);
      }
    } catch {
      // ignore audio block
    }
  }

  private beep(ctx: AudioContext, freq: number, durationSec: number, delaySec: number): void {
    const osc = ctx.createOscillator();
    const gain = ctx.createGain();
    osc.type = 'sine';
    osc.frequency.value = freq;
    gain.gain.value = 0.2;
    osc.connect(gain);
    gain.connect(ctx.destination);
    const start = ctx.currentTime + delaySec;
    osc.start(start);
    osc.stop(start + durationSec);
  }

  private rungThietBi(thanhCong: boolean): void {
    if (typeof navigator !== 'undefined' && 'vibrate' in navigator) {
      navigator.vibrate(thanhCong ? 100 : [150, 50, 150]);
    }
  }

  xacNhanLayTatCaShop(grp: ShopPickupGroup): void {
    const codes = grp.orders.map(o => o.maVanDon).filter((m): m is string => !!m);
    if (codes.length === 0) return;

    this.dangXuLy.set(true);
    let done = 0;
    codes.forEach(maVanDon => {
        this.duLieuService.quetLayHang({ maVanDon, shipperId: this.profile()?.hoTen }).subscribe({
          next: () => {
            done++;
            if (done === codes.length) {
              this.dangXuLy.set(false);
              this.message.success(`Đã lấy toàn bộ ${codes.length} đơn của ${grp.tenShop}!`);
              this.taiDonHang();
            }
          },
          error: () => {
            done++;
            if (done === codes.length) {
              this.dangXuLy.set(false);
              this.taiDonHang();
            }
          }
        });
      });
    }

  moSheetThanhCong(dh: DonHang): void {
      this.donDangChon = dh;
      this.anhPodUrl.set('');
      this.daThuDuCod = true;
      this.ghiChuGiaoHang = 'Đã giao tận tay khách hàng';
      this.sheetMode.set('success');
    }

  moSheetThatBai(dh: DonHang): void {
      this.donDangChon = dh;
      this.lyDoThatBai = 'Khách không nghe máy';
      this.ghiChuThatBai = '';
      this.sheetMode.set('fail');
    }

  moSheetBill(dh: DonHang): void {
      this.donDangChon = dh;
      this.sheetMode.set('bill');
      setTimeout(() => {
        if (this.shipperBillCanvas?.nativeElement && dh.maVanDon) {
          JsBarcode(this.shipperBillCanvas.nativeElement, dh.maVanDon, {
            format: 'CODE128', lineColor: '#0f172a', width: 2, height: 56, displayValue: true, fontSize: 14, margin: 8
          });
        }
      }, 40);
    }

  tinhTongSoLuong(dh: DonHang): number {
      return (dh.chiTiet || []).reduce((sum, ct) => sum + Number(ct.soLuong || 0), 0);
    }

  dongSheet(): void {
      this.sheetMode.set('none');
      this.donDangChon = null;
    }

  onChonAnhPod(event: Event): void {
      const input = event.target as HTMLInputElement;
      const file = input.files?.[0];
      if(!file) return;

      this.duLieuService.uploadHinhAnh(file).subscribe({
        next: (res) => {
          this.anhPodUrl.set(res.url);
          this.message.success('Đã tải ảnh POD!');
        },
        error: () => {
          const reader = new FileReader();
          reader.onload = () => this.anhPodUrl.set(String(reader.result || '').slice(0, 2000));
          reader.readAsDataURL(file);
        }
      });
    }

  xacNhanGiaoThanhCong(): void {
      if(!this.donDangChon?.maVanDon) return;
    this.dangXuLy.set(true);
    this.duLieuService.xuLyWebhookVanChuyen({
      maVanDon: this.donDangChon.maVanDon,
      suKien: 'DELIVERED',
      ghiChu: this.ghiChuGiaoHang.trim() || undefined,
      anhPOD: this.anhPodUrl() || undefined
    }).subscribe({
      next: () => {
        this.dangXuLy.set(false);
        this.message.success(`Giao thành công ${this.donDangChon?.maVanDon}!`);
        this.dongSheet();
        this.taiDonHang();
      },
      error: (err) => {
        this.dangXuLy.set(false);
        this.message.error(trichXuatThongBaoLoi(err, 'Lỗi xác nhận giao thành công!'));
      }
    });
  }

  guiKetQuaThatBai(suKien: 'RETRY_DELIVERY' | 'DELIVERY_FAILED'): void {
    if (!this.donDangChon?.maVanDon) return;
    const ghiChu = this.ghiChuThatBai.trim()
      ? `${this.lyDoThatBai}: ${this.ghiChuThatBai.trim()}`
      : this.lyDoThatBai;

    this.dangXuLy.set(true);
    this.duLieuService.xuLyWebhookVanChuyen({
      maVanDon: this.donDangChon.maVanDon,
      suKien,
      ghiChu
    }).subscribe({
      next: () => {
        this.dangXuLy.set(false);
        this.message.success(
          suKien === 'RETRY_DELIVERY'
            ? `Đã ghi nhận hẹn giao lại ${this.donDangChon?.maVanDon}`
            : `Đã hoàn hàng ${this.donDangChon?.maVanDon} về Shop!`
        );
        this.dongSheet();
        this.taiDonHang();
      },
      error: (err) => {
        this.dangXuLy.set(false);
        this.message.error(trichXuatThongBaoLoi(err, 'Lỗi cập nhật trạng thái!'));
      }
    });
  }

  nopTienCodVeBuuCuc(): void {
    const ids = this.donCodChuaNop().map(x => x.id);
    if (ids.length === 0) return;
    this.dangXuLy.set(true);
    this.duLieuService.nopTienCod({
      donHangIds: ids,
      shipperId: this.profile()?.hoTen
    }).subscribe({
      next: (count) => {
        this.dangXuLy.set(false);
        this.message.success(`Đã bàn giao tiền mặt COD của ${count} đơn về Bưu cục!`);
        this.taiDonHang();
      },
      error: (err) => {
        this.dangXuLy.set(false);
        this.message.error(trichXuatThongBaoLoi(err, 'Lỗi nộp tiền COD!'));
      }
    });
  }

  encodeQuery(text: string): string {
    return encodeURIComponent(text || '');
  }

  formatTien(gia: number | undefined | null): string {
    return new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(gia || 0);
  }
}
