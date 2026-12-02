# Data Model: RM-013 — Quản Trị Hệ Thống Sàn (Admin)

## 1. Entities & Data Contracts
- `DanhMuc` (`AppDanhMucs`): `Id`, `Ten`, `MoTa`.
- `CuaHang` (`AppCuaHangs`): `TrangThai`, `PhanTramHoaHong`.
- `YeuCauRutTienDto` (hợp nhất cho Admin duyệt):
  - Từ `YeuCauRutTien` (Chủ shop `>= 50tr`): `CuaHangId`, `TenCuaHang`.
  - Từ `GiaoDichKDpay` (Buyer thuần `>= 50tr`): `CuaHangId = Guid.Empty`, `TenCuaHang = "Ví KDpay (KDPAY...)"`, `TrangThai = ChoDuyet`.

## 2. API Endpoints (`[Authorize]` + `adminGuard`)
- `GET/POST/PUT/DELETE /api/app/danh-muc`
- `GET /api/app/vi-cua-hang/admin-payout-requests`
- `POST /api/app/vi-cua-hang/{id}/xu-ly-rut-tien`
- `PUT /api/app/cua-hang/{id}/trang-thai` & `/hoa-hong`
