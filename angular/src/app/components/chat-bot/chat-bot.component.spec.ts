import { ComponentFixture, TestBed } from '@angular/core/testing';
import { signal } from '@angular/core';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { provideRouter } from '@angular/router';
import { ChatBotComponent } from './chat-bot.component';
import { GeminiService } from '../../services/gemini.service';
import { DuLieuService } from '../../he-thong/dich-vu/du-lieu.service';
import { ThongBaoService } from '../../he-thong/dich-vu/thong-bao.service';
import { SanPham } from '../../shared/mo-hinh/du-lieu.model';

describe('ChatBotComponent', () => {
  let component: ChatBotComponent;
  let fixture: ComponentFixture<ChatBotComponent>;

  const mockProduct: SanPham = {
    id: 'sp-1',
    maSp: 'SP01',
    ten: 'Áo khoác gió',
    gia: 399000,
    soLuongTon: 5,
    danhMuc: 'Thời trang',
    ngayTao: '2026-12-01'
  };

  const geminiMock = {
    apiKey: signal(''),
    getApiKey: vi.fn(() => ''),
    setApiKey: vi.fn(),
    chatWithGemini: vi.fn(async () => ({
      text: 'Dạ em gợi ý mẫu áo khoác gió này ạ!',
      sanPhamGoiY: [mockProduct]
    }))
  };

  const duLieuMock = {
    sanPhamListSignal: signal<SanPham[]>([mockProduct]),
    laSanPhamCuaShopToi: vi.fn(() => false),
    themVaoGioHang: vi.fn(() => true)
  };

  const thongBaoMock = {
    thanhCong: vi.fn(),
    canhBao: vi.fn(),
    thatBai: vi.fn()
  };

  beforeEach(async () => {
    vi.clearAllMocks();

    await TestBed.configureTestingModule({
      imports: [ChatBotComponent],
      providers: [
        provideRouter([]),
        { provide: GeminiService, useValue: geminiMock },
        { provide: DuLieuService, useValue: duLieuMock },
        { provide: ThongBaoService, useValue: thongBaoMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(ChatBotComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('nên khởi tạo ChatBotComponent và gửi tin nhắn tới GeminiService', async () => {
    expect(component).toBeTruthy();
    component.inputMessage.set('Tư vấn áo khoác');
    await component.sendMessage();

    expect(geminiMock.chatWithGemini).toHaveBeenCalled();
    expect(component.messages().some(m => m.role === 'model' && m.text.includes('áo khoác gió'))).toBe(true);
  });

  it('nên thêm sản phẩm gợi ý vào giỏ hàng', () => {
    component.themVaoGioHang(mockProduct);
    expect(duLieuMock.themVaoGioHang).toHaveBeenCalledWith(mockProduct, 1);
    expect(thongBaoMock.thanhCong).toHaveBeenCalled();
  });
});
