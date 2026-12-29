import { TestBed } from '@angular/core/testing';
import { ActivatedRouteSnapshot, Router, RouterStateSnapshot } from '@angular/router';
import { PLATFORM_ID, signal } from '@angular/core';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { isObservable, firstValueFrom, of, throwError } from 'rxjs';
import {
  adminGuard,
  sellerGuard,
  khachHangGuard,
  buyerPortalGuard,
  ownerGuard
} from './xac-thuc.guard';
import { XacThucService } from '../dich-vu/xac-thuc.service';
import { ThongBaoService } from '../dich-vu/thong-bao.service';
import { SellerStateService } from '../../seller/services/seller-state.service';
import { CuaHang } from '../../shared/mo-hinh/du-lieu.model';

describe('xac-thuc.guard (Ma trận phân quyền RBAC đầy đủ các Role)', () => {
  const dummyRoute = {} as ActivatedRouteSnapshot;
  const makeState = (url: string): RouterStateSnapshot => ({ url } as RouterStateSnapshot);

  let routerMock: { navigate: ReturnType<typeof vi.fn> };
  let thongBaoMock: {
    canhBao: ReturnType<typeof vi.fn>;
    thongTin: ReturnType<typeof vi.fn>;
  };
  let xacThucMock: {
    daDangNhap: ReturnType<typeof vi.fn>;
    isAdmin: ReturnType<typeof vi.fn>;
    isShopStaff: ReturnType<typeof vi.fn>;
    isCarrier: ReturnType<typeof vi.fn>;
    isCarrierLead: ReturnType<typeof vi.fn>;
  };
  let sellerStateMock: {
    cuaHang: ReturnType<typeof signal<CuaHang | null>>;
    taiThongTinShop: ReturnType<typeof vi.fn>;
  };

  async function resolveGuard(
    guardFn: typeof adminGuard | typeof sellerGuard | typeof khachHangGuard | typeof buyerPortalGuard | typeof ownerGuard,
    url = '/'
  ): Promise<boolean> {
    const res = TestBed.runInInjectionContext(() => guardFn(dummyRoute, makeState(url)));
    if (isObservable(res)) {
      return Boolean(await firstValueFrom(res));
    }
    if (res instanceof Promise) {
      return Boolean(await res);
    }
    return Boolean(res);
  }

  function setRole(role: 'guest' | 'admin' | 'buyer' | 'owner' | 'staff' | 'carrierLead' | 'carrierShipper'): void {
    xacThucMock.daDangNhap.mockReturnValue(role !== 'guest');
    xacThucMock.isAdmin.mockReturnValue(role === 'admin');
    xacThucMock.isShopStaff.mockReturnValue(role === 'staff');
    xacThucMock.isCarrier.mockReturnValue(role === 'carrierLead' || role === 'carrierShipper');
    xacThucMock.isCarrierLead.mockReturnValue(role === 'carrierLead');

    if (role === 'owner') {
      sellerStateMock.cuaHang.set({
        id: 'shop-1',
        ten: 'Shop Owner',
        slug: 'shop-owner',
        chuSoHuuId: 'u-owner',
        soDienThoai: '0901234567',
        email: 'owner@shop.vn',
        diaChi: 'HN',
        trangThai: 'HoatDong',
        phanTramHoaHong: 5,
        vaiTroTrongShop: 'Owner'
      });
    } else if (role === 'staff') {
      sellerStateMock.cuaHang.set({
        id: 'shop-1',
        ten: 'Shop Owner',
        slug: 'shop-owner',
        chuSoHuuId: 'u-owner',
        soDienThoai: '0901234567',
        email: 'staff@shop.vn',
        diaChi: 'HN',
        trangThai: 'HoatDong',
        phanTramHoaHong: 5,
        vaiTroTrongShop: 'Staff'
      });
    } else {
      sellerStateMock.cuaHang.set(null);
    }
  }

  beforeEach(() => {
    routerMock = { navigate: vi.fn() };
    thongBaoMock = {
      canhBao: vi.fn(),
      thongTin: vi.fn()
    };
    xacThucMock = {
      daDangNhap: vi.fn(() => false),
      isAdmin: vi.fn(() => false),
      isShopStaff: vi.fn(() => false),
      isCarrier: vi.fn(() => false),
      isCarrierLead: vi.fn(() => false)
    };
    sellerStateMock = {
      cuaHang: signal<CuaHang | null>(null),
      taiThongTinShop: vi.fn(() => of(null))
    };

    TestBed.configureTestingModule({
      providers: [
        { provide: PLATFORM_ID, useValue: 'browser' },
        { provide: Router, useValue: routerMock },
        { provide: ThongBaoService, useValue: thongBaoMock },
        { provide: XacThucService, useValue: xacThucMock },
        { provide: SellerStateService, useValue: sellerStateMock }
      ]
    });
  });

  describe('adminGuard', () => {
    it('cho phép Platform Admin truy cập /admin/*', async () => {
      setRole('admin');
      expect(await resolveGuard(adminGuard, '/admin/tong-quan')).toBe(true);
      expect(routerMock.navigate).not.toHaveBeenCalled();
    });

    it('chặn Khách hàng, Seller, ĐVVC và đẩy về /cua-hang', async () => {
      for (const role of ['buyer', 'owner', 'staff', 'carrierLead', 'carrierShipper'] as const) {
        vi.clearAllMocks();
        setRole(role);
        expect(await resolveGuard(adminGuard, '/admin/don-hang')).toBe(false);
        expect(routerMock.navigate).toHaveBeenCalledWith(['/cua-hang']);
        expect(thongBaoMock.canhBao).toHaveBeenCalled();
      }
    });

    it('đẩy Guest chưa đăng nhập về /dang-nhap', async () => {
      setRole('guest');
      expect(await resolveGuard(adminGuard, '/admin/tong-quan')).toBe(false);
      expect(routerMock.navigate).toHaveBeenCalledWith(['/dang-nhap'], {
        queryParams: { returnUrl: '/admin/tong-quan' }
      });
    });
  });

  describe('sellerGuard', () => {
    it('cho phép Khách hàng (mở shop), Chủ Shop và Nhân viên Shop vào Kênh Người Bán', async () => {
      for (const role of ['buyer', 'owner', 'staff'] as const) {
        setRole(role);
        expect(await resolveGuard(sellerGuard, '/seller/don-hang')).toBe(true);
      }
    });

    it('chặn Guest chưa đăng nhập và chuyển tới /dang-nhap', async () => {
      setRole('guest');
      expect(await resolveGuard(sellerGuard, '/seller')).toBe(false);
      expect(routerMock.navigate).toHaveBeenCalledWith(['/dang-nhap'], {
        queryParams: { returnUrl: '/seller' }
      });
    });

    it('chặn Admin sàn tham gia bán hàng và đẩy về /admin/tong-quan', async () => {
      setRole('admin');
      expect(await resolveGuard(sellerGuard, '/seller')).toBe(false);
      expect(routerMock.navigate).toHaveBeenCalledWith(['/admin/tong-quan']);
    });

    it('chặn CarrierLead về /van-chuyen và CarrierShipper về /shipper', async () => {
      setRole('carrierLead');
      expect(await resolveGuard(sellerGuard, '/seller')).toBe(false);
      expect(routerMock.navigate).toHaveBeenCalledWith(['/van-chuyen']);

      vi.clearAllMocks();
      setRole('carrierShipper');
      expect(await resolveGuard(sellerGuard, '/seller')).toBe(false);
      expect(routerMock.navigate).toHaveBeenCalledWith(['/shipper']);
    });
  });

  describe('khachHangGuard', () => {
    it('cho phép Khách hàng và Chủ Shop truy cập /don-hang-cua-toi và /vi-kdpay', async () => {
      for (const role of ['buyer', 'owner'] as const) {
        setRole(role);
        expect(await resolveGuard(khachHangGuard, '/vi-kdpay')).toBe(true);
      }
    });

    it('chặn Guest kèm returnUrl trang đích', async () => {
      setRole('guest');
      expect(await resolveGuard(khachHangGuard, '/don-hang-cua-toi')).toBe(false);
      expect(routerMock.navigate).toHaveBeenCalledWith(['/dang-nhap'], {
        queryParams: { tab: 'dang-nhap', returnUrl: '/don-hang-cua-toi' }
      });
    });

    it('chặn Admin về /admin/tong-quan và ShopStaff về /seller/don-hang', async () => {
      setRole('admin');
      expect(await resolveGuard(khachHangGuard, '/vi-kdpay')).toBe(false);
      expect(routerMock.navigate).toHaveBeenCalledWith(['/admin/tong-quan']);

      vi.clearAllMocks();
      setRole('staff');
      expect(await resolveGuard(khachHangGuard, '/don-hang-cua-toi')).toBe(false);
      expect(routerMock.navigate).toHaveBeenCalledWith(['/seller/don-hang']);
    });

    it('chặn CarrierLead và CarrierShipper khỏi khu vực Khách hàng / Ví KDpay', async () => {
      setRole('carrierLead');
      expect(await resolveGuard(khachHangGuard, '/vi-kdpay')).toBe(false);
      expect(routerMock.navigate).toHaveBeenCalledWith(['/van-chuyen']);

      vi.clearAllMocks();
      setRole('carrierShipper');
      expect(await resolveGuard(khachHangGuard, '/vi-kdpay')).toBe(false);
      expect(routerMock.navigate).toHaveBeenCalledWith(['/shipper']);
    });
  });

  describe('buyerPortalGuard', () => {
    it('cho phép Guest, Khách hàng, Chủ Shop và Admin (giám sát) truy cập Sàn Mua Sắm', async () => {
      for (const role of ['guest', 'buyer', 'owner', 'admin'] as const) {
        setRole(role);
        expect(await resolveGuard(buyerPortalGuard, '/cua-hang')).toBe(true);
      }
    });

    it('chặn ShopStaff về /seller/don-hang và ĐVVC về cổng vận chuyển tương ứng', async () => {
      setRole('staff');
      expect(await resolveGuard(buyerPortalGuard, '/cua-hang')).toBe(false);
      expect(routerMock.navigate).toHaveBeenCalledWith(['/seller/don-hang']);

      vi.clearAllMocks();
      setRole('carrierLead');
      expect(await resolveGuard(buyerPortalGuard, '/cua-hang')).toBe(false);
      expect(routerMock.navigate).toHaveBeenCalledWith(['/van-chuyen']);

      vi.clearAllMocks();
      setRole('carrierShipper');
      expect(await resolveGuard(buyerPortalGuard, '/cua-hang')).toBe(false);
      expect(routerMock.navigate).toHaveBeenCalledWith(['/shipper']);
    });
  });

  describe('ownerGuard', () => {
    it('cho phép Chủ Shop (Owner) từ cache hoặc tải bất đồng bộ qua taiThongTinShop', async () => {
      setRole('owner');
      expect(await resolveGuard(ownerGuard, '/seller/vi-tien')).toBe(true);

      sellerStateMock.cuaHang.set(null);
      sellerStateMock.taiThongTinShop.mockReturnValue(of({ vaiTroTrongShop: 'Owner' } as CuaHang));
      expect(await resolveGuard(ownerGuard, '/seller/nhan-vien')).toBe(true);
    });

    it('chặn Nhân viên Shop (Staff) khỏi Ví tiền, Nhân sự, Cài đặt (cả cache và async)', async () => {
      setRole('staff');
      expect(await resolveGuard(ownerGuard, '/seller/vi-tien')).toBe(false);
      expect(routerMock.navigate).toHaveBeenCalledWith(['/seller/don-hang']);

      vi.clearAllMocks();
      sellerStateMock.cuaHang.set(null);
      sellerStateMock.taiThongTinShop.mockReturnValue(of({ vaiTroTrongShop: 'Staff' } as CuaHang));
      expect(await resolveGuard(ownerGuard, '/seller/cai-dat')).toBe(false);
      expect(routerMock.navigate).toHaveBeenCalledWith(['/seller/don-hang']);
    });

    it('cho phép fallback an toàn nếu tải thông tin shop lỗi mạng', async () => {
      sellerStateMock.cuaHang.set(null);
      sellerStateMock.taiThongTinShop.mockReturnValue(throwError(() => new Error('Network error')));
      expect(await resolveGuard(ownerGuard, '/seller/vi-tien')).toBe(true);
    });
  });
});
