import { TestBed } from '@angular/core/testing';
import { signal } from '@angular/core';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { describe, it, expect, beforeEach, afterEach, vi } from 'vitest';
import { DuLieuService } from './du-lieu.service';
import { XacThucService } from './xac-thuc.service';
import { NguoiDung } from '../../shared/mo-hinh/du-lieu.model';

describe('DuLieuService', () => {
  let service: DuLieuService;
  let httpMock: HttpTestingController;

  const mockSanPhamDto = {
    id: 'sp-1',
    maSp: 'SP001',
    ten: 'iPhone 15 Pro Max 256GB',
    gia: 29990000,
    soLuongTon: 15,
    danhMuc: 'Điện thoại',
    creationTime: '2026-01-10T00:00:00Z'
  };

  const mockDonHangDto = {
    id: 'dh-1',
    maDon: 'DH001',
    tenKhachHang: 'Nguyễn Văn A',
    soDienThoai: '0901234567',
    diaChi: 'Hà Nội',
    tongTien: 29990000,
    trangThai: 'cho_xu_ly',
    creationTime: '2026-01-11T00:00:00Z',
    chiTiet: []
  };

  function flushInitialBackendRequests(): void {
    const spReqs = httpMock.match(req => req.url.includes('/api/app/san-pham'));
    for (const req of spReqs) {
      req.flush({ totalCount: 1, items: [mockSanPhamDto] });
    }
    const dhReqs = httpMock.match(req => req.url.endsWith('/api/app/don-hang'));
    for (const req of dhReqs) {
      req.flush([mockDonHangDto]);
    }
    const dmReqs = httpMock.match(req => req.url.includes('/api/app/danh-muc/tree'));
    for (const req of dmReqs) {
      req.flush([]);
    }
  }

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        {
          provide: XacThucService,
          useValue: {
            currentUser: signal<NguoiDung | null>(null),
            isAdmin: vi.fn(() => true),
            daDangNhap: vi.fn(() => false)
          }
        }
      ]
    });
    service = TestBed.inject(DuLieuService);
    httpMock = TestBed.inject(HttpTestingController);
    flushInitialBackendRequests();
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('đặt mã đơn trên đường dẫn ảnh kiện và chặng ở query theo Swagger', () => {
    service.anhKien('order1', true).subscribe();
    const request = httpMock.expectOne(r => r.urlWithParams.endsWith('/api/app/don-hang/anh-kien/order1?layHang=true'));
    expect(request.request.responseType).toBe('blob');
    request.flush(new Blob());
  });

  it('gửi mã shop trên đường dẫn lấy voucher của shop', () => {
    const id = '9d682370-9fc2-457a-bd9a-b119e8dec0ab';
    service.getDanhSachVoucherShop(id).subscribe();
    const req = httpMock.expectOne(r => r.urlWithParams.endsWith('/api/app/voucher/danh-sach-voucher-shop/' + id));
    expect(req.request.method).toBe('GET');
    req.flush([]);
  });

  it('nên khởi tạo service thành công với dữ liệu từ API backend', () => {
    service.getDanhSachSanPham().subscribe(sanPham => {
      expect(sanPham.length).toBe(1);
      expect(sanPham[0].ten).toBe('iPhone 15 Pro Max 256GB');
    });

    service.getDanhSachDonHang().subscribe(donHang => {
      expect(donHang.length).toBe(1);
      expect(donHang[0].maDon).toBe('DH001');
    });
  });

  it('nên gọi API và trả về chỉ số thống kê Dashboard', () => {
    service.getThongKeDashboard().subscribe(thongKe => {
      expect(thongKe.tongSanPham).toBe(10);
      expect(thongKe.tongDonHang).toBe(5);
    });

    const req = httpMock.expectOne(r => r.url.includes('/api/app/don-hang/thong-ke-dashboard'));
    expect(req.request.method).toBe('GET');
    req.flush({
      tongSanPham: 10,
      tongDonHang: 5,
      tongDoanhThu: 50000000,
      sanPhamHetHang: 1,
      donChoXuLy: 2,
      donDangGiao: 1,
      donHoanThanh: 2
    });
  });

  it('nên thêm và quản lý giỏ hàng thành công', () => {
    const sp = {
      id: 'sp-test',
      maSp: 'TEST',
      ten: 'SP Test',
      gia: 500000,
      soLuongTon: 10,
      danhMuc: 'Test',
      ngayTao: '2026-01-01'
    };

    service.themVaoGioHang(sp, 2);
    expect(service.tongSoLuongGioHang()).toBe(2);
    expect(service.tongTienGioHang()).toBe(1000000);

    service.xoaSachGioHang();
    expect(service.tongSoLuongGioHang()).toBe(0);
  });

  it('nên đặt hàng và tự động xóa các món đã đặt khỏi giỏ hàng', () => {
    const sp = {
      id: 'sp-1',
      maSp: 'SP001',
      ten: 'iPhone 15 Pro Max 256GB',
      gia: 29990000,
      soLuongTon: 15,
      danhMuc: 'Điện thoại',
      ngayTao: '2026-01-10'
    };

    service.themVaoGioHang(sp, 1);

    let resultMaDonTong = '';
    service.datHang({
      tenKhachHang: 'Khách Test',
      soDienThoai: '0988776655',
      diaChi: 'Hà Nội'
    }).subscribe(res => {
      resultMaDonTong = res.maDonTong;
    });

    const postReq = httpMock.expectOne(r => r.url.includes('/api/app/don-hang/tao-don-hang-tong'));
    expect(postReq.request.method).toBe('POST');
    postReq.flush({
      id: 'dt-1',
      maDonTong: 'DT001',
      tenKhachHang: 'Khách Test',
      soDienThoai: '0988776655',
      diaChi: 'Hà Nội',
      tongTienHang: 29990000,
      tongPhiVanChuyen: 0,
      tongThanhToan: 29990000,
      ngayTao: '2026-12-01',
      danhSachDonCon: []
    });

    flushInitialBackendRequests();

    expect(resultMaDonTong).toBe('DT001');
    expect(service.gioHang().length).toBe(0);
  });
});
