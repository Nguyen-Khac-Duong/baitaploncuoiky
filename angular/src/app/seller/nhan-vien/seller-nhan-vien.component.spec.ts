import { ComponentFixture, TestBed } from '@angular/core/testing';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { of } from 'rxjs';
import { provideNoopAnimations } from '@angular/platform-browser/animations';
import { provideNzIconsTesting } from 'ng-zorro-antd/icon/testing';
import { SellerNhanVienComponent } from './seller-nhan-vien.component';
import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { ThongBaoService } from '../../he-thong/dich-vu/thong-bao.service';
import { NhanVienCuaHang } from '../../shared/mo-hinh/du-lieu.model';

describe('SellerNhanVienComponent', () => {
  let component: SellerNhanVienComponent;
  let fixture: ComponentFixture<SellerNhanVienComponent>;

  const mockStaff: NhanVienCuaHang[] = [
    {
      id: 'nv-1',
      cuaHangId: 'shop-1',
      nguoiDungId: 'u-nv1',
      hoTen: 'Nhân Viên A',
      email: 'nv01',
      vaiTro: 'Staff',
      dangHoatDong: true,
      creationTime: '2026-12-01T10:00:00Z'
    }
  ];

  beforeEach(async () => {
    const duLieuMock = {
      getMyStaffList: vi.fn(() => of(mockStaff)),
      taoNhanVienCuaHang: vi.fn(() => of(mockStaff[0])),
      doiTrangThaiNhanVien: vi.fn(() => of(mockStaff[0])),
      xoaNhanVienCuaHang: vi.fn(() => of(void 0)),
      datLaiMatKhauNhanVien: vi.fn(() => of(void 0)),
      getThongKeHieuSuatNhanVien: vi.fn(() => of([])),
      getNhatKyHoatDongShop: vi.fn(() => of([]))
    };
    const thongBaoMock = {
      thanhCong: vi.fn(),
      thatBai: vi.fn()
    };

    await TestBed.configureTestingModule({
      imports: [SellerNhanVienComponent],
      providers: [
        provideNoopAnimations(),
        provideNzIconsTesting(),
        { provide: DuLieuService, useValue: duLieuMock },
        { provide: ThongBaoService, useValue: thongBaoMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(SellerNhanVienComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('nên khởi tạo SellerNhanVienComponent và chuyển tab Nhật ký nhân viên', () => {
    expect(component).toBeTruthy();
    expect(component.danhSach().length).toBe(1);
    component.moTabNhatKy();
    expect(component.tabHienTai()).toBe('nhat-ky');
  });
});
