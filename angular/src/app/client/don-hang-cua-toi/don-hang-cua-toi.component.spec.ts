import { ComponentFixture, TestBed } from '@angular/core/testing';
import { signal } from '@angular/core';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { provideNoopAnimations } from '@angular/platform-browser/animations';
import { NzMessageService } from 'ng-zorro-antd/message';
import { DonHangCuaToiComponent } from './don-hang-cua-toi.component';
import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { XacThucService } from '../../he-thong/dich-vu/xac-thuc.service';
import { DonHang, NguoiDung } from '../../shared/mo-hinh/du-lieu.model';

describe('DonHangCuaToiComponent', () => {
  let component: DonHangCuaToiComponent;
  let fixture: ComponentFixture<DonHangCuaToiComponent>;

  const mockOrders: DonHang[] = [
    {
      id: 'dh-1',
      maDon: 'DH001',
      tenKhachHang: 'Nguyễn Văn A',
      soDienThoai: '0901234567',
      diaChi: 'Hà Nội',
      tongTien: 500000,
      trangThai: 'cho_xu_ly',
      ngayTao: '2026-12-01T10:00:00Z',
      chiTiet: []
    }
  ];

  const duLieuMock = {
    getDonHangCuaKhachHang: vi.fn(() => of(mockOrders)),
    getDanhSachDanhGiaCuaToi: vi.fn(() => of([])),
    xacNhanThanhToanVietQr: vi.fn(() => of(void 0))
  };

  const mockUser: NguoiDung = {
    id: 'user-1',
    tenDangNhap: 'nguyenvana',
    hoTen: 'Nguyễn Văn A',
    email: 'a@test.com',
    soDienThoai: '0901234567',
    vaiTro: 'khach_hang'
  };

  const xacThucMock = {
    daDangNhap: vi.fn(() => true),
    currentUser: signal<NguoiDung | null>(mockUser)
  };

  const messageMock = {
    success: vi.fn(),
    warning: vi.fn(),
    error: vi.fn()
  };

  beforeEach(async () => {
    vi.clearAllMocks();

    await TestBed.configureTestingModule({
      imports: [DonHangCuaToiComponent],
      providers: [
        provideRouter([]),
        provideNoopAnimations(),
        { provide: DuLieuService, useValue: duLieuMock },
        { provide: XacThucService, useValue: xacThucMock },
        { provide: NzMessageService, useValue: messageMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(DonHangCuaToiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('nên khởi tạo DonHangCuaToiComponent và nạp danh sách đơn hàng', () => {
    expect(component).toBeTruthy();
    expect(duLieuMock.getDonHangCuaKhachHang).toHaveBeenCalled();
    expect(component.tatCaDonHang().length).toBe(1);
    expect(component.soLuongChoXuLy()).toBe(1);
  });
});
