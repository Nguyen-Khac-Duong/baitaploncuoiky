import { TestBed } from '@angular/core/testing';
import { describe, it, expect, beforeEach } from 'vitest';
import { GeminiService } from './gemini.service';
import { SanPham } from '../shared/mo-hinh/du-lieu.model';

describe('GeminiService', () => {
  let service: GeminiService;

  const mockProducts: SanPham[] = [
    {
      id: '1',
      maSp: 'SP001',
      ten: 'MacBook Pro M3',
      gia: 42000000,
      soLuongTon: 5,
      danhMuc: 'Laptop',
      ngayTao: '2026-01-01'
    },
    {
      id: '2',
      maSp: 'SP002',
      ten: 'iPhone 15 Pro Max',
      gia: 32000000,
      soLuongTon: 8,
      danhMuc: 'Điện thoại',
      ngayTao: '2026-01-02'
    },
    {
      id: '3',
      maSp: 'SP003',
      ten: 'Chuột Logitech G Pro',
      gia: 2500000,
      soLuongTon: 12,
      danhMuc: 'Phụ kiện',
      ngayTao: '2026-01-03'
    }
  ];

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [GeminiService]
    });
    service = TestBed.inject(GeminiService);
  });

  it('nên lưu và đọc API Key từ localStorage an toàn', () => {
    service.setApiKey('  test-api-key-123  ');
    expect(service.getApiKey()).toBe('test-api-key-123');
    expect(localStorage.getItem('gemini_api_key')).toBe('test-api-key-123');

    service.setApiKey('   ');
    expect(service.getApiKey()).toBe('');
    expect(localStorage.getItem('gemini_api_key')).toBeNull();
  });

  it('nên gợi ý đúng sản phẩm theo từ khóa và bỏ qua câu chào hoặc mặt hàng ngoài hệ thống', () => {
    expect(service.trichXuatSanPhamLienQuan('xin chào', '', mockProducts)).toEqual([]);
    expect(service.trichXuatSanPhamLienQuan('shop có bán tivi không?', '', mockProducts)).toEqual([]);

    const laptops = service.trichXuatSanPhamLienQuan('tư vấn laptop cho mình', '', mockProducts);
    expect(laptops.length).toBe(1);
    expect(laptops[0].maSp).toBe('SP001');

    const general = service.trichXuatSanPhamLienQuan('xem sản phẩm hot', '', mockProducts);
    expect(general.length).toBe(3);
  });
});
