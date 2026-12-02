# Quickstart & Verification: RM-003 — Cửa hàng & Danh mục sản phẩm

## 1. Khởi chạy
- Backend: `https://localhost:44351`
- Frontend: `http://localhost:4200/cua-hang`

## 2. Kịch bản Kiểm thử
1. **Lọc & Tìm kiếm**: Vào `/cua-hang`, chọn danh mục hoặc gõ từ khóa -> Danh sách sản phẩm cập nhật ngay theo điều kiện lọc.
2. **Storefront Shop**: Bấm vào tên shop trên thẻ sản phẩm -> Điều hướng sang `/shop/:slug`, chỉ hiển thị sản phẩm của shop đó.
3. **Chi tiết & Đánh giá**: Bấm vào 1 sản phẩm -> Vào `/san-pham/:id`, kiểm tra tồn kho, thêm vào giỏ hàng và xem tab Đánh giá 1-5★.
