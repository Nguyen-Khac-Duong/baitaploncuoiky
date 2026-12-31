import { describe, expect, it } from 'vitest';
import { tongSo, trongKy } from './so-doi-soat.component';
import { ButToan } from './models/kd-express';

const base: ButToan = {
  id: 'a', creationTime: '2026-12-31T17:01:00Z', donHangId: '1', maDon: 'DH', loai: 'PAY',
  chungTu: 'DS', noShipper: 0, quyCod: -1030000, traTruoc: 0, tienShop: 950000,
  hoaHong: 50000, taiTro: 0, cuoc: 30000
};
describe('Sổ đối soát', () => {
  it('dùng giờ Việt Nam khi qua năm', () => {
    expect(trongKy(base.creationTime, '2026-12-31', 4)).toBe(false);
    expect(trongKy(base.creationTime, '2027-01-01', 10)).toBe(true);
    expect(trongKy(base.creationTime, '2027-01-18', 7)).toBe(true);
  });
  it('đảo tiền sau khi chi và tách doanh số đã chi khỏi tiền ròng', () => {
    const result = tongSo([base, { ...base, loai: 'REFUND', tienShop: -950000,
      hoaHong: -50000, cuoc: -30000, quyCod: 0 }]);
    expect(result).toMatchObject({ shop: 0, paid: 950000, freight: 0, commission: 0, cash: -1030000 });
  });
});
