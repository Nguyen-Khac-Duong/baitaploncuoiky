# Data Model: RM-009 — Ví Doanh Thu & Đối Soát Escrow Shop

## 1. Entities & Data Contracts
- `ViCuaHang` (`AppViCuaHangs`): `Id`, `CuaHangId`, `SoDuKhaDung`, `SoDuTamGiu` (Escrow đơn hàng), `TongTienDaRut`, `TongDoanhThu`.
- `GiaoDichVi` (`AppGiaoDichVis`): `Id`, `ViCuaHangId`, `CuaHangId`, `LoaiGiaoDich` (`CongTamGiu` | `QuyetToan` | `TruTamGiuHuyDon` | `RutTien` | `XacNhanRutTien`), `SoTien`, `SoDuSauGiaoDich`, `MoTa`, `MaDonHangLienQuan`.
- `YeuCauRutTien` (`AppYeuCauRutTiens`): `Id`, `CuaHangId`, `SoTien`, `TenNganHang`, `SoTaiKhoan`, `TenChuTaiKhoan`, `TrangThai` (`ChoDuyet` | `DaChuyenTien` | `TuChoi`), `GhiChu`, `LyDoTuChoi`, `NgayXuLy`.

## 2. Quy tắc Đồng bộ Ví KDpay
- `ViCuaHang.SoDuKhaDung` và `TongTienDaRut` đồng bộ 2 chiều với `ViKDpay` của chủ shop.
- `ViCuaHang.SoDuTamGiu` (Escrow đơn hàng) tách biệt hoàn toàn, không ghi đè vào `ViKDpay.SoDuDongBang`.
