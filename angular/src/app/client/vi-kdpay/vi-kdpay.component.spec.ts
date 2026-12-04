import { ComponentFixture, TestBed } from '@angular/core/testing';
import { signal } from '@angular/core';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { provideNoopAnimations } from '@angular/platform-browser/animations';
import { NzMessageService } from 'ng-zorro-antd/message';
import { ViKdpayComponent } from './vi-kdpay.component';
import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { XacThucService } from '../../he-thong/dich-vu/xac-thuc.service';
import { NguoiDung, ViKDpay } from '../../shared/mo-hinh/du-lieu.model';

describe('ViKdpayComponent', () => {
  let component: ViKdpayComponent;
  let fixture: ComponentFixture<ViKdpayComponent>;

  const mockWallet: ViKDpay = {
    id: 'vi-1',
    nguoiDungId: 'user-1',
    maVi: 'KDPAY-001',
    daKichHoat: true,
    soDuKhaDung: 1500000,
    soDuDongBang: 0,
    tongTienDaNap: 2000000,
    tongTienDaChi: 500000,
    tongTienDaNhan: 0,
    tongTienDaRut: 0,
    daCoPin: true,
    tenNganHang: 'MBBank',
    soTaiKhoanNganHang: '0901234567',
    tenChuTaiKhoan: 'NGUYEN VAN A',
    giaoDichGanNhat: []
  };

  const mockUser: NguoiDung = {
    id: 'user-1',
    tenDangNhap: 'nguyenvana',
    hoTen: 'Nguyễn Văn A',
    email: 'a@test.com',
    vaiTro: 'khach_hang'
  };

  const duLieuMock = {
    viKDpaySignal: signal<ViKDpay | null>(mockWallet),
    getViKDpay: vi.fn(() => of(mockWallet)),
    kichHoatViKDpay: vi.fn(() => of(mockWallet)),
    napTienKDpay: vi.fn(() => of(mockWallet)),
    guiOtpRutTienKDpay: vi.fn(() => of({ thanhCong: true, thongBao: 'Đã gửi OTP' })),
    rutTienKDpay: vi.fn(() => of(mockWallet)),
    thietLapPinKDpay: vi.fn(() => of(mockWallet)),
    doiPinKDpay: vi.fn(() => of(mockWallet)),
    datLaiPinBangMatKhauKDpay: vi.fn(() => of(mockWallet))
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
      imports: [ViKdpayComponent],
      providers: [
        provideRouter([]),
        provideNoopAnimations(),
        { provide: DuLieuService, useValue: duLieuMock },
        { provide: XacThucService, useValue: xacThucMock },
        { provide: NzMessageService, useValue: messageMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(ViKdpayComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('nên khởi tạo ViKdpayComponent và nạp thông tin ví KDpay', () => {
    expect(component).toBeTruthy();
    expect(duLieuMock.getViKDpay).toHaveBeenCalled();
    expect(component.wallet()?.soDuKhaDung).toBe(1500000);
    expect(component.dangTai()).toBe(false);
  });
});
