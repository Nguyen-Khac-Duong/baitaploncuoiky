import { ComponentFixture, TestBed } from '@angular/core/testing';
import { signal } from '@angular/core';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { provideNoopAnimations } from '@angular/platform-browser/animations';
import { provideNzIconsTesting } from 'ng-zorro-antd/icon/testing';
import { NzMessageService } from 'ng-zorro-antd/message';
import { SellerDonHangComponent } from './seller-don-hang.component';
import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { SellerStateService } from '../services/seller-state.service';
import { DonHang } from '../../shared/mo-hinh/du-lieu.model';

describe('SellerDonHangComponent', () => {
  let component: SellerDonHangComponent;
  let fixture: ComponentFixture<SellerDonHangComponent>;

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

  beforeEach(async () => {
    const duLieuMock = {
      getMyStoreOrders: vi.fn(() => of(mockOrders)),
      getNhatKyDonHang: vi.fn(() => of([])),
      ghiNhanXuatCsv: vi.fn(() => of(1)),
      taoVanDonHangLoat: vi.fn(() => of([])),
      doiTrangThaiDonHang: vi.fn(() => of(mockOrders[0])),
      xuLyTraHang: vi.fn(() => of(mockOrders[0])),
      xuLyWebhookVanChuyen: vi.fn(() => of(mockOrders[0]))
    };
    const sellerStateMock = {
      laChuShop: signal(true),
      taiDuLieuPhu: vi.fn()
    };
    const messageMock = {
      success: vi.fn(),
      warning: vi.fn(),
      error: vi.fn()
    };

    await TestBed.configureTestingModule({
      imports: [SellerDonHangComponent],
      providers: [
        provideRouter([]),
        provideNoopAnimations(),
        provideNzIconsTesting(),
        { provide: DuLieuService, useValue: duLieuMock },
        { provide: SellerStateService, useValue: sellerStateMock },
        { provide: NzMessageService, useValue: messageMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(SellerDonHangComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('nên khởi tạo SellerDonHangComponent và nạp danh sách đơn hàng', () => {
    expect(component).toBeTruthy();
    expect(component.danhSach().length).toBe(1);
    expect(component.demTrangThai('cho_xu_ly')).toBe(1);
  });

  it('nên mở modal chi tiết và tải nhật ký đơn hàng', () => {
    component.moModalChiTiet(mockOrders[0]);
    expect(component.hienModalChiTiet).toBe(true);
    expect(component.dhChiTiet?.maDon).toBe('DH001');
  });
});
