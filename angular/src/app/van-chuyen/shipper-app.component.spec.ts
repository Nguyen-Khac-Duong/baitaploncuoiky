import { ComponentFixture, TestBed } from '@angular/core/testing';
import { signal } from '@angular/core';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { provideNoopAnimations } from '@angular/platform-browser/animations';
import { provideNzIconsTesting } from 'ng-zorro-antd/icon/testing';
import { NzMessageService } from 'ng-zorro-antd/message';
import { ShipperAppComponent } from './shipper-app.component';
import { DuLieuService } from '../he-thong/dich-vu/du-lieu.service';
import { XacThucService } from '../he-thong/dich-vu/xac-thuc.service';
import { DonHang, NguoiDung, NhanVienVanChuyen } from '../shared/mo-hinh/du-lieu.model';

describe('ShipperAppComponent', () => {
  let component: ShipperAppComponent;
  let fixture: ComponentFixture<ShipperAppComponent>;

  const mockOrders: DonHang[] = [
    {
      id: 'dh-1',
      maDon: 'DH001',
      tenKhachHang: 'Lê Văn C',
      soDienThoai: '0909888777',
      diaChi: 'Đà Nẵng',
      tongTien: 300000,
      trangThai: 'cho_lay_hang',
      ngayTao: '2026-12-01T08:00:00Z',
      chiTiet: []
    }
  ];

  const duLieuMock = {
    getCarrierProfile: vi.fn(() => of<NhanVienVanChuyen | null>(null)),
    getShipperOrders: vi.fn(() => of(mockOrders)),
    quetLayHang: vi.fn(() => of(mockOrders[0])),
    uploadHinhAnh: vi.fn(() => of({ url: '/pod.jpg' })),
    xuLyWebhookVanChuyen: vi.fn(() => of(mockOrders[0])),
    nopTienCod: vi.fn(() => of(mockOrders[0]))
  };

  const xacThucMock = {
    daDangNhap: vi.fn(() => true),
    isCarrier: vi.fn(() => true),
    currentUser: signal<NguoiDung | null>(null),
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
      imports: [ShipperAppComponent],
      providers: [
        provideRouter([]),
        provideNoopAnimations(),
        provideNzIconsTesting(),
        { provide: DuLieuService, useValue: duLieuMock },
        { provide: XacThucService, useValue: xacThucMock },
        { provide: NzMessageService, useValue: messageMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(ShipperAppComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('nên khởi tạo ShipperAppComponent và nạp danh sách đơn của shipper', () => {
    expect(component).toBeTruthy();
    expect(duLieuMock.getShipperOrders).toHaveBeenCalled();
    expect(component.donChoLay().length).toBe(1);
  });

  it('nên tính tổng tiền thu hộ COD chưa nộp và nộp tiền COD về bưu cục cho CarrierShipper', () => {
    component.danhSach.set([
      {
        ...mockOrders[0],
        trangThai: 'hoan_thanh',
        daThanhToan: false,
        daNopCod: false
      }
    ]);
    duLieuMock.nopTienCod.mockReturnValueOnce(of(1));

    expect(component.tongCodChuaNop()).toBe(300000);
    component.nopTienCodVeBuuCuc();
    expect(duLieuMock.nopTienCod).toHaveBeenCalledWith({
      donHangIds: ['dh-1'],
      shipperId: undefined
    });

    component.dangXuat();
    expect(xacThucMock.dangXuat).toHaveBeenCalledWith(true);
    expect(component.danhSach()).toEqual([]);
  });
});
