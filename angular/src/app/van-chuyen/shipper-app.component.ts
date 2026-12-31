import { from, catchError, concatMap, map, of, toArray } from 'rxjs';
import { AnhKienComponent } from '../shared/anh-kien.component';
import { watchOrders } from '../shared/order-updates';
import { BienNhanCodComponent } from './bien-nhan-cod.component';
import { stages } from '../shared/models/kd-express';
import { Component, OnInit, OnDestroy, ViewChild, ElementRef, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormControl, Validators } from '@angular/forms';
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
  imports: [AnhKienComponent,
    CommonModule,
    BienNhanCodComponent,
    FormsModule, ReactiveFormsModule,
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
  private readonly orderUpdates = watchOrders(() => this.taiDonHang());
  @ViewChild('shipperBillCanvas') shipperBillCanvas?: ElementRef<HTMLCanvasElement>;

  private readonly duLieuService = inject(DuLieuService);
  readonly xacThucService = inject(XacThucService);
  readonly stages = stages;
  readonly dangDieuPhoi = signal(false);

  readonly baoLoiKien = signal<string | null>(null);
  readonly lyDoLay = new FormControl('', {
    nonNullable: true,
    validators: [Validators.required, Validators.pattern(/^\S[\s\S]{3,}\S$/), Validators.maxLength(500)]
  });

  baoLayThatBai(dh: DonHang): void {
    if (this.lyDoLay.invalid || this.baoLoiKien() !== dh.id) return;
    this.dieuPhoi(dh, 'PICKUP_FAILED');
  }

  dieuPhoi(dh: DonHang, action: string, amount = 0, orders = [dh]): void {
    if (this.dangDieuPhoi()) return;
    this.dangDieuPhoi.set(true);
    this.duLieuService.dieuPhoi(orders, action, amount,
      action === 'PICKUP_FAILED' ? this.lyDoLay.value : undefined).subscribe({
      next: () => {
        this.dangDieuPhoi.set(false);
        this.baoLoiKien.set(null);
        this.message.success('Đã cập nhật vận đơn');
        this.taiDonHang();
      },
      error: (err: unknown) => {
        this.dangDieuPhoi.set(false);
        this.message.error(trichXuatThongBaoLoi(err, 'Không thể cập nhật vận đơn'));
      }
    });
  }

  private readonly message = inject(NzMessageService);

  readonly profile = signal<NhanVienVanChuyen | null>(null);
  readonly dangDangNhap = signal<boolean>(false);
  emailShipper = '';
  matKhauShipper = '';

  readonly tab = signal<'lay_hang' | 'quet_ma' | 'giao_hang' | 'thu_ho_cod'>('lay_hang');
  readonly cheDoQuet = signal<'pickup' | 'handover' | 'delivery'>('pickup');
  readonly locGiaoHang = signal<'can_giao' | 'giao_lai' | 'da_xong' | 'all'>('can_giao');
  readonly danhSach = signal<DonHang[]>([]);
  readonly dangXuLy = signal<boolean>(false);

  // Scanner state
  readonly cameraDangChay = signal<boolean>(false);
  readonly loiCamera = signal<string>('');
  readonly scanBanner = signal<{ type: 'success' | 'duplicate' | 'error'; text: string } | null>(null);
  readonly lichSuQuet = signal<ScanHistoryItem[]>([]);
  readonly maQuetThuCong = new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(128)] });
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
  readonly donCanGiao = computed(() => this.danhSach().filter(x => x.trangThai === 'dang_giao' || (x.dangThuHoi && x.changVanChuyen !== 'DELIVERED')));
  readonly donGiaoLai = computed(() => this.danhSach().filter(x => x.trangThai === 'dang_giao' && !!x.ghiChuVanChuyen));
  readonly donDaXong = computed(() => this.danhSach().filter(x => x.trangThai === 'hoan_thanh' || x.trangThai === 'da_huy'));

  readonly nhomShopLayHang = computed<ShopPickupGroup[]>(() => {
    const groups = new Map<string, ShopPickupGroup>();
    for (const dh of this.donChoLay()) {
      const tenShop = dh.tenCuaHang || 'Gian hàng';
      const key = JSON.stringify([dh.cuaHangId ?? tenShop, dh.diaChiShop]);
      const existing = groups.get(key);
      if (existing) {
        existing.orders.push(dh);
      } else {
        groups.set(key, {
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
  readonly donCodDaGiao = computed(() => this.danhSach().filter(x => (x.changVanChuyen === 'DELIVERED' || x.trangThai === 'hoan_thanh') && x.phuongThucThanhToan === 'COD' && x.tongTien > 0));
  readonly donCodChuaNop = computed(() => this.donCodDaGiao().filter(x => !x.daNopCod));
  readonly trachNhiem = computed(() => this.danhSach().reduce((total, d) => total + (d.trachNhiem ?? 0), 0));
  readonly choLapPhieu = computed(() => this.donCodChuaNop().filter(d => !d.phieuCod));
  readonly tongCodChuaNop = computed(() =>
    this.donCodChuaNop().reduce((sum, x) => sum + Number(x.tongTien || 0) - (x.codDaNhan ?? 0), 0)
  );

  ngOnInit(): void {
      if (this.xacThucService.daDangNhap() && this.xacThucService.isCarrierShipper()) {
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
          if (res && this.xacThucService.isCarrierShipper()) {
            this.message.success('Đăng nhập thành công!');
            this.taiDonHang();
          } else if (res) {
            this.xacThucService.dangXuat(true);
            this.message.error('Tài khoản này không phải tài khoản Shipper / ĐVVC!');
          } else {
            this.message.error('Sai tài khoản hoặc mật khẩu!');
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
    this.tab.set('lay_hang');
    this.cheDoQuet.set('pickup');
    this.lichSuQuet.set([]);
    this.matKhauShipper = '';
    this.danhSach.set([]);
    this.anhLay.set({});
    this.daChonLay.set(new Set());
  }

  taiDonHang(): void {
      this.duLieuService.getCarrierProfile().subscribe({
        next: (p) => {
          if (p?.nhiemVu === 'DELIVERY' && !this.profile()) {
            this.tab.set('giao_hang');
            this.cheDoQuet.set('handover');
          }
          this.profile.set(p);
        }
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

  chuyenSangQuet(mode: 'pickup' | 'handover' | 'delivery'): void {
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
    const code = this.maQuetThuCong.value.trim();
    if (!code) return;
    this.maQuetThuCong.reset();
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

    const found = this.danhSach().find(d => (d.maVanDon || '').toUpperCase() === code);
    if (this.dangDocAnh()) return;
    if (this.cheDoQuet() !== 'pickup') {
      if (!found) {
        this.phanHoiQuet(code, 'error', 'Không tìm thấy vận đơn được phân công');
        return;
      }
      if (found.ngoaiLeKho) {
        this.phanHoiQuet(code, 'error', 'Kiện đang có biên bản ngoại lệ');
        return;
      }
      if (this.cheDoQuet() === 'handover') {
        const stage = found.changVanChuyen;
        const action = stage === 'OUT_WAIT' ? 'OUT' : stage === 'RETURN_OUT_WAIT' ? 'RETURN_OUT' :
          stage === 'REVERSE_READY' ? 'REVERSE_PICK' : null;
        if (!action) {
          this.phanHoiQuet(code, 'error', 'Kiện chưa đến bước nhận bàn giao');
          return;
        }
        if (this.dangDieuPhoi()) return;
        this.dangDieuPhoi.set(true);
        this.duLieuService.dieuPhoi([found], action).subscribe({
          next: () => {
            this.dangDieuPhoi.set(false);
            this.phanHoiQuet(code, 'success', 'Đã nhận kiện ' + found.maDon);
            this.taiDonHang();
          },
          error: (err: unknown) => {
            this.dangDieuPhoi.set(false);
            this.phanHoiQuet(code, 'error', trichXuatThongBaoLoi(err, 'Chưa nhận được kiện'));
          }
        });
        return;
      }
      if (found.trangThai !== 'dang_giao' || found.changVanChuyen !== 'OUT') {
        this.phanHoiQuet(code, 'error', 'Chỉ giao cho khách sau khi xuất kho giao');
        return;
      }
      this.phanHoiQuet(code, 'success', 'Mở đơn ' + found.maDon);
      this.chuyenTab('giao_hang');
      this.moSheetThanhCong(found);
      return;
    }

    this.duLieuService.quetLayHang({
      maVanDon: code,
      anhLay: found ? this.anhLay()[found.id] : undefined,
      shipperId: this.profile()?.hoTen
    }).subscribe({
      next: (updated) => {
        if (found) {
          const photos = {...this.anhLay()};
          delete photos[found.id];
          this.anhLay.set(photos);
          if (this.daChonLay().has(found.id)) this.chonLay(found.id);
        }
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

  readonly daChonLay = signal<Set<string>>(new Set());
  readonly anhLay = signal<Record<string,string>>({});
  readonly dangDocAnh = signal(false);

  chonLay(id: string): void {
    const next = new Set(this.daChonLay());
    if (next.has(id)) next.delete(id);
    else next.add(id);
    this.daChonLay.set(next);
  }

  soKienChon(grp: ShopPickupGroup): number {
    return grp.orders.filter(o => this.daChonLay().has(o.id)).length;
  }

  xacNhanLayTatCaShop(grp: ShopPickupGroup): void {
    if (this.dangXuLy() || this.dangDocAnh()) return;
    const selected = grp.orders.filter(o => this.daChonLay().has(o.id));
    const orders = selected.length ? selected : grp.orders.filter(o => !o.lyDoLayThatBai);
    if (!orders.length) { this.message.warning('Chọn lại kiện đã hẹn trước khi lấy'); return; }
    this.dangXuLy.set(true);
    from(orders).pipe(
      concatMap(o => this.duLieuService.quetLayHang({
        maVanDon: o.maVanDon ?? '', shipperId: this.profile()?.hoTen, anhLay: this.anhLay()[o.id]
      }).pipe(map(() => ({o, ok: true})), catchError(() => of({o, ok: false})))),
      toArray()
    ).subscribe(results => {
      const failed = results.filter(r => !r.ok);
      const photos = {...this.anhLay()};
      const selectedIds = new Set(this.daChonLay());
      for (const {o, ok} of results) {
        if (ok) { delete photos[o.id]; selectedIds.delete(o.id); }
      }
      this.daChonLay.set(selectedIds);
      this.anhLay.set(photos);
      this.dangXuLy.set(false);
      if (failed.length) this.message.warning('Chưa lấy được ' + failed.map(r => r.o.maVanDon).join(', '));
      else this.message.success('Đã lấy ' + results.length + ' kiện của ' + grp.tenShop);
      this.taiDonHang();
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

  onChonAnhPod(event: Event, pickupId?: string): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file || this.dangDocAnh()) return;
    const deliveryId = this.donDangChon?.id;
    input.value = '';
    if (!['image/jpeg', 'image/png'].includes(file.type) || file.size > 3145728) {
      this.message.warning('Chọn JPG hoặc PNG tối đa 3 MB');
      return;
    }
    this.dangDocAnh.set(true);
    const reader = new FileReader();
    reader.onloadend = () => {
      this.dangDocAnh.set(false);
      if (typeof reader.result !== 'string') { this.message.error('Không đọc được ảnh'); return; }
      if (pickupId) this.anhLay.update(all => ({...all, [pickupId]: String(reader.result)}));
      else if (this.donDangChon?.id === deliveryId) this.anhPodUrl.set(reader.result);
    };
    reader.readAsDataURL(file);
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

  nopTienCodVeBuuCuc(dh: DonHang): void {
    if (this.dangXuLy()) return;
    const ids = this.choLapPhieu().filter(x => x.id === dh.id).map(x => x.id);
    if (ids.length === 0) return;
    this.dangXuLy.set(true);
    this.duLieuService.nopTienCod({
      donHangIds: ids,
      shipperId: this.profile()?.hoTen
    }).subscribe({
      next: (count) => {
        this.dangXuLy.set(false);
        this.message.success(`Đã lập phiếu, chờ xác nhận COD của ${count} đơn về Bưu cục!`);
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
