# Data Model: RM-011 — Đánh Giá & Nhận Xét Sản Phẩm

## 1. Entities & Data Contracts
- `DanhGiaSanPham` (`AppDanhGiaSanPhams`): `Id`, `SanPhamId`, `DonHangId`, `NguoiDungId`, `TenNguoiDanhGia`, `SoSao` (1-5), `NoiDung`, `HinhAnh`, `DonHangCoHoanTra`, `PhanHoiCuaShop`, `NgayPhanHoi`.
- `TaoDanhGiaDto`: `{ sanPhamId: Guid; donHangId: Guid; soSao: int; noiDung: string; hinhAnh?: string }`.

## 2. API Endpoints (`IDanhGiaAppService`)
- `POST /api/app/danh-gia/tao-danh-gia`
- `GET /api/app/danh-gia/theo-san-pham/{sanPhamId}`
- `GET /api/app/danh-gia/theo-shop`
- `POST /api/app/danh-gia/{id}/shop-phan-hoi`
