import { ComponentFixture, TestBed } from '@angular/core/testing';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { of } from 'rxjs';
import { provideNoopAnimations } from '@angular/platform-browser/animations';
import { provideNzIconsTesting } from 'ng-zorro-antd/icon/testing';
import { SanPhamComponent } from './san-pham.component';
import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { SanPham } from '../../shared/mo-hinh/du-lieu.model';

describe('SanPhamComponent', () => {
  let component: SanPhamComponent;
  let fixture: ComponentFixture<SanPhamComponent>;
  let duLieuServiceMock: {
    getDanhSachSanPham: ReturnType<typeof vi.fn>;
    getAdminAllSanPhams: ReturnType<typeof vi.fn>;
    getDanhSachCuaHang: ReturnType<typeof vi.fn>;
    khoiPhucSanPham: ReturnType<typeof vi.fn>;
    themSanPham: ReturnType<typeof vi.fn>;
    capNhatThongTinSanPham: ReturnType<typeof vi.fn>;
    xoaSanPham: ReturnType<typeof vi.fn>;
  };

  const mockSanPhamList: SanPham[] = [
    {
      id: 'sp-1',
      maSp: 'SP001',
      ten: 'iPhone 15 Pro',
      gia: 25000000,
      soLuongTon: 10,
      danhMuc: 'Điện thoại',
      ngayTao: '2026-01-01'
    }
  ];

  beforeEach(async () => {
    duLieuServiceMock = {
      getDanhSachSanPham: vi.fn(() => of(mockSanPhamList)),
      getAdminAllSanPhams: vi.fn(() => of(mockSanPhamList)),
      getDanhSachCuaHang: vi.fn(() => of({ items: [], totalCount: 0 })),
      khoiPhucSanPham: vi.fn(() => of(mockSanPhamList[0])),
      themSanPham: vi.fn(() => of(mockSanPhamList[0])),
      capNhatThongTinSanPham: vi.fn(() => of(mockSanPhamList[0])),
      xoaSanPham: vi.fn(() => of(void 0))
    };

    await TestBed.configureTestingModule({
      imports: [SanPhamComponent],
      providers: [
        provideNoopAnimations(),
        provideNzIconsTesting(),
        { provide: DuLieuService, useValue: duLieuServiceMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(SanPhamComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('nên khởi tạo component và form thành công', () => {
    expect(component).toBeTruthy();
    expect(component.formSanPham).toBeDefined();
  });

  it('nên xác nhận gỡ/ẩn sản phẩm vi phạm', () => {
    const sp = mockSanPhamList[0];
    component.yeuCauXoa(sp);
    expect(component.hienModalXacNhanXoa).toBe(true);

    component.xacNhanXoa();
    expect(duLieuServiceMock.xoaSanPham).toHaveBeenCalledWith(sp.id);
    expect(component.hienModalXacNhanXoa).toBe(false);
  });

  it('nên gọi khoiPhucSanPham khi khôi phục sản phẩm đã gỡ', () => {
    const sp = { ...mockSanPhamList[0], isDeleted: true };
    component.khoiPhucSanPham(sp);
    expect(duLieuServiceMock.khoiPhucSanPham).toHaveBeenCalledWith(sp.id);
  });
});
