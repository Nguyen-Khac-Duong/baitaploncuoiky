import { ComponentFixture, TestBed } from '@angular/core/testing';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { of } from 'rxjs';
import { provideNoopAnimations } from '@angular/platform-browser/animations';
import { provideNzIconsTesting } from 'ng-zorro-antd/icon/testing';
import { NzMessageService } from 'ng-zorro-antd/message';
import { AdminVoucherComponent } from './admin-voucher.component';
import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { VoucherItem } from '../../shared/mo-hinh/du-lieu.model';

describe('AdminVoucherComponent', () => {
  let component: AdminVoucherComponent;
  let fixture: ComponentFixture<AdminVoucherComponent>;

  const mockVouchers: VoucherItem[] = [
    {
      id: 'v-1',
      maVoucher: 'SAN_FREESHIP',
      tieuDe: 'Voucher Sàn',
      loaiGiamGia: 'SoTien',
      giaTriGiam: 30000,
      giaTriDonToiThieu: 100000,
      soLuong: 500,
      soLuongDaDung: 10,
      ngayBatDau: '2026-01-01',
      ngayKetThuc: '2027-01-01',
      kichHoat: true
    }
  ];

  beforeEach(async () => {
    const duLieuMock = {
      getDanhSachVouchers: vi.fn(() => of(mockVouchers)),
      doiTrangThaiVoucher: vi.fn(() => of(mockVouchers[0])),
      taoVoucher: vi.fn(() => of(mockVouchers[0])),
      capNhatVoucher: vi.fn(() => of(mockVouchers[0])),
      xoaVoucher: vi.fn(() => of(void 0))
    };
    const messageMock = {
      success: vi.fn(),
      warning: vi.fn(),
      error: vi.fn()
    };

    await TestBed.configureTestingModule({
      imports: [AdminVoucherComponent],
      providers: [
        provideNoopAnimations(),
        provideNzIconsTesting(),
        { provide: DuLieuService, useValue: duLieuMock },
        { provide: NzMessageService, useValue: messageMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(AdminVoucherComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('nên khởi tạo AdminVoucherComponent và phân loại voucher sàn vs shop', () => {
    expect(component).toBeTruthy();
    expect(component.danhSachSan().length).toBe(1);
    expect(component.danhSachShop().length).toBe(0);
    expect(component.tongDangHoatDong()).toBe(1);
  });
});
