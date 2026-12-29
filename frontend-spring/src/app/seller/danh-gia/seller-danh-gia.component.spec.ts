import { ComponentFixture, TestBed } from '@angular/core/testing';
import { signal } from '@angular/core';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { of } from 'rxjs';
import { provideNoopAnimations } from '@angular/platform-browser/animations';
import { provideNzIconsTesting } from 'ng-zorro-antd/icon/testing';
import { NzMessageService } from 'ng-zorro-antd/message';
import { SellerDanhGiaComponent } from './seller-danh-gia.component';
import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { SellerStateService } from '../services/seller-state.service';
import { DanhGiaSanPham } from '../../shared/mo-hinh/du-lieu.model';

describe('SellerDanhGiaComponent', () => {
  let component: SellerDanhGiaComponent;
  let fixture: ComponentFixture<SellerDanhGiaComponent>;

  const mockReviews: DanhGiaSanPham[] = [
    {
      id: 'dg-1',
      creationTime: '2026-12-01T10:00:00Z',
      sanPhamId: 'sp-1',
      tenSanPham: 'Laptop Pro',
      donHangId: 'dh-1',
      maDonHang: 'DH01',
      cuaHangId: 'shop-1',
      tenCuaHang: 'Shop A',
      nguoiDungId: 'u-1',
      tenNguoiDung: 'Khách A',
      soSao: 5,
      noiDung: 'Rất tốt',
      donHangCoHoanTra: false
    }
  ];

  beforeEach(async () => {
    const duLieuMock = {
      getDanhGiaTheoShop: vi.fn(() => of(mockReviews)),
      shopPhanHoiDanhGia: vi.fn(() => of(mockReviews[0]))
    };
    const sellerStateMock = {
      laChuShop: signal(true)
    };
    const messageMock = {
      success: vi.fn(),
      warning: vi.fn(),
      error: vi.fn()
    };

    await TestBed.configureTestingModule({
      imports: [SellerDanhGiaComponent],
      providers: [
        provideNoopAnimations(),
        provideNzIconsTesting(),
        { provide: DuLieuService, useValue: duLieuMock },
        { provide: SellerStateService, useValue: sellerStateMock },
        { provide: NzMessageService, useValue: messageMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(SellerDanhGiaComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('nên khởi tạo SellerDanhGiaComponent và tính đúng thống kê đánh giá', () => {
    expect(component).toBeTruthy();
    expect(component.danhSach().length).toBe(1);
    expect(component.diemTrungBinh()).toBe(5);
    expect(component.soChuaPhanHoi()).toBe(1);
  });
});
