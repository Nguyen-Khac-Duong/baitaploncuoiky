import { ComponentFixture, TestBed } from '@angular/core/testing';
import { signal } from '@angular/core';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { of } from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { SellerCaiDatComponent } from './seller-cai-dat.component';
import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { SellerStateService } from '../services/seller-state.service';
import { CuaHang } from '../../shared/mo-hinh/du-lieu.model';

describe('SellerCaiDatComponent', () => {
  let component: SellerCaiDatComponent;
  let fixture: ComponentFixture<SellerCaiDatComponent>;

  const mockShop: CuaHang = {
    id: 'shop-1',
    ten: 'Shop Công Nghệ',
    slug: 'shop-cong-nghe',
    chuSoHuuId: 'user-1',
    soDienThoai: '0901234567',
    email: 'shop@test.com',
    diaChi: 'Hà Nội',
    trangThai: 'HoatDong',
    phanTramHoaHong: 5,
    tenNganHang: 'Vietcombank',
    soTaiKhoanNganHang: '123456789',
    tenChuTaiKhoan: 'NGUYEN VAN A'
  };

  beforeEach(async () => {
    const duLieuMock = {
      capNhatThongTinCuaHang: vi.fn(() => of(mockShop)),
      capNhatNganHangCuaHang: vi.fn(() => of(mockShop))
    };
    const sellerStateMock = {
      cuaHang: signal<CuaHang | null>(mockShop),
      laChuShop: signal(true),
      taiThongTinShop: vi.fn(() => of(mockShop))
    };
    const messageMock = {
      success: vi.fn(),
      warning: vi.fn(),
      error: vi.fn()
    };

    await TestBed.configureTestingModule({
      imports: [SellerCaiDatComponent],
      providers: [
        { provide: DuLieuService, useValue: duLieuMock },
        { provide: SellerStateService, useValue: sellerStateMock },
        { provide: NzMessageService, useValue: messageMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(SellerCaiDatComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('nên khởi tạo SellerCaiDatComponent và nạp thông tin shop vào form', () => {
    expect(component).toBeTruthy();
    expect(component.formShop.value.ten).toBe('Shop Công Nghệ');
    expect(component.formBank.value.tenNganHang).toBe('Vietcombank');
  });
});
