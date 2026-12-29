import { ComponentFixture, TestBed } from '@angular/core/testing';
import { importProvidersFrom, signal } from '@angular/core';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { provideRouter } from '@angular/router';
import { DEFAULT_DYNAMIC_LAYOUTS, DYNAMIC_LAYOUTS_TOKEN } from '@abp/ng.core';
import { CoreTestingModule } from '@abp/ng.core/testing';
import { ThemeSharedTestingModule } from '@abp/ng.theme.shared/testing';
import { AppComponent } from './app.component';
import { ThongBaoService, ThongBaoToast } from './he-thong/dich-vu/thong-bao.service';

describe('AppComponent', () => {
  let component: AppComponent;
  let fixture: ComponentFixture<AppComponent>;

  const thongBaoMock = {
    danhSachToast: signal<ThongBaoToast[]>([]),
    dongToast: vi.fn()
  };

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AppComponent],
      providers: [
        provideRouter([]),
        { provide: DYNAMIC_LAYOUTS_TOKEN, useValue: DEFAULT_DYNAMIC_LAYOUTS },
        importProvidersFrom(
          CoreTestingModule.withConfig(),
          ThemeSharedTestingModule.withConfig()
        ),
        { provide: ThongBaoService, useValue: thongBaoMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(AppComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('nên khởi tạo AppComponent gốc của ứng dụng', () => {
    expect(component).toBeTruthy();
  });
});
