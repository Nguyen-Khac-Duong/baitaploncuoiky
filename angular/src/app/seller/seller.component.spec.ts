import { ComponentFixture, TestBed } from '@angular/core/testing';
import { signal } from '@angular/core';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { provideNoopAnimations } from '@angular/platform-browser/animations';
import { NzMessageService } from 'ng-zorro-antd/message';
import { SellerComponent } from './seller.component';
import { DuLieuService } from '../he-thong/dich-vu/du-lieu.service';
import { XacThucService } from '../he-thong/dich-vu/xac-thuc.service';
import { NguoiDung } from '../shared/mo-hinh/du-lieu.model';

describe('SellerComponent', () => {
  let component: SellerComponent;
  let fixture: ComponentFixture<SellerComponent>;

  beforeEach(async () => {
    const xacThucMock = {
      daDangNhap: () => true,
      currentUser: signal<NguoiDung | null>({
        id: 'u1',
        email: 'seller@test.com',
        hoTen: 'Chủ Shop',
        vaiTro: 'khach_hang'
      })
    };
    const duLieuMock = {
      getMyStore: vi.fn(() => of(null)),
      getMyWallet: vi.fn(() => of(null)),
      getThongKeMyStore: vi.fn(() => of(null)),
      getMyStoreProducts: vi.fn(() => of([])),
      getMyStoreOrders: vi.fn(() => of([])),
      getMyTransactions: vi.fn(() => of({ items: [] })),
      getMyPayoutRequests: vi.fn(() => of({ items: [] })),
      dangKyCuaHang: vi.fn(() => of(null)),
      taoYeuCauRutTien: vi.fn(() => of(null)),
      capNhatNganHangCuaHang: vi.fn(() => of(null)),
      themSanPham: vi.fn(() => of(null)),
      capNhatThongTinSanPham: vi.fn(() => of(null)),
      xoaSanPham: vi.fn(() => of(void 0)),
      doiTrangThaiDonHang: vi.fn(() => of(null))
    };
    const messageMock = {
      success: vi.fn(),
      warning: vi.fn(),
      error: vi.fn()
    };

    await TestBed.configureTestingModule({
      imports: [SellerComponent],
      providers: [
        provideRouter([]),
        provideNoopAnimations(),
        { provide: XacThucService, useValue: xacThucMock },
        { provide: DuLieuService, useValue: duLieuMock },
        { provide: NzMessageService, useValue: messageMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(SellerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('nên khởi tạo SellerComponent thành công', () => {
    expect(component).toBeTruthy();
  });
});
