import { ComponentFixture, TestBed } from '@angular/core/testing';
import { signal } from '@angular/core';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { of } from 'rxjs';
import { provideNoopAnimations } from '@angular/platform-browser/animations';
import { provideNzIconsTesting } from 'ng-zorro-antd/icon/testing';
import { NzMessageService } from 'ng-zorro-antd/message';
import { SellerVoucherComponent } from './seller-voucher.component';
import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { SellerStateService } from '../services/seller-state.service';
import { VoucherItem } from '../../shared/mo-hinh/du-lieu.model';

describe('SellerVoucherComponent', () => {
  let component: SellerVoucherComponent;
  let fixture: ComponentFixture<SellerVoucherComponent>;

  const mockVouchers: VoucherItem[] = [
    {
      id: 'v-1',
      maVoucher: 'SHOP_SALE20',
      tieuDe: 'Giảm 20K',
      loaiGiamGia: 'SoTien',
      giaTriGiam: 20000,
      giaTriDonToiThieu: 100000,
      soLuong: 50,
      soLuongDaDung: 5,
      ngayBatDau: '2026-01-01',
      ngayKetThuc: '2027-01-01',
      kichHoat: true
    }
  ];

  beforeEach(async () => {
    const duLieuMock = {
      getMyStoreVouchers: vi.fn(() => of(mockVouchers)),
      doiTrangThaiVoucher: vi.fn(() => of(mockVouchers[0])),
      taoVoucher: vi.fn(() => of(mockVouchers[0])),
      capNhatVoucher: vi.fn(() => of(mockVouchers[0])),
      xoaVoucher: vi.fn(() => of(void 0))
    };
    const sellerStateMock = {
      cuaHang: signal(null),
      laChuShop: signal(true)
    };
    const messageMock = {
      success: vi.fn(),
      warning: vi.fn(),
      error: vi.fn()
    };

    await TestBed.configureTestingModule({
      imports: [SellerVoucherComponent],
      providers: [
        provideNoopAnimations(),
        provideNzIconsTesting(),
        { provide: DuLieuService, useValue: duLieuMock },
        { provide: SellerStateService, useValue: sellerStateMock },
        { provide: NzMessageService, useValue: messageMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(SellerVoucherComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('nên khởi tạo SellerVoucherComponent và tính tổng voucher hoạt động', () => {
    expect(component).toBeTruthy();
    expect(component.tongDangHoatDong()).toBe(1);
    expect(component.tongDaSuDung()).toBe(5);
  });
});
