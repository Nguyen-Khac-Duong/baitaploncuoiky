# Data Model: RM-008 — Kênh Người Bán & Quản lý Gian hàng

## 1. Entities & Data Contracts
- `CuaHang` (`AppCuaHangs`): `Id`, `Ten`, `Slug`, `MoTa`, `DiaChi`, `SoDienThoai`, `Email`, `PhanTramHoaHong`, `ChuSoHuuId`, `TrangThai`, `TenNganHang`, `SoTaiKhoanNganHang`, `TenChuTaiKhoan`.
- `Voucher` (`AppVouchers`): `Id`, `MaVoucher`, `CuaHangId`, `LoaiGiamGia`, `GiaTriGiam`, `DonToiThieu`, `SoLuong`, `NgayBatDau`, `NgayKetThuc`, `DangHoatDong`.

## 2. API Endpoints
- `POST /api/app/cua-hang/dang-ky-mo-shop`
- `GET /api/app/cua-hang/my-shop`
- `PUT /api/app/cua-hang/my-shop`
- `GET/POST/PUT/DELETE /api/app/san-pham` (lọc theo shop hiện tại)
- `GET/POST/PUT /api/app/voucher`
