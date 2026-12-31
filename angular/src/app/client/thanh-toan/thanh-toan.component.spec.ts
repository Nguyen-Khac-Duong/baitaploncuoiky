import { ComponentFixture, TestBed } from '@angular/core/testing';
import { signal } from '@angular/core';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { ThanhToanComponent } from './thanh-toan.component';
import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { XacThucService } from '../../he-thong/dich-vu/xac-thuc.service';
import { ThongBaoService } from '../../he-thong/dich-vu/thong-bao.service';
import { MonGioHang, NguoiDung, NhomGioHangShop, SanPham, ViKDpay } from '../../shared/mo-hinh/du-lieu.model';

describe('ThanhToanComponent', () => {
  let component: ThanhToanComponent;
  let fixture: ComponentFixture<ThanhToanComponent>;

  const mockProduct: SanPham = {
    id: 'sp-1',
    maSp: 'SP01',
    ten: 'Chuột không dây',
    gia: 500000,
    soLuongTon: 10,
    danhMuc: 'Phụ kiện',
    ngayTao: '2026-12-01',
    cuaHangId: 'shop-1',
    tenCuaHang: 'Shop Công Nghệ'
  };

  const mockItems: MonGioHang[] = [
    { sanPham: mockProduct, soLuong: 2, daChon: true }
  ];

  const mockGroups: NhomGioHangShop[] = [
    {
      cuaHangId: 'shop-1',
      tenCuaHang: 'Shop Công Nghệ',
      danhSachMon: mockItems,
      tongTien: 1000000,
      tongTienDaChon: 1000000,
      daChonTatCa: true
    }
  ];

  const mockUser: NguoiDung = {
    id: 'user-1',
    tenDangNhap: 'khach',
    hoTen: 'Trần Khách Hàng',
    email: 'khach@test.com',
    soDienThoai: '0987654321',
    diaChi: '123 Lê Lợi, Q1, TP.HCM',
    vaiTro: 'khach_hang'
  };

  const duLieuMock = {
    cacMonDaChon: signal<MonGioHang[]>(mockItems),
    nhomShopDaChon: signal<NhomGioHangShop[]>(mockGroups),
    tongTienDaChon: signal(1000000),
    baoGia: vi.fn(() => of([])),
    tongSoLuongDaChon: signal(2),
    viKDpaySignal: signal<ViKDpay | null>(null),
    getViKDpay: vi.fn(() => of(null)),
    getCuaHangById: vi.fn(() => of(null)),
    getDanhSachVoucherSan: vi.fn(() => of([])),
    getDanhSachVoucherShop: vi.fn(() => of([])),
    getDonHangCuaKhachHang: vi.fn(() => of([])),
    kiemTraVoucher: vi.fn(() => of({ hopLe: false, thongBao: '' })),
    datHang: vi.fn(() => of({ maDonTong: 'DT001', tongTien: 1000000, danhSachDonCon: [] })),
    xoaCacMonDaChon: vi.fn(),
    laSanPhamCuaShopToi: vi.fn(() => false)
  };

  const xacThucMock = {
    currentUser: signal<NguoiDung | null>(mockUser),
    daDangNhap: vi.fn(() => true),
    laAdmin: vi.fn(() => false),
    layThongTinGiaoHang: vi.fn(() => null),
    luuThongTinGiaoHang: vi.fn(),
    getDanhSachDiaChi: vi.fn(() => [])
  };

  const thongBaoMock = {
    thanhCong: vi.fn(),
    canhBao: vi.fn(),
    thatBai: vi.fn(),
    thongTin: vi.fn()
  };

  beforeEach(async () => {
    vi.clearAllMocks();

    await TestBed.configureTestingModule({
      imports: [ThanhToanComponent],
      providers: [
        provideRouter([]),
        { provide: DuLieuService, useValue: duLieuMock },
        { provide: XacThucService, useValue: xacThucMock },
        { provide: ThongBaoService, useValue: thongBaoMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(ThanhToanComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('nên khởi tạo ThanhToanComponent và điền sẵn địa chỉ từ hồ sơ khách hàng', () => {
    expect(component).toBeTruthy();
    expect(component.formDatHang.value.tenKhachHang).toBe('Trần Khách Hàng');
    expect(component.formDatHang.value.soDienThoai).toBe('0987654321');
    expect(component.tongThanhToanSauGiam()).toBe(1000000);
  });

  it('cộng cước từng shop và giới hạn voucher freeship theo phí thực tế', () => {
    const quote = { cuaHangId: 's1', tenShop: 'A', vung: 'Nội thành', gram: 500, phi: 15000,
      phienBan: 1, uocTinh: false, coBan: 15000, vuotCan: 0, congKenh: 0, giaoNhanh: 0 };
    component.baoGia.set([quote, { ...quote, cuaHangId: 's2', phi: 30000 }]);
    expect(component.tongThanhToanSauGiam()).toBe(1045000);
    component.voucherSanDaChon.set({
      id: 'v1', maVoucher: 'SHIP', tieuDe: 'Miễn phí', loaiGiamGia: 'Freeship',
      giaTriGiam: 50000, giaTriDonToiThieu: 0, soLuong: 1, soLuongDaDung: 0,
      ngayBatDau: '', ngayKetThuc: '', kichHoat: true
    });
    expect(component.tienGiamVoucherSan()).toBe(45000);
    expect(component.tongThanhToanSauGiam()).toBe(1000000);
  });
});
