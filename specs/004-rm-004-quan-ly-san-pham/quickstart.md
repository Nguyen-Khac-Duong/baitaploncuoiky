# Quickstart & Verification: RM-004 — Quản lý Sản phẩm Admin

## 1. Truy cập
- Đăng nhập tài khoản Admin -> `http://localhost:4200/admin/san-pham`.

## 2. Kịch bản Kiểm thử
1. **Thêm mới sản phẩm**: Bấm "Thêm sản phẩm", nhập giá `<= 0` -> Form báo lỗi validation; nhập hợp lệ và chọn Shop + Danh mục -> Lưu thành công.
2. **Sửa tồn kho**: Sửa số lượng tồn kho sản phẩm -> Kiểm tra ngoài `/cua-hang` cập nhật đúng.
3. **Soft Delete**: Xóa 1 sản phẩm -> Biến mất khỏi danh sách nhưng đơn hàng cũ vẫn hiển thị tên sản phẩm bình thường.
