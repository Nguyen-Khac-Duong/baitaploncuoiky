import { ComponentFixture, TestBed } from '@angular/core/testing';
import { signal } from '@angular/core';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { ToastContainerComponent } from './toast-container.component';
import { ThongBaoService, ThongBaoToast } from '../../../he-thong/dich-vu/thong-bao.service';

describe('ToastContainerComponent', () => {
  let component: ToastContainerComponent;
  let fixture: ComponentFixture<ToastContainerComponent>;

  const danhSachToast = signal<ThongBaoToast[]>([
    {
      id: 'toast-1',
      loai: 'success',
      tieuDe: 'Thành công',
      noiDung: 'Thao tác đã hoàn tất'
    }
  ]);

  const thongBaoMock = {
    danhSachToast,
    dongToast: vi.fn()
  };

  beforeEach(async () => {
    vi.clearAllMocks();

    await TestBed.configureTestingModule({
      imports: [ToastContainerComponent],
      providers: [
        { provide: ThongBaoService, useValue: thongBaoMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(ToastContainerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('nên hiển thị thông báo toast và gọi dongToast khi bấm đóng', () => {
    expect(component).toBeTruthy();
    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.textContent).toContain('Thao tác đã hoàn tất');

    const closeBtn = compiled.querySelector('.toast-close') as HTMLButtonElement | null;
    expect(closeBtn).toBeTruthy();
    closeBtn?.click();
    expect(thongBaoMock.dongToast).toHaveBeenCalledWith('toast-1');
  });
});
