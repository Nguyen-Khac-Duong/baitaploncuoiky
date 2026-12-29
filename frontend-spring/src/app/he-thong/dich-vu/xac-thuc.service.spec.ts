import { TestBed } from '@angular/core/testing';
import { PLATFORM_ID } from '@angular/core';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { of, firstValueFrom } from 'rxjs';
import { OAuthService } from 'angular-oauth2-oidc';
import { ConfigStateService, CurrentUserDto } from '@abp/ng.core';
import { XacThucService } from './xac-thuc.service';
import { environment } from '../../../environments/environment';

describe('XacThucService (Xác thực & Phân quyền đa Role)', () => {
  let service: XacThucService;
  let httpMock: HttpTestingController;
  let hasValidToken = true;
  let mockCurrentUserDto: Partial<CurrentUserDto>;

  let oAuthMock: {
    hasValidAccessToken: ReturnType<typeof vi.fn>;
    getRefreshToken: ReturnType<typeof vi.fn>;
    refreshToken: ReturnType<typeof vi.fn>;
    fetchTokenUsingPasswordFlow: ReturnType<typeof vi.fn>;
    fetchTokenUsingGrant: ReturnType<typeof vi.fn>;
    logOut: ReturnType<typeof vi.fn>;
  };

  let configStateMock: {
    getOne: ReturnType<typeof vi.fn>;
    refreshAppState: ReturnType<typeof vi.fn>;
  };

  const apiBase = environment.apis.default.url || 'https://localhost:44351';

  beforeEach(() => {
    localStorage.clear();
    hasValidToken = true;
    mockCurrentUserDto = {
      isAuthenticated: true,
      id: 'user-1',
      userName: 'khach01',
      email: 'khach01@test.vn',
      name: 'Nguyễn',
      surName: 'Khách',
      phoneNumber: '0901112223',
      roles: []
    };

    oAuthMock = {
      hasValidAccessToken: vi.fn(() => hasValidToken),
      getRefreshToken: vi.fn(() => null),
      refreshToken: vi.fn(async () => ({})),
      fetchTokenUsingPasswordFlow: vi.fn(async () => ({})),
      fetchTokenUsingGrant: vi.fn(async () => ({})),
      logOut: vi.fn()
    };

    configStateMock = {
      getOne: vi.fn(() => mockCurrentUserDto),
      refreshAppState: vi.fn(() => of(void 0))
    };

    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: PLATFORM_ID, useValue: 'browser' },
        { provide: OAuthService, useValue: oAuthMock },
        { provide: ConfigStateService, useValue: configStateMock }
      ]
    });

    service = TestBed.inject(XacThucService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  it('nên đồng bộ phiên OAuth khi khởi tạo và nhận diện đúng Role Khách hàng', () => {
    expect(service.daDangNhap()).toBe(true);
    expect(service.isKhachHang()).toBe(true);
    expect(service.isAdmin()).toBe(false);
    expect(service.laAdmin()).toBe(false);
    expect(service.getVaiTro()).toBe('khach_hang');
  });

  it('nên nhận diện chính xác toàn bộ các Role: Admin, ShopStaff, CarrierLead, CarrierShipper', () => {
    mockCurrentUserDto = { ...mockCurrentUserDto, roles: ['Admin'] };
    expect(service.isAdmin()).toBe(true);
    expect(service.laAdmin()).toBe(true);

    mockCurrentUserDto = { ...mockCurrentUserDto, roles: ['ShopStaff'] };
    expect(service.isAdmin()).toBe(false);
    expect(service.isShopStaff()).toBe(true);
    expect(service.isCarrier()).toBe(false);

    mockCurrentUserDto = { ...mockCurrentUserDto, roles: ['CarrierLead'] };
    expect(service.isCarrierLead()).toBe(true);
    expect(service.isCarrierShipper()).toBe(false);
    expect(service.isCarrier()).toBe(true);

    mockCurrentUserDto = { ...mockCurrentUserDto, roles: ['CarrierShipper'] };
    expect(service.isCarrierShipper()).toBe(true);
    expect(service.isCarrierLead()).toBe(false);
    expect(service.isCarrier()).toBe(true);

    hasValidToken = false;
    expect(service.isAdmin()).toBe(false);
    expect(service.isShopStaff()).toBe(false);
    expect(service.isCarrier()).toBe(false);
  });

  it('nên đăng nhập thành công qua OpenIddict Password Flow và Google Grant', async () => {
    mockCurrentUserDto = {
      isAuthenticated: true,
      id: 'admin-1',
      userName: 'admin',
      email: 'admin@shoptech.vn',
      roles: ['admin']
    };

    const user = await firstValueFrom(service.dangNhap('admin', '1q2w3E*'));
    expect(oAuthMock.fetchTokenUsingPasswordFlow).toHaveBeenCalledWith('admin', '1q2w3E*');
    expect(user?.vaiTro).toBe('admin');
    expect(service.isAdmin()).toBe(true);

    const gUser = await firstValueFrom(service.dangNhapGoogle('mock-id-token'));
    expect(oAuthMock.fetchTokenUsingGrant).toHaveBeenCalledWith('google', { id_token: 'mock-id-token' });
    expect(gUser?.tenDangNhap).toBe('admin');
  });

  it('nên đăng ký tài khoản mới và lưu sẵn thông tin giao hàng', async () => {
    const promise = firstValueFrom(
      service.dangKy({
        hoTen: 'Trần Buyer',
        tenDangNhap: 'tranbuyer',
        email: 'tran@test.vn',
        matKhau: '123456Aa*',
        soDienThoai: '0988777666',
        diaChi: 'Hà Nội'
      })
    );

    const req = httpMock.expectOne(`${apiBase}/api/account/register`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body.userName).toBe('tranbuyer');
    req.flush({});

    const res = await promise;
    expect(res.thanhCong).toBe(true);
    expect(service.layThongTinGiaoHang('tran@test.vn')?.soDienThoai).toBe('0988777666');
  });

  it('nên truyền đúng cờ khongChuyenHuong khi đăng xuất ĐVVC hoặc người dùng', () => {
    service.dangXuat(true);
    expect(oAuthMock.logOut).toHaveBeenCalledWith(true);
    expect(service.currentUser()).toBeNull();
    expect(localStorage.getItem('auth_current_user')).toBeNull();

    service.dangXuat();
    expect(oAuthMock.logOut).toHaveBeenCalledWith(false);
  });

  it('nên đổi mật khẩu, cập nhật hồ sơ và quản lý sổ địa chỉ nhận hàng', async () => {
    const pwPromise = firstValueFrom(service.doiMatKhau('OldPass1!', 'NewPass1!'));
    const pwReq = httpMock.expectOne(`${apiBase}/api/account/my-profile/change-password`);
    expect(pwReq.request.method).toBe('POST');
    pwReq.flush({});
    expect((await pwPromise).thanhCong).toBe(true);

    const profilePromise = firstValueFrom(
      service.capNhatHoSo({ hoTen: 'Lê Minh Anh', soDienThoai: '0912000111' })
    );
    const profileReq = httpMock.expectOne(`${apiBase}/api/account/my-profile`);
    profileReq.flush({});
    expect((await profilePromise).thanhCong).toBe(true);
    expect(service.currentUser()?.hoTen).toBe('Lê Minh Anh');

    const added = service.themHoacCapNhatDiaChi({
      hoTen: 'Lê Minh Anh',
      soDienThoai: '0912000111',
      diaChiChiTiet: 'Số 1 Đại Cồ Việt',
      loaiDiaChi: 'VanPhong',
      laMacDinh: true
    });
    expect(added.length).toBeGreaterThan(0);
    expect(added[0].laMacDinh).toBe(true);

    const afterDelete = service.xoaDiaChi(added[0].id);
    expect(afterDelete.some(x => x.id === added[0].id)).toBe(false);
  });
});
