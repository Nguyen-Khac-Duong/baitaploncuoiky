import { TestBed } from '@angular/core/testing';
import { describe, it, expect, beforeEach, afterEach, vi } from 'vitest';
import { ThongBaoService } from './thong-bao.service';

describe('ThongBaoService', () => {
  let service: ThongBaoService;

  beforeEach(() => {
    vi.useFakeTimers();
    TestBed.configureTestingModule({
      providers: [ThongBaoService]
    });
    service = TestBed.inject(ThongBaoService);
  });

  afterEach(() => {
    vi.useRealTimers();
  });

  it('nên thêm đầy đủ 4 loại thông báo toast (success, error, warning, info)', () => {
    service.thanhCong('Lưu thành công');
    service.thatBai('Có lỗi xảy ra');
    service.canhBao('Sắp hết hàng');
    service.thongTin('Cập nhật mới');

    const list = service.danhSachToast();
    expect(list.length).toBe(4);
    expect(list.map(x => x.loai)).toEqual(['success', 'error', 'warning', 'info']);
  });

  it('nên cho phép đóng thủ công và tự động ẩn toast sau thời gian hiển thị', () => {
    service.hienThi('info', 'Tạm thời', 'Thông báo', 2000);
    expect(service.danhSachToast().length).toBe(1);

    const id = service.danhSachToast()[0].id;
    vi.advanceTimersByTime(2000);
    expect(service.danhSachToast().length).toBe(0);

    service.hienThi('warning', 'Đóng ngay', 'Cảnh báo', 0);
    expect(service.danhSachToast().length).toBe(1);
    const persistentId = service.danhSachToast()[0].id;
    expect(persistentId).not.toBe(id);

    service.dongToast(persistentId);
    expect(service.danhSachToast().length).toBe(0);
  });
});
