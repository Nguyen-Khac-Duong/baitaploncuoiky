import { ComponentFixture, TestBed } from '@angular/core/testing';
import { signal } from '@angular/core';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { provideNoopAnimations } from '@angular/platform-browser/animations';
import { provideNzIconsTesting } from 'ng-zorro-antd/icon/testing';
import { KhungChinhComponent } from './khung-chinh.component';
import { XacThucService } from '../../he-thong/dich-vu/xac-thuc.service';
import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { ThongBaoService } from '../../he-thong/dich-vu/thong-bao.service';
import { NguoiDung } from '../../shared/mo-hinh/du-lieu.model';

describe('KhungChinhComponent', () => {
  let component: KhungChinhComponent;
  let fixture: ComponentFixture<KhungChinhComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [KhungChinhComponent],
      providers: [
        provideRouter([]),
        provideNoopAnimations(),
        provideNzIconsTesting(),
        {
          provide: XacThucService,
          useValue: {
            currentUser: signal<NguoiDung | null>(null),
            dangXuat: vi.fn()
          }
        },
        {
          provide: DuLieuService,
          useValue: {
            getDanhSachDonHang: vi.fn(() => of([]))
          }
        },
        {
          provide: ThongBaoService,
          useValue: { thongTin: vi.fn() }
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(KhungChinhComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('nên khởi tạo KhungChinhComponent thành công', () => {
    expect(component).toBeTruthy();
  });

  it('nên thay đổi trạng thái sidebarThuGon khi gọi onToggleSidebar', () => {
    expect(component.sidebarThuGon).toBe(false);
    component.onToggleSidebar();
    expect(component.sidebarThuGon).toBe(true);
    component.onToggleSidebar();
    expect(component.sidebarThuGon).toBe(false);
  });
});
