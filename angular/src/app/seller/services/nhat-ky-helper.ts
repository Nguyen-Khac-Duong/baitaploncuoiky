export interface ThongTinHienThiVaiTroLog {
  nhan: string;
  mauTag: string;
  mauCham: string;
}

const ROLE_DISPLAY_MAP: Record<string, ThongTinHienThiVaiTroLog> = {
  ChuShop: { nhan: 'Chủ Shop', mauTag: 'purple', mauCham: '#7c3aed' },
  NhanVien: { nhan: 'Nhân viên', mauTag: 'blue', mauCham: '#2563eb' },
  Admin: { nhan: 'Quản trị sàn', mauTag: 'gold', mauCham: '#d97706' },
  KhachHang: { nhan: 'Khách hàng', mauTag: 'cyan', mauCham: '#0891b2' },
  Dvvc: { nhan: 'Bưu cục ĐVVC', mauTag: 'orange', mauCham: '#ea580c' },
  Shipper: { nhan: 'Shipper', mauTag: 'green', mauCham: '#16a34a' },
  HeThong: { nhan: 'Hệ thống', mauTag: 'default', mauCham: '#64748b' }
};

export function layThongTinVaiTroLog(vaiTro: string): ThongTinHienThiVaiTroLog {
  return ROLE_DISPLAY_MAP[vaiTro] || { nhan: vaiTro || 'Hệ thống', mauTag: 'default', mauCham: '#64748b' };
}
