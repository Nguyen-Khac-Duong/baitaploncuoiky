import { TestBed } from '@angular/core/testing';
import { signal } from '@angular/core';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { firstValueFrom, of } from 'rxjs';
import { SellerStateService } from './seller-state.service';
import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { XacThucService } from '../../he-thong/dich-vu/xac-thuc.service';
import { CuaHang, NguoiDung, ThongKeDashboard, ViCuaHang } from '../../shared/mo-hinh/du-lieu.model';

describe('SellerStateService (Phân quyền Owner vs Staff & đồng bộ phiên)', () => {
  let service: SellerStateService;
  let currentUserSig: ReturnType<typeof signal<NguoiDung | null>>;
  let duLieuMock: {
    getMyStore: ReturnType<typeof vi.fn>;
    getMyWallet: ReturnType<typeof vi.fn>;
    getThongKeMyStore: ReturnType<typeof vi.fn>;
  };

  const mockWallet: ViCuaHang = {
    id: 'vi-1',
    cuaHangId: 'shop-1',
    soDuKhaDung: 2500000,
    soDuTamGiu: 500000,
    tongTienDangChoDuyet: 0,
    tongTienDaRut: 1000000,
    soTaiKhoanNganHang: '99998888',
    tenNganHang: 'VCB',
    tenChuTaiKhoan: 'CHU SHOP'
  };

  const mockStats: ThongKeDashboard = {
    tongSanPham: 12,
    tongDonHang: 40,
    tongDoanhThu: 15000000,
    sanPhamHetHang: 1,
    donTheoTrangThai: []
  };

  beforeEach(() => {
    currentUserSig = signal<NguoiDung | null>({
      id: 'u-owner',
      tenDangNhap: 'owner',
      hoTen: 'Chủ Shop',
      email: 'owner@shop.vn',
      vaiTro: 'khach_hang'
    });

    duLieuMock = {
      getMyStore: vi.fn(),
      getMyWallet: vi.fn(() => of(mockWallet)),
      getThongKeMyStore: vi.fn(() => of(mockStats))
    };

    TestBed.configureTestingModule({
      providers: [
        SellerStateService,
        { provide: DuLieuService, useValue: duLieuMock },
        { provide: XacThucService, useValue: { currentUser: currentUserSig } }
      ]
    });

    service = TestBed.inject(SellerStateService);
    TestBed.flushEffects();
  });

  it('nên tải cả Ví shop và Thống kê khi tài khoản là Chủ Shop (Owner)', async () => {
    const ownerShop: CuaHang = {
      id: 'shop-1',
      ten: 'Shop Cầu Lông A',
      slug: 'shop-a',
      chuSoHuuId: 'u-owner',
      soDienThoai: '0901234567',
      email: 'owner@shop.vn',
      diaChi: 'Hà Nội',
      trangThai: 'HoatDong',
      vaiTroTrongShop: 'Owner'
    };
    duLieuMock.getMyStore.mockReturnValue(of(ownerShop));

    await firstValueFrom(service.taiThongTinShop());

    expect(service.laChuShop()).toBe(true);
    expect(service.vaiTroTrongShop()).toBe('Owner');
    expect(duLieuMock.getMyWallet).toHaveBeenCalledTimes(1);
    expect(duLieuMock.getThongKeMyStore).toHaveBeenCalledTimes(1);
    expect(service.viCuaHang()).toEqual(mockWallet);
    expect(service.thongKe()).toEqual(mockStats);
  });

  it('nên bỏ qua getMyWallet và xóa ví khi tài khoản là Nhân Viên (Staff)', async () => {
    const staffShop: CuaHang = {
      id: 'shop-1',
      ten: 'Shop Cầu Lông A',
      slug: 'shop-a',
      chuSoHuuId: 'u-owner',
      soDienThoai: '0901234567',
      email: 'staff@shop.vn',
      diaChi: 'Hà Nội',
      trangThai: 'HoatDong',
      vaiTroTrongShop: 'Staff'
    };
    duLieuMock.getMyStore.mockReturnValue(of(staffShop));

    await firstValueFrom(service.taiThongTinShop());

    expect(service.laChuShop()).toBe(false);
    expect(service.vaiTroTrongShop()).toBe('Staff');
    expect(duLieuMock.getMyWallet).not.toHaveBeenCalled();
    expect(duLieuMock.getThongKeMyStore).toHaveBeenCalledTimes(1);
    expect(service.viCuaHang()).toBeNull();
  });

  it('nên reset toàn bộ cuaHang, viCuaHang và thongKe khi đổi tài khoản đăng nhập', async () => {
    duLieuMock.getMyStore.mockReturnValue(
      of({
        id: 'shop-1',
        ten: 'Shop A',
        slug: 'shop-a',
        chuSoHuuId: 'u-owner',
        soDienThoai: '0901234567',
        email: 'owner@shop.vn',
        diaChi: 'HN',
        trangThai: 'HoatDong',
        vaiTroTrongShop: 'Owner'
      } as CuaHang)
    );
    await firstValueFrom(service.taiThongTinShop());
    expect(service.cuaHang()).not.toBeNull();

    currentUserSig.set({
      id: 'u-other',
      tenDangNhap: 'other',
      hoTen: 'Tài Khoản Khác',
      email: 'other@test.vn',
      vaiTro: 'khach_hang'
    });
    TestBed.flushEffects();

    expect(service.cuaHang()).toBeNull();
    expect(service.viCuaHang()).toBeNull();
    expect(service.thongKe()).toBeNull();
  });
});
