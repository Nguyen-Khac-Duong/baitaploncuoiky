import { ComponentFixture, TestBed } from '@angular/core/testing';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { provideRouter } from '@angular/router';
import { provideNoopAnimations } from '@angular/platform-browser/animations';
import { provideNzIconsTesting } from 'ng-zorro-antd/icon/testing';
import { SidebarComponent } from './sidebar.component';
import { XacThucService } from '../../../he-thong/dich-vu/xac-thuc.service';
import { ThongBaoService } from '../../../he-thong/dich-vu/thong-bao.service';

describe('SidebarComponent', () => {
  let component: SidebarComponent;
  let fixture: ComponentFixture<SidebarComponent>;

  const xacThucMock = {
    dangXuat: vi.fn()
  };

  const thongBaoMock = {
    thongTin: vi.fn()
  };

  beforeEach(async () => {
    vi.clearAllMocks();

    await TestBed.configureTestingModule({
      imports: [SidebarComponent],
      providers: [
        provideRouter([]),
        provideNoopAnimations(),
        provideNzIconsTesting(),
        { provide: XacThucService, useValue: xacThucMock },
        { provide: ThongBaoService, useValue: thongBaoMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(SidebarComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('nên khởi tạo SidebarComponent thành công', () => {
    expect(component).toBeTruthy();
  });

  it('nên có đủ 9 mục menu quản trị', () => {
    expect(component.menuItems.length).toBe(9);
  });

  it('nên có class collapsed khi set input thuGon', async () => {
    fixture.componentRef.setInput('thuGon', true);
    fixture.detectChanges();
    await fixture.whenStable();
    const sidebarEl = fixture.nativeElement.querySelector('.sidebar') as HTMLElement;
    expect(sidebarEl.classList.contains('collapsed')).toBe(true);
  });
});
