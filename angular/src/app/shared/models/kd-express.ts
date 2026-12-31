export interface LogisticsState {
  duocXemTaiChinhShop?: boolean;
  lyDoLayThatBai?: string;
  trachNhiem?: number;
  giaTriDangGiu?: number;
  trangThaiHoanTien?: string;
  coAnhLay?: boolean;
  coAnhGiao?: boolean;
  nganHangHoan?: string;
  diaChiNhanHoan?: string;
  phiHoan?: number;
  benChiuPhiHoan?: string;
  boiThuong?: number;
  ngoaiLeKho?: string;
  duKienGiao?: string;
  nhapKhoLuc?: string;
  tienThua?: number;
  dangThuHoi?: boolean;
  changVanChuyen?: string;
  thoiGianGiao?: string;
  khachDaNhan?: boolean;
  phieuCod?: string;
  phienDoiSoat?: string;
  tinhTrangDoiSoat?: string;
  codDaNhan?: number;
  taiTroSan?: number;
  taiTroExpress?: number;
  daQuyetToan?: boolean;
  daChotVanChuyen?: boolean;
}

export const stages: Record<string, string> = {
  IN_WAIT: 'Chờ bưu cục xác nhận nhập kho', RETURN_IN_WAIT: 'Chờ xác nhận nhập kho hoàn',
  OUT_WAIT: 'Chờ COD giao nhận kiện', RETURN_OUT_WAIT: 'Chờ COD lấy nhận kiện hoàn',
  READY: 'Chờ lấy hàng', PICKED: 'Đã lấy, chờ nhập kho', WAREHOUSE: 'Tại bưu cục',
  OUT: 'Đang giao', DELIVERED: 'Đã giao', RETRY: 'Chờ nhập kho giao lại',
  RETURN: 'Chờ nhập kho hoàn', RETURN_STOCK: 'Tại kho hoàn',
  LOST: 'Đã xác nhận thất lạc', REVERSE_READY: 'Chờ lấy hàng từ khách', RETURN_OUT: 'Đang trả shop', RETURN_WAIT: 'Chờ shop nhận', RETURNED: 'Shop đã nhận lại'
};

export interface CuocKien {
  cuaHangId: string;
  tenShop: string;
  vung: string;
  gram: number;
  phi: number;
  phienBan: number;
  uocTinh: boolean;
  coBan: number;
  vuotCan: number;
  congKenh: number;
  giaoNhanh: number;
}

export interface BangCuoc {
  phienBan: number;
  noiThanh: number;
  noiTinh: number;
  lienTinh: number;
  vungXa: number;
  buoc500G: number;
  giaoNhanh: number;
  congKenh: number;
  gioiHanGiao: number;
  phiHoan: number;
  khuVucXa: string;
}

export interface KichThuoc {
  gram?: number;
  daiCm?: number;
  rongCm?: number;
  caoCm?: number;
}

export interface ButToan {
  cuaHangId?: string;
  tenShop?: string;
  thuBoiThuong?: number;
  id: string;
  creationTime: string;
  donHangId: string;
  shipperId?: string;
  maDon: string;
  loai: string;
  chungTu: string;
  noShipper: number;
  quyCod: number;
  chuyenSan?: number;
  traTruoc: number;
  tienShop: number;
  hoaHong: number;
  taiTro: number;
  cuoc: number;
}

