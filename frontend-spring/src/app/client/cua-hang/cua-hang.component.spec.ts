import { ComponentFixture, TestBed } from '@angular/core/testing';
import { signal } from '@angular/core';
import { describe, it, expect, beforeEach } from 'vitest';
import { provideRouter } from '@angular/router';
import { CuaHangComponent } from './cua-hang.component';
import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { XacThucService } from '../../he-thong/dich-vu/xac-thuc.service';
import { DanhMucTree, SanPham } from '../../shared/mo-hinh/du-lieu.model';

describe('CuaHangComponent', () => {
  let component: CuaHangComponent;
  let fixture: ComponentFixture<CuaHangComponent>;

  beforeEach(async () => {
    const duLieuMock = {
      cayDanhMucSignal: signal<DanhMucTree[]>([]),
      sanPhamListSignal: signal<SanPham[]>([]),
      layTenShop: () => 'Shop Test',
      laSanPhamCuaShopToi: () => false
    };
    const xacThucMock = {
      isShopStaff: () => false,
      daDangNhap: () => false,
      currentUser: signal(null)
    };

    await TestBed.configureTestingModule({
      imports: [CuaHangComponent],
      providers: [
        provideRouter([]),
        { provide: DuLieuService, useValue: duLieuMock },
        { provide: XacThucService, useValue: xacThucMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(CuaHangComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('nên khởi tạo CuaHangComponent thành công', () => {
    expect(component).toBeTruthy();
  });

  it('nên khởi tạo bộ lọc danh mục mặc định là all', () => {
    expect(component.nganhHangChaDuocChon()).toBe('all');
    expect(component.danhMucConDuocChon()).toBe('all');
  });
});
