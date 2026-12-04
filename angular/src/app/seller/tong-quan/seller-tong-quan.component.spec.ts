import { ComponentFixture, TestBed } from '@angular/core/testing';
import { signal } from '@angular/core';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { provideNzIconsTesting } from 'ng-zorro-antd/icon/testing';
import { SellerTongQuanComponent } from './seller-tong-quan.component';
import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { SellerStateService } from '../services/seller-state.service';
import { ThongKeDashboard } from '../../shared/mo-hinh/du-lieu.model';

describe('SellerTongQuanComponent', () => {
  let component: SellerTongQuanComponent;
  let fixture: ComponentFixture<SellerTongQuanComponent>;

  beforeEach(async () => {
    const duLieuMock = {
      getMyStoreProducts: vi.fn(() => of([])),
      getMyStoreOrders: vi.fn(() => of([]))
    };
    const sellerStateMock = {
      thongKe: signal<ThongKeDashboard | null>({
        tongSanPham: 5,
        tongDonHang: 10,
        tongDoanhThu: 2000000,
        sanPhamHetHang: 1
      }),
      laChuShop: signal(true),
      taiDuLieuPhu: vi.fn()
    };

    await TestBed.configureTestingModule({
      imports: [SellerTongQuanComponent],
      providers: [
        provideRouter([]),
        provideNzIconsTesting(),
        { provide: DuLieuService, useValue: duLieuMock },
        { provide: SellerStateService, useValue: sellerStateMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(SellerTongQuanComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('nên khởi tạo SellerTongQuanComponent thành công', () => {
    expect(component).toBeTruthy();
  });
});
