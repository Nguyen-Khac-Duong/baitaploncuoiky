# Quickstart & Verification: RM-008 — Kênh Người Bán & Quản lý Gian hàng

## 1. Truy cập
- Đăng ký shop mới: `http://localhost:4200/seller/dang-ky`
- Quản lý sản phẩm shop: `http://localhost:4200/seller/san-pham`

## 2. Kịch bản Kiểm thử
1. **Mở gian hàng mới**: Đăng nhập tài khoản Buyer chưa có shop -> Vào `/seller/dang-ky` -> Điền thông tin -> Tự động mở shop, tạo `ViCuaHang` và liên kết `ViKDpay`.
2. **CRUD sản phẩm shop**: Vào `/seller/san-pham` thêm 1 sản phẩm -> Kiểm tra `/cua-hang` hiển thị sản phẩm kèm đúng tên shop.
3. **Tạo Voucher shop**: Vào `/seller/voucher` tạo mã giảm giá -> Áp dụng thử ở `/thanh-toan`.
