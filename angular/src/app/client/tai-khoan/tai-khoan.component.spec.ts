import { ComponentFixture, TestBed } from '@angular/core/testing';
import { signal } from '@angular/core';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { TaiKhoanComponent } from './tai-khoan.component';
import { XacThucService } from '../../he-thong/dich-vu/xac-thuc.service';
import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { ThongBaoService } from '../../he-thong/dich-vu/thong-bao.service';
import { CuaHang, NguoiDung } from '../../shared/mo-hinh/du-lieu.model';

describe('TaiKhoanComponent', () => {
  let component: TaiKhoanComponent;
  let fixture: ComponentFixture<TaiKhoanComponent>;

  const mockUser: NguoiDung = {
    id: 'user-1',
    tenDangNhap: 'nguyenvana',
    hoTen: 'Nguyễn Văn A',
    email: 'vana@test.com',
    soDienThoai: '0912345678',
    vaiTro: 'khach_hang'
  };

  const xacThucMock = {
    daDangNhap: vi.fn(() => true),
    currentUser: signal<NguoiDung | null>(mockUser),
    getDanhSachDiaChi: vi.fn(() => []),
    capNhatHoSo: vi.fn(() => of(mockUser)),
    themHoacCapNhatDiaChi: vi.fn(() => []),
    xoaDiaChi: vi.fn(() => []),
    datDiaChiMacDinh: vi.fn(() => []),
    doiMatKhau: vi.fn(() => of({ success: true, message: 'OK' }))
  };

  const duLieuMock = {
    myStoreSignal: signal<CuaHang | null>(null),
    getDanhSachVoucherSan: vi.fn(() => of([])),
    getDanhSachVouchers: vi.fn(() => of([])),
    taiThongTinShopCuaToi: vi.fn(),
    uploadHinhAnh: vi.fn(() => of({ url: '/avatar.jpg' })),
    dangKyCuaHang: vi.fn(() => of(null))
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
      imports: [TaiKhoanComponent],
      providers: [
        provideRouter([]),
        { provide: XacThucService, useValue: xacThucMock },
        { provide: DuLieuService, useValue: duLieuMock },
        { provide: ThongBaoService, useValue: thongBaoMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(TaiKhoanComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('nên khởi tạo TaiKhoanComponent và điền sẵn thông tin hồ sơ', () => {
    expect(component).toBeTruthy();
    expect(component.formHoSo.value.hoTen).toBe('Nguyễn Văn A');
    expect(component.formHoSo.value.soDienThoai).toBe('0912345678');
  });

  it('nên chuyển tab tài khoản khi gọi doiTab', () => {
    component.doiTab('diachi');
    expect(component.tabHienTai()).toBe('diachi');
    component.doiTab('voucher');
    expect(component.tabHienTai()).toBe('voucher');
  });
});
