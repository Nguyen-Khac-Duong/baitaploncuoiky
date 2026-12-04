import { ComponentFixture, TestBed } from '@angular/core/testing';
import { signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { of } from 'rxjs';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { DangNhapComponent } from './dang-nhap.component';
import { XacThucService } from '../../he-thong/dich-vu/xac-thuc.service';
import { ThongBaoService } from '../../he-thong/dich-vu/thong-bao.service';
import { SellerStateService } from '../../seller/services/seller-state.service';
import { NguoiDung } from '../../shared/mo-hinh/du-lieu.model';

describe('DangNhapComponent', () => {
  let component: DangNhapComponent;
  let fixture: ComponentFixture<DangNhapComponent>;
  let mockXacThucService: {
    dangNhap: ReturnType<typeof vi.fn>;
    dangKy: ReturnType<typeof vi.fn>;
    dangNhapGoogle: ReturnType<typeof vi.fn>;
    isShopStaff: ReturnType<typeof vi.fn>;
    isCarrierLead: ReturnType<typeof vi.fn>;
    isCarrierShipper: ReturnType<typeof vi.fn>;
    isAdmin: ReturnType<typeof vi.fn>;
    daDangNhap: ReturnType<typeof vi.fn>;
    currentUser: ReturnType<typeof signal<NguoiDung | null>>;
  };
  let mockRouter: {
    navigateByUrl: ReturnType<typeof vi.fn>;
    navigate: ReturnType<typeof vi.fn>;
  };

  beforeEach(async () => {
    mockXacThucService = {
      dangNhap: vi.fn(),
      dangKy: vi.fn(() => of({ thanhCong: true, thongBao: 'OK' })),
      dangNhapGoogle: vi.fn(() => of(null)),
      isShopStaff: vi.fn(() => false),
      isCarrierLead: vi.fn(() => false),
      isCarrierShipper: vi.fn(() => false),
      isAdmin: vi.fn(() => false),
      daDangNhap: vi.fn(() => false),
      currentUser: signal<NguoiDung | null>(null)
    };
    mockRouter = {
      navigateByUrl: vi.fn(),
      navigate: vi.fn()
    };

    await TestBed.configureTestingModule({
      imports: [DangNhapComponent],
      providers: [
        { provide: XacThucService, useValue: mockXacThucService },
        {
          provide: ThongBaoService,
          useValue: {
            thanhCong: vi.fn(),
            thatBai: vi.fn(),
            canhBao: vi.fn()
          }
        },
        {
          provide: SellerStateService,
          useValue: {
            taiThongTinShop: vi.fn(() => of(null))
          }
        },
        { provide: Router, useValue: mockRouter },
        {
          provide: ActivatedRoute,
          useValue: {
            queryParams: of({}),
            snapshot: { queryParams: {} }
          }
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(DangNhapComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('nên khởi tạo component thành công', () => {
    expect(component).toBeTruthy();
  });

  it('nên báo lỗi validator tài khoản/email khi để trống', () => {
    const emailControl = component.emailControl;
    emailControl?.setValue('');
    expect(emailControl?.hasError('required')).toBe(true);

    emailControl?.setValue('admin');
    expect(emailControl?.valid).toBe(true);

    emailControl?.setValue('admin@gmail.com');
    expect(emailControl?.valid).toBe(true);
  });

  it('nên chuyển hướng sang trang quản trị khi Admin đăng nhập thành công', () => {
    mockXacThucService.dangNhap.mockReturnValue(of({
      id: 'admin',
      tenDangNhap: 'admin',
      email: 'admin@gmail.com',
      vaiTro: 'admin',
      hoTen: 'Admin'
    }));

    component.formDangNhap.setValue({
      email: 'admin@gmail.com',
      matKhau: '123456'
    });

    component.xuLyDangNhap();

    expect(mockXacThucService.dangNhap).toHaveBeenCalledWith('admin@gmail.com', '123456');
    expect(component.loiDangNhap).toBe(false);
    expect(mockRouter.navigateByUrl).toHaveBeenCalledWith('/admin/tong-quan');
  });

  it('nên chuyển hướng sang /cua-hang khi Khách hàng đăng nhập thành công', () => {
    mockXacThucService.dangNhap.mockReturnValue(of({
      id: 'khach',
      tenDangNhap: 'khach',
      email: 'khachhang@gmail.com',
      vaiTro: 'khach_hang',
      hoTen: 'Khach Hang'
    }));

    component.formDangNhap.setValue({
      email: 'khachhang@gmail.com',
      matKhau: '123456'
    });

    component.xuLyDangNhap();

    expect(mockRouter.navigateByUrl).toHaveBeenCalledWith('/cua-hang');
  });

  it('nên hiển thị lỗi đăng nhập khi thông tin đăng nhập sai', () => {
    mockXacThucService.dangNhap.mockReturnValue(of(null));

    component.formDangNhap.setValue({
      email: 'wrong@gmail.com',
      matKhau: 'wrongpass'
    });

    component.xuLyDangNhap();

    expect(mockXacThucService.dangNhap).toHaveBeenCalledWith('wrong@gmail.com', 'wrongpass');
    expect(component.loiDangNhap).toBe(true);
    expect(mockRouter.navigateByUrl).not.toHaveBeenCalled();
  });
});
