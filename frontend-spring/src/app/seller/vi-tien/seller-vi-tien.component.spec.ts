import { ComponentFixture, TestBed } from '@angular/core/testing';
import { signal } from '@angular/core';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { provideNoopAnimations } from '@angular/platform-browser/animations';
import { provideNzIconsTesting } from 'ng-zorro-antd/icon/testing';
import { NzMessageService } from 'ng-zorro-antd/message';
import { SellerViTienComponent } from './seller-vi-tien.component';
import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { SellerStateService } from '../services/seller-state.service';
import { CuaHang, ViCuaHang } from '../../shared/mo-hinh/du-lieu.model';

describe('SellerViTienComponent', () => {
  let component: SellerViTienComponent;
  let fixture: ComponentFixture<SellerViTienComponent>;

  beforeEach(async () => {
    const duLieuMock = {
      getMyTransactions: vi.fn(() => of({ items: [] })),
      getMyPayoutRequests: vi.fn(() => of({ items: [] })),
      taoYeuCauRutTien: vi.fn(() => of(null)),
      capNhatNganHangCuaHang: vi.fn(() => of(null))
    };
    const sellerStateMock = {
      cuaHang: signal<CuaHang | null>(null),
      viCuaHang: signal<ViCuaHang | null>({
        id: 'vi-1',
        cuaHangId: 'shop-1',
        soDuKhaDung: 1000000,
        soDuTamGiu: 200000,
        tongTienDaRut: 0
      }),
      taiDuLieuPhu: vi.fn(),
      taiThongTinShop: vi.fn(() => of(null))
    };
    const messageMock = {
      success: vi.fn(),
      warning: vi.fn(),
      error: vi.fn()
    };

    await TestBed.configureTestingModule({
      imports: [SellerViTienComponent],
      providers: [
        provideRouter([]),
        provideNoopAnimations(),
        provideNzIconsTesting(),
        { provide: DuLieuService, useValue: duLieuMock },
        { provide: SellerStateService, useValue: sellerStateMock },
        { provide: NzMessageService, useValue: messageMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(SellerViTienComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('nên khởi tạo SellerViTienComponent và modal rút tiền', () => {
    expect(component).toBeTruthy();
    component.moModalRutTien();
    expect(component.hienModalRutTien).toBe(true);
  });
});
