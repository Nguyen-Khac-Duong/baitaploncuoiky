# Phase 0 Research: RM-011 — Đánh Giá & Nhận Xét Sản Phẩm

## 1. Xác thực Tính trung thực Đánh giá
- Mỗi đánh giá phải gắn với `DonHangId` hợp lệ của người mua (`NguoiDungId`).
- Nếu đơn hàng từng có hoàn trả, bật cờ `DonHangCoHoanTra` để hiển thị minh bạch trên trang chi tiết sản phẩm.

## 2. Quyết định Kỹ thuật
| Hạng mục | Giải pháp chọn | Lý do |
|---|---|---|
| **Cập nhật sao trung bình** | Tính lại trong `DanhGiaManager` khi thêm đánh giá | Đảm bảo số sao trung bình luôn chính xác khi hiển thị ngoài `/cua-hang` và `/san-pham/:id`. |
| **Thông báo phản hồi** | Bắn `ThongBao` cho Buyer khi Shop trả lời | Tăng tương tác và độ tin cậy giữa người mua và người bán. |
