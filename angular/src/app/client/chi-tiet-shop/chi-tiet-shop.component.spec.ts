import { ComponentFixture, TestBed } from '@angular/core/testing';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { ActivatedRoute, convertToParamMap, provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { ChiTietShopComponent } from './chi-tiet-shop.component';
import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { CuaHang, SanPham } from '../../shared/mo-hinh/du-lieu.model';

describe('ChiTietShopComponent', () => {
  let component: ChiTietShopComponent;
  let fixture: ComponentFixture<ChiTietShopComponent>;

  const mockShop: CuaHang = {
    id: 'shop-1',
    ten: 'Shop Công Nghệ',
    slug: 'shop-cong-nghe',
    chuSoHuuId: 'owner-1',
    soDienThoai: '0901234567',
    email: 'shop@test.com',
    diaChi: 'Hà Nội',
    trangThai: 'HoatDong',
    phanTramHoaHong: 5
  };

  const mockProducts: SanPham[] = [
    {
      id: 'sp-1',
      maSp: 'SP01',
      ten: 'Bàn phím cơ',
      gia: 1200000,
      soLuongTon: 10,
      danhMuc: 'Phụ kiện',
      ngayTao: '2026-12-01'
    }
  ];

  const duLieuMock = {
    getCuaHangBySlug: vi.fn(() => of(mockShop)),
    getProductsByShop: vi.fn(() => of(mockProducts)),
    laSanPhamCuaShopToi: vi.fn(() => false),
    themVaoGioHang: vi.fn(() => true)
  };

  const messageMock = {
    success: vi.fn(),
    warning: vi.fn(),
    error: vi.fn()
  };

  beforeEach(async () => {
    vi.clearAllMocks();

    await TestBed.configureTestingModule({
      imports: [ChiTietShopComponent],
      providers: [
        provideRouter([]),
        {
          provide: ActivatedRoute,
          useValue: {
            paramMap: of(convertToParamMap({ slug: 'shop-cong-nghe' })),
            snapshot: { paramMap: convertToParamMap({ slug: 'shop-cong-nghe' }) }
          }
        },
        { provide: DuLieuService, useValue: duLieuMock },
        { provide: NzMessageService, useValue: messageMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(ChiTietShopComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('nên tải thông tin gian hàng và danh sách sản phẩm theo slug', () => {
    expect(component).toBeTruthy();
    expect(duLieuMock.getCuaHangBySlug).toHaveBeenCalledWith('shop-cong-nghe');
    expect(component.cuaHang()?.ten).toBe('Shop Công Nghệ');
    expect(component.sanPhams().length).toBe(1);
    expect(component.dangTai()).toBe(false);
  });

  it('nên thêm sản phẩm hợp lệ vào giỏ hàng', () => {
    component.themVaoGio(mockProducts[0]);
    expect(duLieuMock.themVaoGioHang).toHaveBeenCalledWith(mockProducts[0], 1);
    expect(messageMock.success).toHaveBeenCalled();
  });
});
