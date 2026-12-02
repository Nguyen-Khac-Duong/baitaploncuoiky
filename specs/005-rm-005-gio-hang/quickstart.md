# Quickstart & Verification: RM-005 — Giỏ hàng, Voucher & Đặt hàng Split Order

## 1. Truy cập
- Giỏ hàng: `http://localhost:4200/gio-hang`
- Thanh toán: `http://localhost:4200/thanh-toan`

## 2. Kịch bản Kiểm thử
1. **Split Order đa shop**: Thêm 2 sản phẩm từ 2 shop khác nhau -> Đặt hàng -> Kiểm tra sinh 1 `DonHangTong` và 2 `DonHang` con, mỗi shop nhận thông báo và Escrow riêng.
2. **Thanh toán Ví KDpay**: Chọn Ví KDpay khi đã kích hoạt & đủ số dư -> Số dư bị trừ đúng số tiền thực trả, ghi `GiaoDichKDpay`.
3. **Chặn Admin & Self-purchase**: Chủ shop đặt mua sản phẩm của chính shop mình -> Hệ thống báo lỗi `UserFriendlyException`.
