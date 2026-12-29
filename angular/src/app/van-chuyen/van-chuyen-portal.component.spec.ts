import { ComponentFixture, TestBed } from '@angular/core/testing';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { provideNoopAnimations } from '@angular/platform-browser/animations';
import { provideNzIconsTesting } from 'ng-zorro-antd/icon/testing';
import { NzMessageService } from 'ng-zorro-antd/message';
import { VanChuyenPortalComponent } from './van-chuyen-portal.component';
import { DuLieuService } from '../he-thong/dich-vu/du-lieu.service';
import { XacThucService } from '../he-thong/dich-vu/xac-thuc.service';
import { DonHang, NhanVienVanChuyen } from '../shared/mo-hinh/du-lieu.model';

describe('VanChuyenPortalComponent', () => {
  let component: VanChuyenPortalComponent;
  let fixture: ComponentFixture<VanChuyenPortalComponent>;

  const mockOrders: DonHang[] = [
    {
      id: 'dh-1',
      maDon: 'DH002',
      tenKhachHang: 'Phạm Thị D',
      soDienThoai: '0911222333',
      diaChi: 'Cần Thơ',
      tongTien: 450000,
      trangThai: 'cho_lay_hang',
      ngayTao: '2026-12-01T09:00:00Z',
      chiTiet: []
    }
  ];

  const duLieuMock = {
    dangKyLeadVanChuyen: vi.fn(() => of(null)),
    getCarrierProfile: vi.fn(() => of<NhanVienVanChuyen | null>(null)),
    getShipperOrders: vi.fn(() => of(mockOrders)),
    getMyShippers: vi.fn(() => of<NhanVienVanChuyen[]>([])),
    ganShipperChoDon: vi.fn(() => of(mockOrders[0])),
    taoShipper: vi.fn(() => of(null)),
    datLaiMatKhauShipper: vi.fn(() => of(void 0)),
    doiTrangThaiShipper: vi.fn(() => of<NhanVienVanChuyen | null>(null)),
    xoaShipper: vi.fn(() => of(void 0)),
    taoVanDonTuMaDon: vi.fn(() => of(mockOrders[0]))
  };

  const xacThucMock = {
    daDangNhap: vi.fn(() => true),
    isCarrierLead: vi.fn(() => true),
    dangNhap: vi.fn(() => of(true)),
    dangXuat: vi.fn()
  };

  const messageMock = {
    success: vi.fn(),
    warning: vi.fn(),
    error: vi.fn()
  };

  beforeEach(async () => {
    vi.clearAllMocks();

    await TestBed.configureTestingModule({
      imports: [VanChuyenPortalComponent],
      providers: [
        provideRouter([]),
        provideNoopAnimations(),
        provideNzIconsTesting(),
        { provide: DuLieuService, useValue: duLieuMock },
        { provide: XacThucService, useValue: xacThucMock },
        { provide: NzMessageService, useValue: messageMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(VanChuyenPortalComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('nên khởi tạo VanChuyenPortalComponent và nạp danh sách vận đơn', () => {
    expect(component).toBeTruthy();
    expect(duLieuMock.getShipperOrders).toHaveBeenCalled();
    expect(duLieuMock.getMyShippers).toHaveBeenCalled();
    expect(component.danhSach().length).toBe(1);
    expect(component.dangTai()).toBe(false);
  });

  it('nên cho phép Trưởng Bưu Cục (CarrierLead) gán Shipper, khóa Shipper và đăng xuất tại chỗ', () => {
    const shipper: NhanVienVanChuyen = {
      id: 'nv-sp-1',
      nguoiDungId: 'u-sp-1',
      hoTen: 'Nguyễn Shipper',
      email: 'shipper1@jt.vn',
      donViVanChuyen: 'J&T Express',
      vaiTro: 'CarrierShipper',
      dangHoatDong: true,
      creationTime: '2026-12-01T09:00:00Z'
    };
    duLieuMock.ganShipperChoDon.mockReturnValueOnce(
      of({ ...mockOrders[0], shipperId: 'u-sp-1', tenShipper: 'Nguyễn Shipper' })
    );
    duLieuMock.doiTrangThaiShipper.mockReturnValueOnce(
      of({ ...shipper, dangHoatDong: false })
    );

    component.danhSachShipper.set([shipper]);
    component.ganShipper(mockOrders[0], 'nv-sp-1');
    expect(duLieuMock.ganShipperChoDon).toHaveBeenCalledWith({
      donHangId: 'dh-1',
      shipperNhanVienId: 'nv-sp-1'
    });
    expect(component.danhSach()[0].tenShipper).toBe('Nguyễn Shipper');

    component.doiTrangThaiShipper(shipper);
    expect(duLieuMock.doiTrangThaiShipper).toHaveBeenCalledWith('nv-sp-1');
    expect(component.danhSachShipper()[0].dangHoatDong).toBe(false);

    component.dangXuat();
    expect(xacThucMock.dangXuat).toHaveBeenCalledWith(true);
    expect(component.danhSach()).toEqual([]);
  });
});
