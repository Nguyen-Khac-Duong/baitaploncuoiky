import { ComponentFixture, TestBed } from '@angular/core/testing';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { of } from 'rxjs';
import { provideNoopAnimations } from '@angular/platform-browser/animations';
import { NzMessageService } from 'ng-zorro-antd/message';
import { AdminRutTienComponent } from './rut-tien.component';
import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { YeuCauRutTien } from '../../shared/mo-hinh/du-lieu.model';

describe('AdminRutTienComponent', () => {
  let component: AdminRutTienComponent;
  let fixture: ComponentFixture<AdminRutTienComponent>;

  const mockRequests: YeuCauRutTien[] = [
    {
      id: 'rt-1',
      cuaHangId: 'shop-1',
      tenCuaHang: 'Shop A',
      soTien: 500000,
      tenNganHang: 'VCB',
      soTaiKhoan: '123456',
      tenChuTaiKhoan: 'NGUYEN VAN A',
      trangThai: 'ChoDuyet',
      creationTime: '2026-12-01T10:00:00Z'
    }
  ];

  beforeEach(async () => {
    const duLieuMock = {
      getAdminPayoutRequests: vi.fn(() => of({ items: mockRequests, totalCount: 1 })),
      xuLyRutTien: vi.fn(() => of(mockRequests[0]))
    };
    const messageMock = {
      success: vi.fn(),
      warning: vi.fn(),
      error: vi.fn()
    };

    await TestBed.configureTestingModule({
      imports: [AdminRutTienComponent],
      providers: [
        provideNoopAnimations(),
        { provide: DuLieuService, useValue: duLieuMock },
        { provide: NzMessageService, useValue: messageMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(AdminRutTienComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('nên khởi tạo AdminRutTienComponent và mở modal từ chối', () => {
    expect(component).toBeTruthy();
    expect(component.danhSachRut().length).toBe(1);
    component.moModalTuChoi(mockRequests[0]);
    expect(component.hienModalTuChoi).toBe(true);
  });
});
