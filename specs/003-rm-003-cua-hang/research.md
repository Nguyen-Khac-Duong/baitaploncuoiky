# Phase 0 Research: RM-003 — Cửa hàng & Danh mục sản phẩm

## 1. Hiện trạng & Kiến trúc Catalog Đa Gian Hàng
- **Backend**: `SanPhamAppService` trả về `SanPhamDto` đã gắn sẵn `CuaHangId`, `TenCuaHang`, `DanhMucId`, `TenDanhMuc`. `CuaHangAppService` cung cấp tra cứu theo `slug` cho Storefront.
- **Frontend**: `CuaHangComponent` dùng Angular Signals (`computed`) để lọc theo danh mục và từ khóa ngay trên client với tốc độ phản hồi tức thì.

## 2. Quyết định Kỹ thuật
| Hạng mục | Giải pháp chọn | Lý do |
|---|---|---|
| **Storefront Shop** | Route `/shop/:slug` | URL thân thiện SEO, hiển thị rõ sản phẩm và thông tin riêng từng shop. |
| **Đánh giá sản phẩm** | Tích hợp `IDanhGiaAppService` trong `/san-pham/:id` | Hiển thị trung bình sao và nhận xét thật từ đơn mua thành công. |
