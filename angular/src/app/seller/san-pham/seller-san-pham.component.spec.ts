import { ComponentFixture, TestBed } from '@angular/core/testing';
import { signal } from '@angular/core';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { provideNoopAnimations } from '@angular/platform-browser/animations';
import { provideNzIconsTesting } from 'ng-zorro-antd/icon/testing';
import { NzMessageService } from 'ng-zorro-antd/message';
import { SellerSanPhamComponent } from './seller-san-pham.component';
import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { SellerStateService } from '../services/seller-state.service';
import { CuaHang, DanhMucTree, SanPham } from '../../shared/mo-hinh/du-lieu.model';

describe('SellerSanPhamComponent', () => {
  let component: SellerSanPhamComponent;
  let fixture: ComponentFixture<SellerSanPhamComponent>;

  const mockProducts: SanPham[] = [
    {
      id: 'sp-1',
      maSp: 'SP01',
      ten: 'Tai nghe Bluetooth',
      gia: 350000,
      soLuongTon: 3,
      danhMuc: 'Phụ kiện',
      ngayTao: '2026-12-01'
    }
  ];

  beforeEach(async () => {
    const duLieuMock = {
      cayDanhMucSignal: signal<DanhMucTree[]>([]),
      getMyStoreProducts: vi.fn(() => of(mockProducts)),
      capNhatTonKhoNhanh: vi.fn(() => of(mockProducts[0])),
      themSanPham: vi.fn(() => of(mockProducts[0])),
      capNhatThongTinSanPham: vi.fn(() => of(mockProducts[0])),
      xoaSanPham: vi.fn(() => of(void 0)),
      uploadHinhAnh: vi.fn(() => of({ url: '/test.jpg' }))
    };
    const sellerStateMock = {
      cuaHang: signal<CuaHang | null>(null),
      laChuShop: signal(true),
      taiDuLieuPhu: vi.fn()
    };
    const messageMock = {
      success: vi.fn(),
      warning: vi.fn(),
      error: vi.fn()
    };

    await TestBed.configureTestingModule({
      imports: [SellerSanPhamComponent],
      providers: [
        provideRouter([]),
        provideNoopAnimations(),
        provideNzIconsTesting(),
        { provide: DuLieuService, useValue: duLieuMock },
        { provide: SellerStateService, useValue: sellerStateMock },
        { provide: NzMessageService, useValue: messageMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(SellerSanPhamComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('nên khởi tạo SellerSanPhamComponent và đếm đúng sản phẩm sắp hết', () => {
    expect(component).toBeTruthy();
    expect(component.danhSach().length).toBe(1);
    expect(component.soSapHet()).toBe(1);
  });
});
