import { ComponentFixture, TestBed } from '@angular/core/testing';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { of } from 'rxjs';
import { provideNoopAnimations } from '@angular/platform-browser/animations';
import { provideNzIconsTesting } from 'ng-zorro-antd/icon/testing';
import { NzMessageService } from 'ng-zorro-antd/message';
import { TaiKhoanComponent } from './tai-khoan.component';
import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { NguoiDungHeThong } from '../../shared/mo-hinh/du-lieu.model';

describe('AdminTaiKhoanComponent', () => {
  let component: TaiKhoanComponent;
  let fixture: ComponentFixture<TaiKhoanComponent>;

  const mockUsers: NguoiDungHeThong[] = [
    {
      id: 'u1',
      userName: 'admin',
      email: 'admin@test.com',
      isActive: true,
      creationTime: '2026-12-01T10:00:00Z'
    }
  ];

  beforeEach(async () => {
    const duLieuMock = {
      getDanhSachNguoiDung: vi.fn(() => of({ items: mockUsers, totalCount: 1 }))
    };
    const messageMock = {
      success: vi.fn(),
      warning: vi.fn(),
      error: vi.fn()
    };

    await TestBed.configureTestingModule({
      imports: [TaiKhoanComponent],
      providers: [
        provideNoopAnimations(),
        provideNzIconsTesting(),
        { provide: DuLieuService, useValue: duLieuMock },
        { provide: NzMessageService, useValue: messageMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(TaiKhoanComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('nên khởi tạo TaiKhoanComponent và nạp danh sách tài khoản', () => {
    expect(component).toBeTruthy();
    expect(component.danhSach().length).toBe(1);
  });
});
