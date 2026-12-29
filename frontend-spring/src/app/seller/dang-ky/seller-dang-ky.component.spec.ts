import { ComponentFixture, TestBed } from '@angular/core/testing';
import { signal } from '@angular/core';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { SellerDangKyComponent } from './seller-dang-ky.component';
import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { XacThucService } from '../../he-thong/dich-vu/xac-thuc.service';
import { SellerStateService } from '../services/seller-state.service';
import { CuaHang, NguoiDung } from '../../shared/mo-hinh/du-lieu.model';

describe('SellerDangKyComponent', () => {
  let component: SellerDangKyComponent;
  let fixture: ComponentFixture<SellerDangKyComponent>;

  beforeEach(async () => {
    const duLieuMock = {
      dangKyCuaHang: vi.fn(() => of(null))
    };
    const xacThucMock = {
      currentUser: signal<NguoiDung | null>({
        id: 'u1',
        email: 'seller@test.com',
        hoTen: 'Chủ Shop',
        vaiTro: 'khach_hang'
      })
    };
    const sellerStateMock = {
      cuaHang: signal<CuaHang | null>(null),
      dangTai: signal(false),
      taiThongTinShop: vi.fn(() => of(null))
    };
    const messageMock = {
      success: vi.fn(),
      warning: vi.fn(),
      error: vi.fn(),
      info: vi.fn()
    };

    await TestBed.configureTestingModule({
      imports: [SellerDangKyComponent],
      providers: [
        provideRouter([]),
        { provide: DuLieuService, useValue: duLieuMock },
        { provide: XacThucService, useValue: xacThucMock },
        { provide: SellerStateService, useValue: sellerStateMock },
        { provide: NzMessageService, useValue: messageMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(SellerDangKyComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('nên khởi tạo SellerDangKyComponent và gợi ý email người dùng', () => {
    expect(component).toBeTruthy();
    expect(component.form.value.email).toBe('seller@test.com');
  });
});
