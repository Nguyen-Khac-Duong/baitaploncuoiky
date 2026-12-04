import { ComponentFixture, TestBed } from '@angular/core/testing';
import { signal } from '@angular/core';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { provideRouter } from '@angular/router';
import { GioHangComponent } from './gio-hang.component';
import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { XacThucService } from '../../he-thong/dich-vu/xac-thuc.service';
import { ThongBaoService } from '../../he-thong/dich-vu/thong-bao.service';
import { MonGioHang, NguoiDung, NhomGioHangShop, SanPham } from '../../shared/mo-hinh/du-lieu.model';

describe('GioHangComponent', () => {
  let component: GioHangComponent;
  let fixture: ComponentFixture<GioHangComponent>;

  const mockProduct: SanPham = {
    id: 'sp-1',
    maSp: 'SP01',
    ten: 'Bàn phím cơ',
    gia: 1200000,
    soLuongTon: 5,
    danhMuc: 'Phụ kiện',
    ngayTao: '2026-12-01',
    cuaHangId: 'shop-1',
    tenCuaHang: 'Shop Công Nghệ'
  };

  const mockCart: MonGioHang[] = [
    { sanPham: mockProduct, soLuong: 2, daChon: true }
  ];

  const mockGroups: NhomGioHangShop[] = [
    {
      cuaHangId: 'shop-1',
      tenCuaHang: 'Shop Công Nghệ',
      danhSachMon: mockCart,
      tongTien: 2400000,
      tongTienDaChon: 2400000,
      daChonTatCa: true
    }
  ];

  const duLieuMock = {
    gioHang: signal<MonGioHang[]>(mockCart),
    tongSoLuongGioHang: signal(2),
    daChonTatCa: signal(true),
    gioHangNhomTheoShop: signal<NhomGioHangShop[]>(mockGroups),
    tongSoLuongDaChon: signal(2),
    tongTienDaChon: signal(2400000),
    capNhatSoLuongGioHang: vi.fn(),
    xoaKhoiGioHang: vi.fn(),
    xoaCacMonDaChon: vi.fn(),
    xoaSachGioHang: vi.fn(),
    laSanPhamCuaShopToi: vi.fn(() => false),
    toggleChonMon: vi.fn(),
    chonTatCaGioHang: vi.fn(),
    chonNhomShop: vi.fn()
  };

  const xacThucMock = {
    currentUser: signal<NguoiDung | null>(null),
    laAdmin: vi.fn(() => false)
  };

  const thongBaoMock = {
    thanhCong: vi.fn(),
    canhBao: vi.fn(),
    thongTin: vi.fn()
  };

  beforeEach(async () => {
    vi.clearAllMocks();

    await TestBed.configureTestingModule({
      imports: [GioHangComponent],
      providers: [
        provideRouter([]),
        { provide: DuLieuService, useValue: duLieuMock },
        { provide: XacThucService, useValue: xacThucMock },
        { provide: ThongBaoService, useValue: thongBaoMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(GioHangComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('nên khởi tạo GioHangComponent và hiển thị nhóm giỏ hàng', () => {
    expect(component).toBeTruthy();
    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.textContent).toContain('Bàn phím cơ');
    expect(compiled.textContent).toContain('Shop Công Nghệ');
  });

  it('nên gọi capNhatSoLuongGioHang khi tăng số lượng sản phẩm trong tồn kho', () => {
    component.tangSoLuong('sp-1', 2, 5);
    expect(duLieuMock.capNhatSoLuongGioHang).toHaveBeenCalledWith('sp-1', 3);
  });

  it('nên gọi xoaKhoiGioHang khi xóa sản phẩm khỏi giỏ', () => {
    component.xoaMon('sp-1');
    expect(duLieuMock.xoaKhoiGioHang).toHaveBeenCalledWith('sp-1');
    expect(thongBaoMock.thongTin).toHaveBeenCalled();
  });
});
