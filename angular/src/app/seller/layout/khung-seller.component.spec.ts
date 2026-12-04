import { ComponentFixture, TestBed } from '@angular/core/testing';
import { signal } from '@angular/core';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { provideNoopAnimations } from '@angular/platform-browser/animations';
import { provideNzIconsTesting } from 'ng-zorro-antd/icon/testing';
import { KhungSellerComponent } from './khung-seller.component';
import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { XacThucService } from '../../he-thong/dich-vu/xac-thuc.service';
import { ThongBaoService } from '../../he-thong/dich-vu/thong-bao.service';
import { GiaoDienService } from '../../he-thong/dich-vu/giao-dien.service';
import { SellerStateService } from '../services/seller-state.service';
import { CuaHang, NguoiDung } from '../../shared/mo-hinh/du-lieu.model';

describe('KhungSellerComponent', () => {
  let component: KhungSellerComponent;
  let fixture: ComponentFixture<KhungSellerComponent>;

  const mockShop: CuaHang = {
    id: 'shop-1',
    ten: 'Shop A',
    slug: 'shop-a',
    chuSoHuuId: 'u1',
    soDienThoai: '0901234567',
    email: 'shop@test.com',
    diaChi: 'HN',
    trangThai: 'HoatDong',
    phanTramHoaHong: 5
  };

  beforeEach(async () => {
    const xacThucMock = {
      daDangNhap: () => true,
      laAdmin: () => false,
      isShopStaff: () => false,
      dangXuat: vi.fn(),
      currentUser: signal<NguoiDung | null>({
        id: 'u1',
        email: 'shop@test.com',
        hoTen: 'Chủ Shop',
        vaiTro: 'khach_hang'
      })
    };
    const duLieuMock = {
      getDanhSachThongBao: vi.fn(() => of([])),
      danhDauThongBaoDaDoc: vi.fn(() => of(null)),
      danhDauTatCaThongBaoDaDoc: vi.fn(() => of(void 0)),
      xoaThongBao: vi.fn(() => of(void 0)),
      xoaTatCaThongBao: vi.fn(() => of(void 0)),
      tuDoiMatKhauNhanVien: vi.fn(() => of(void 0))
    };
    const thongBaoMock = {
      thanhCong: vi.fn(),
      thatBai: vi.fn(),
      canhBao: vi.fn(),
      thongTin: vi.fn()
    };
    const giaoDienMock = {
      cheDoToi: signal(false),
      chuyenDoiGiaoDien: vi.fn()
    };
    const sellerStateMock = {
      laChuShop: signal(true),
      cuaHang: signal<CuaHang | null>(mockShop),
      taiThongTinShop: vi.fn(() => of(mockShop))
    };

    await TestBed.configureTestingModule({
      imports: [KhungSellerComponent],
      providers: [
        provideRouter([]),
        provideNoopAnimations(),
        provideNzIconsTesting(),
        { provide: XacThucService, useValue: xacThucMock },
        { provide: DuLieuService, useValue: duLieuMock },
        { provide: ThongBaoService, useValue: thongBaoMock },
        { provide: GiaoDienService, useValue: giaoDienMock },
        { provide: SellerStateService, useValue: sellerStateMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(KhungSellerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('nên khởi tạo KhungSellerComponent và hiển thị đủ menu của Chủ Shop', () => {
    expect(component).toBeTruthy();
    expect(component.menuItems().some(m => m.route === '/seller/vi-tien')).toBe(true);
    component.onToggleSidebar();
    expect(component.sidebarThuGon).toBe(true);
  });
});
