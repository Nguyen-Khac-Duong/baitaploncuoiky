import { ComponentFixture, TestBed } from '@angular/core/testing';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { of } from 'rxjs';
import { provideNoopAnimations } from '@angular/platform-browser/animations';
import { provideNzIconsTesting } from 'ng-zorro-antd/icon/testing';
import { NzMessageService } from 'ng-zorro-antd/message';
import { AdminDanhMucComponent } from './danh-muc.component';
import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { DanhMucTree } from '../../shared/mo-hinh/du-lieu.model';

describe('AdminDanhMucComponent', () => {
  let component: AdminDanhMucComponent;
  let fixture: ComponentFixture<AdminDanhMucComponent>;

  const mockTree: DanhMucTree[] = [
    {
      id: 'dm-1',
      ten: 'Điện tử',
      slug: 'dien-tu',
      thuTu: 1,
      trangThai: true,
      soLuongSanPham: 10,
      children: [
        {
          id: 'dm-2',
          ten: 'Laptop',
          slug: 'laptop',
          parentId: 'dm-1',
          thuTu: 1,
          trangThai: true,
          soLuongSanPham: 4,
          children: []
        }
      ]
    }
  ];

  beforeEach(async () => {
    const duLieuMock = {
      getCayDanhMuc: vi.fn(() => of(mockTree)),
      taoDanhMuc: vi.fn(() => of(mockTree[0])),
      capNhatDanhMuc: vi.fn(() => of(mockTree[0])),
      xoaDanhMuc: vi.fn(() => of(void 0))
    };
    const messageMock = {
      success: vi.fn(),
      warning: vi.fn(),
      error: vi.fn()
    };

    await TestBed.configureTestingModule({
      imports: [AdminDanhMucComponent],
      providers: [
        provideNoopAnimations(),
        provideNzIconsTesting(),
        { provide: DuLieuService, useValue: duLieuMock },
        { provide: NzMessageService, useValue: messageMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(AdminDanhMucComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('nên khởi tạo AdminDanhMucComponent và làm phẳng cây danh mục thành công', () => {
    expect(component).toBeTruthy();
    expect(component.danhSachBang().length).toBe(2);
    expect(component.danhSachBang()[0].laCap1).toBe(true);
    expect(component.danhSachBang()[1].laCap1).toBe(false);
  });
});
