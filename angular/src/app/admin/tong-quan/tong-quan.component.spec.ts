import { ComponentFixture, TestBed } from '@angular/core/testing';
import { describe, it, expect, beforeEach } from 'vitest';
import { provideRouter } from '@angular/router';
import { provideNzIconsTesting } from 'ng-zorro-antd/icon/testing';
import { of } from 'rxjs';
import { TongQuanComponent } from './tong-quan.component';
import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';

describe('TongQuanComponent', () => {
  let component: TongQuanComponent;
  let fixture: ComponentFixture<TongQuanComponent>;

  const mockThongKe = {
    tongSanPham: 10,
    tongDonHang: 5,
    tongDoanhThu: 50000000,
    sanPhamHetHang: 1
  };

  beforeEach(async () => {
    const duLieuServiceMock = {
      getThongKeDashboard: () => of(mockThongKe),
      getDanhSachCuaHang: () => of({ items: [], totalCount: 0 }),
      getAdminPayoutRequests: () => of({ items: [], totalCount: 0 }),
      getAdminFinancialSummary: () => of({
        tongDoanhThuSan: 50000000,
        tongHoaHongSan: 2500000,
        tongTienEscrowTamGiu: 1000000,
        tongSoDuKhaDungShop: 4000000,
        tongTienDaGiaiNgan: 42500000,
        tongChoDuyetRut: 0
      })
    };

    await TestBed.configureTestingModule({
      imports: [TongQuanComponent],
      providers: [
        provideRouter([]),
        provideNzIconsTesting(),
        { provide: DuLieuService, useValue: duLieuServiceMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(TongQuanComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('nên khởi tạo component thành công', () => {
    expect(component).toBeTruthy();
  });

  it('nên format tiền tệ VND chính xác', () => {
    const formatted = component.formatTien(100000);
    expect(formatted).toContain('100.000');
  });

  it('nên đếm chính xác số shop và yêu cầu rút tiền chờ duyệt', () => {
    expect(component.demShopChoDuyet([
      { id: '1', ten: 'Shop A', slug: 'shop-a', soDienThoai: '0901', email: 'a@b.c', diaChi: 'HN', trangThai: 'ChoDuyet', chuSoHuuId: 'u1', phanTramHoaHong: 5 },
      { id: '2', ten: 'Shop B', slug: 'shop-b', soDienThoai: '0902', email: 'b@b.c', diaChi: 'HN', trangThai: 'HoatDong', chuSoHuuId: 'u2', phanTramHoaHong: 5 }
    ])).toBe(1);
    expect(component.demRutChoDuyet([
      { id: 'p1', cuaHangId: '1', soTien: 100000, soTaiKhoan: '123', tenNganHang: 'VCB', tenChuTaiKhoan: 'A', trangThai: 'ChoDuyet', creationTime: '' },
      { id: 'p2', cuaHangId: '1', soTien: 200000, soTaiKhoan: '123', tenNganHang: 'VCB', tenChuTaiKhoan: 'A', trangThai: 'DaChuyenTien', creationTime: '' }
    ])).toBe(1);
  });
});
