import { ComponentFixture, TestBed } from '@angular/core/testing';
import { signal } from '@angular/core';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { provideNoopAnimations } from '@angular/platform-browser/animations';
import { provideNzIconsTesting } from 'ng-zorro-antd/icon/testing';
import { KhungKhachHangComponent } from './khung-khach-hang.component';
import { XacThucService } from '../../he-thong/dich-vu/xac-thuc.service';
import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { GiaoDienService } from '../../he-thong/dich-vu/giao-dien.service';
import { ThongBaoService } from '../../he-thong/dich-vu/thong-bao.service';
import { GeminiService } from '../../services/gemini.service';
import { CuaHang, NguoiDung, SanPham, ViKDpay } from '../../shared/mo-hinh/du-lieu.model';

describe('KhungKhachHangComponent', () => {
  let component: KhungKhachHangComponent;
  let fixture: ComponentFixture<KhungKhachHangComponent>;

  const mockUser: NguoiDung = {
    id: 'user-1',
    tenDangNhap: 'khachhang',
    hoTen: 'Nguyễn Khách',
    email: 'khach@test.com',
    vaiTro: 'khach_hang'
  };

  const xacThucMock = {
    currentUser: signal<NguoiDung | null>(mockUser),
    laAdmin: vi.fn(() => false),
    dangXuat: vi.fn()
  };

  const duLieuMock = {
    getViKDpay: vi.fn(() => of(null)),
    getDanhSachThongBao: vi.fn(() => of([])),
    danhDauThongBaoDaDoc: vi.fn(() => of(void 0)),
    danhDauTatCaThongBaoDaDoc: vi.fn(() => of(void 0)),
    xoaThongBao: vi.fn(() => of(void 0)),
    xoaTatCaThongBao: vi.fn(() => of(void 0)),
    tongSoLuongGioHang: signal(2),
    viKDpaySignal: signal<ViKDpay | null>(null),
    myStoreSignal: signal<CuaHang | null>(null),
    sanPhamListSignal: signal<SanPham[]>([]),
    laSanPhamCuaShopToi: vi.fn(() => false),
    themVaoGioHang: vi.fn(() => true)
  };

  const giaoDienMock = {
    cheDoToi: signal(false),
    chuyenDoiGiaoDien: vi.fn()
  };

  const thongBaoMock = {
    thanhCong: vi.fn(),
    canhBao: vi.fn(),
    thatBai: vi.fn(),
    thongTin: vi.fn()
  };

  const geminiMock = {
    apiKey: signal(''),
    getApiKey: vi.fn(() => ''),
    setApiKey: vi.fn(),
    chatWithGemini: vi.fn(async () => ({ text: 'Xin chào' }))
  };

  beforeEach(async () => {
    vi.clearAllMocks();
    xacThucMock.laAdmin.mockReturnValue(false);

    await TestBed.configureTestingModule({
      imports: [KhungKhachHangComponent],
      providers: [
        provideRouter([]),
        provideNoopAnimations(),
        provideNzIconsTesting(),
        { provide: XacThucService, useValue: xacThucMock },
        { provide: DuLieuService, useValue: duLieuMock },
        { provide: GiaoDienService, useValue: giaoDienMock },
        { provide: ThongBaoService, useValue: thongBaoMock },
        { provide: GeminiService, useValue: geminiMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(KhungKhachHangComponent);
    component = fixture.componentInstance;
  });

  it('nên khởi tạo KhungKhachHangComponent và nạp thông báo người mua', () => {
    fixture.detectChanges();
    expect(component).toBeTruthy();
    expect(duLieuMock.getDanhSachThongBao).toHaveBeenCalledWith('buyer');
    expect(duLieuMock.getViKDpay).toHaveBeenCalled();
  });

  it('nên hiển thị banner Giám sát Admin khi Admin truy cập trang sàn và trả đúng icon loại thông báo', () => {
    xacThucMock.laAdmin.mockReturnValue(true);
    fixture.detectChanges();

    const html = fixture.nativeElement as HTMLElement;
    expect(html.textContent).toContain('Chế độ Giám Sát');
    expect(component.layIconLoai('don_hang')).toBe('shopping-cart');
    expect(component.layIconLoai('hoan_tien')).toBe('rollback');
    expect(component.layIconLoai('vi_tien')).toBe('wallet');
  });
});
