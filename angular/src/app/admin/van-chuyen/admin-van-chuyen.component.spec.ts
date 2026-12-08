import { ComponentFixture, TestBed } from '@angular/core/testing';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { of } from 'rxjs';
import { provideNoopAnimations } from '@angular/platform-browser/animations';
import { NzMessageService } from 'ng-zorro-antd/message';
import { AdminVanChuyenComponent } from './admin-van-chuyen.component';
import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { NhanVienVanChuyen } from '../../shared/mo-hinh/du-lieu.model';

describe('AdminVanChuyenComponent', () => {
  let component: AdminVanChuyenComponent;
  let fixture: ComponentFixture<AdminVanChuyenComponent>;

  const mockCarriers: NhanVienVanChuyen[] = [
    {
      id: 'nv-1',
      nguoiDungId: 'u-1',
      hoTen: 'Trưởng Bưu Cục J&T',
      email: 'lead@jtexpress.vn',
      donViVanChuyen: 'J&T Express',
      vaiTro: 'CarrierLead',
      dangHoatDong: true,
      creationTime: '2026-12-01T00:00:00Z'
    }
  ];

  const duLieuMock = {
    getAllCarriersForAdmin: vi.fn(() => of(mockCarriers)),
    adminToggleCarrierStatus: vi.fn(() => of({ ...mockCarriers[0], dangHoatDong: false }))
  };

  const messageMock = {
    success: vi.fn(),
    error: vi.fn()
  };

  beforeEach(async () => {
    vi.clearAllMocks();

    await TestBed.configureTestingModule({
      imports: [AdminVanChuyenComponent],
      providers: [
        provideNoopAnimations(),
        { provide: DuLieuService, useValue: duLieuMock },
        { provide: NzMessageService, useValue: messageMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(AdminVanChuyenComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('nên khởi tạo AdminVanChuyenComponent và lọc danh sách ĐVVC', () => {
    expect(component).toBeTruthy();
    expect(duLieuMock.getAllCarriersForAdmin).toHaveBeenCalled();
    expect(component.danhSachLoc().length).toBe(1);

    component.vaiTroLoc.set('CarrierShipper');
    expect(component.danhSachLoc().length).toBe(0);
  });

  it('nên gọi adminToggleCarrierStatus khi khóa/mở tài khoản ĐVVC', () => {
    component.doiTrangThai(mockCarriers[0]);
    expect(duLieuMock.adminToggleCarrierStatus).toHaveBeenCalledWith('nv-1');
    expect(messageMock.success).toHaveBeenCalled();
  });
});
