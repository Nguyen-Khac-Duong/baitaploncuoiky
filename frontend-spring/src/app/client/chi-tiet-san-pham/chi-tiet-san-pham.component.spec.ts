import { ComponentFixture, TestBed } from '@angular/core/testing';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { ActivatedRoute, Router, convertToParamMap, provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { ChiTietSanPhamComponent } from './chi-tiet-san-pham.component';
import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { ThongBaoService } from '../../he-thong/dich-vu/thong-bao.service';
import { XacThucService } from '../../he-thong/dich-vu/xac-thuc.service';
import { CuaHang, SanPham } from '../../shared/mo-hinh/du-lieu.model';

describe('ChiTietSanPhamComponent', () => {
  let component: ChiTietSanPhamComponent;
  let fixture: ComponentFixture<ChiTietSanPhamComponent>;

  const mockProduct: SanPham = {
    id: 'sp-1',
    maSp: 'SP01',
    ten: 'Laptop Gaming Pro',
    gia: 25000000,
    soLuongTon: 5,
    danhMuc: 'Laptop',
    ngayTao: '2026-12-01',
    cuaHangId: 'shop-1',
    cuaHangSlug: 'shop-cong-nghe'
  };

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

  const duLieuMock = {
    laSanPhamCuaShopToi: vi.fn(() => false),
    getSanPhamById: vi.fn(() => of(mockProduct)),
    getCuaHangBySlug: vi.fn(() => of(mockShop)),
    getCuaHangById: vi.fn(() => of(mockShop)),
    getDanhGiaTheoSanPham: vi.fn(() => of([])),
    getThongKeDanhGiaTheoSanPham: vi.fn(() => of(null)),
    getDanhSachVoucherShop: vi.fn(() => of([])),
    getDanhSachVoucherSan: vi.fn(() => of([])),
    getDanhSachSanPham: vi.fn(() => of([mockProduct])),
    themVaoGioHang: vi.fn(() => true)
  };

  const thongBaoMock = {
    thanhCong: vi.fn(),
    canhBao: vi.fn(),
    thatBai: vi.fn(),
    thongTin: vi.fn()
  };

  const xacThucMock = {
    laAdmin: vi.fn(() => false)
  };

  beforeEach(async () => {
    vi.clearAllMocks();

    await TestBed.configureTestingModule({
      imports: [ChiTietSanPhamComponent],
      providers: [
        provideRouter([]),
        {
          provide: ActivatedRoute,
          useValue: {
            paramMap: of(convertToParamMap({ id: 'sp-1' })),
            snapshot: { paramMap: convertToParamMap({ id: 'sp-1' }) }
          }
        },
        { provide: DuLieuService, useValue: duLieuMock },
        { provide: ThongBaoService, useValue: thongBaoMock },
        { provide: XacThucService, useValue: xacThucMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(ChiTietSanPhamComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('nên khởi tạo và nạp chi tiết sản phẩm theo route id', () => {
    expect(component).toBeTruthy();
    expect(duLieuMock.getSanPhamById).toHaveBeenCalledWith('sp-1');
    expect(component.sanPham()?.ten).toBe('Laptop Gaming Pro');
    expect(component.cuaHang()?.ten).toBe('Shop Công Nghệ');
    expect(component.dangTai()).toBe(false);
  });

  it('nên tăng giảm số lượng mua trong giới hạn tồn kho và thêm vào giỏ', () => {
    component.tangSoLuong();
    expect(component.soLuongMua()).toBe(2);
    component.giamSoLuong();
    expect(component.soLuongMua()).toBe(1);

    component.themVaoGio();
    expect(duLieuMock.themVaoGioHang).toHaveBeenCalledWith(mockProduct, 1);
    expect(thongBaoMock.thanhCong).toHaveBeenCalled();
  });
});
