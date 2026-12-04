import { ComponentFixture, TestBed } from '@angular/core/testing';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { provideNoopAnimations } from '@angular/platform-browser/animations';
import { NzMessageService } from 'ng-zorro-antd/message';
import { AdminGianHangComponent } from './gian-hang.component';
import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { CuaHang } from '../../shared/mo-hinh/du-lieu.model';

describe('AdminGianHangComponent', () => {
  let component: AdminGianHangComponent;
  let fixture: ComponentFixture<AdminGianHangComponent>;

  const mockShops: CuaHang[] = [
    {
      id: 'shop-1',
      ten: 'Shop A',
      slug: 'shop-a',
      chuSoHuuId: 'u1',
      soDienThoai: '0901234567',
      email: 'a@test.com',
      diaChi: 'HN',
      trangThai: 'ChoDuyet',
      phanTramHoaHong: 5
    }
  ];

  beforeEach(async () => {
    const duLieuMock = {
      getDanhSachCuaHang: vi.fn(() => of({ items: mockShops, totalCount: 1 })),
      duyetShop: vi.fn(() => of(mockShops[0])),
      khoaShop: vi.fn(() => of(mockShops[0])),
      moKhoaShop: vi.fn(() => of(mockShops[0]))
    };
    const messageMock = {
      success: vi.fn(),
      warning: vi.fn(),
      error: vi.fn()
    };

    await TestBed.configureTestingModule({
      imports: [AdminGianHangComponent],
      providers: [
        provideRouter([]),
        provideNoopAnimations(),
        { provide: DuLieuService, useValue: duLieuMock },
        { provide: NzMessageService, useValue: messageMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(AdminGianHangComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('nên khởi tạo AdminGianHangComponent và ánh xạ nhãn trạng thái shop', () => {
    expect(component).toBeTruthy();
    expect(component.danhSachShop().length).toBe(1);
    expect(component.layTenTrangThai('ChoDuyet')).toBe('Chờ Duyệt Mở Shop');
  });
});
