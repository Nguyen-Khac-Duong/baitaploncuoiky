import { Injectable, inject, signal, computed, effect } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { XacThucService } from '../../he-thong/dich-vu/xac-thuc.service';
import { CuaHang, ViCuaHang, ThongKeDashboard } from '../../shared/mo-hinh/du-lieu.model';

@Injectable({
  providedIn: 'root'
})
export class SellerStateService {
  private readonly duLieuService = inject(DuLieuService);
  private readonly xacThucService = inject(XacThucService);
  private lastUserId: string | null = null;

  constructor() {
    effect(() => {
      const user = this.xacThucService.currentUser();
      const uid = user?.id || null;
      if (uid !== this.lastUserId) {
        this.lastUserId = uid;
        this.cuaHang.set(null);
        this.viCuaHang.set(null);
        this.thongKe.set(null);
      }
    });
  }

  readonly dangTai = signal<boolean>(true);
  readonly cuaHang = signal<CuaHang | null>(null);
  readonly viCuaHang = signal<ViCuaHang | null>(null);
  readonly thongKe = signal<ThongKeDashboard | null>(null);
  readonly vaiTroTrongShop = computed<'Owner' | 'Staff'>(() =>
    this.cuaHang()?.vaiTroTrongShop === 'Staff' ? 'Staff' : 'Owner'
  );
  readonly laChuShop = computed<boolean>(() => this.vaiTroTrongShop() === 'Owner');

  taiThongTinShop(): Observable<CuaHang | null> {
    this.dangTai.set(true);
    return this.duLieuService.getMyStore().pipe(
      tap(shop => {
        this.cuaHang.set(shop);
        this.dangTai.set(false);
        if (shop && shop.trangThai === 'HoatDong') {
          this.taiDuLieuPhu();
        }
      })
    );
  }

  taiDuLieuPhu(): void {
    if (this.laChuShop()) {
      this.duLieuService.getMyWallet().subscribe({
        next: (wallet) => this.viCuaHang.set(wallet),
        error: (e) => console.warn('Lỗi tải ví:', e)
      });
    } else {
      this.viCuaHang.set(null);
    }

    this.duLieuService.getThongKeMyStore().subscribe({
      next: (stats) => this.thongKe.set(stats),
      error: (e) => console.warn('Lỗi thống kê:', e)
    });
  }
}
