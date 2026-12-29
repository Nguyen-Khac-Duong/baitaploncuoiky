import { ComponentFixture, TestBed } from '@angular/core/testing';
import { signal } from '@angular/core';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { Observable, of } from 'rxjs';
import { Event, Router } from '@angular/router';
import { provideNoopAnimations } from '@angular/platform-browser/animations';
import { provideNzIconsTesting } from 'ng-zorro-antd/icon/testing';
import { HeaderComponent } from './header.component';
import { XacThucService } from '../../../he-thong/dich-vu/xac-thuc.service';
import { DuLieuService } from '../../../he-thong/dich-vu/du-lieu.service';
import { ThongBaoService } from '../../../he-thong/dich-vu/thong-bao.service';
import { NguoiDung } from '../../../shared/mo-hinh/du-lieu.model';

describe('HeaderComponent', () => {
  let component: HeaderComponent;
  let fixture: ComponentFixture<HeaderComponent>;
  let mockXacThucService: {
    currentUser: ReturnType<typeof signal<NguoiDung | null>>;
    dangXuat: ReturnType<typeof vi.fn>;
  };
  let mockRouter: {
    navigate: ReturnType<typeof vi.fn>;
    events: Observable<Event>;
    url: string;
  };
  let mockDuLieuService: { getDanhSachDonHang: ReturnType<typeof vi.fn> };

  beforeEach(async () => {
    mockXacThucService = {
      currentUser: signal<NguoiDung | null>(null),
      dangXuat: vi.fn()
    };
    mockRouter = {
      navigate: vi.fn(),
      url: '/tong-quan',
      events: of<Event>()
    };
    mockDuLieuService = {
      getDanhSachDonHang: vi.fn().mockReturnValue(of([
        { id: '1', maDon: 'DH01', tenKhachHang: 'An', soDienThoai: '0901', diaChi: 'HN', tongTien: 100000, trangThai: 'cho_xu_ly', ngayTao: '2026-08-24', chiTiet: [] }
      ]))
    };

    await TestBed.configureTestingModule({
      imports: [HeaderComponent],
      providers: [
        provideNoopAnimations(),
        provideNzIconsTesting(),
        { provide: XacThucService, useValue: mockXacThucService },
        { provide: Router, useValue: mockRouter },
        { provide: DuLieuService, useValue: mockDuLieuService },
        { provide: ThongBaoService, useValue: { thongTin: vi.fn() } }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(HeaderComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('nên khởi tạo HeaderComponent thành công', () => {
    expect(component).toBeTruthy();
  });

  it('nên đếm đúng số lượng thông báo chưa đọc', () => {
    expect(component.soThongBaoChuaDoc).toBeGreaterThan(0);
  });

  it('nên đánh dấu tất cả thông báo là đã đọc', () => {
    component.danhDauDaDocTatCa();
    expect(component.soThongBaoChuaDoc).toBe(0);
  });

  it('nên emit sự kiện toggleSidebar khi click nút toggle', () => {
    const spyEmit = vi.spyOn(component.toggleSidebar, 'emit');
    const btnToggle = fixture.nativeElement.querySelector('.btn-toggle-sidebar') as HTMLButtonElement;
    btnToggle.click();
    expect(spyEmit).toHaveBeenCalled();
  });

  it('nên gọi chuyenDoiGiaoDien khi click nút đổi theme', () => {
    const spyTheme = vi.spyOn(component.giaoDienService, 'chuyenDoiGiaoDien');
    const btnTheme = fixture.nativeElement.querySelector('.btn-theme') as HTMLButtonElement;
    btnTheme.click();
    expect(spyTheme).toHaveBeenCalled();
  });

  it('nên gọi đăng xuất và chuyển về trang đăng nhập', () => {
    component.dangXuat();
    expect(mockXacThucService.dangXuat).toHaveBeenCalled();
    expect(mockRouter.navigate).toHaveBeenCalledWith(['/dang-nhap']);
  });
});
