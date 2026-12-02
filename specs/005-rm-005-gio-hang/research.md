# Phase 0 Research: RM-005 — Giỏ hàng, Voucher & Đặt hàng Split Order

## 1. Phân tích Nghiệp vụ Split Order
- Một giỏ hàng có thể chứa sản phẩm từ nhiều `CuaHangId` khác nhau.
- Khi đặt hàng, tạo 1 `DonHangTong` để Buyer thanh toán 1 lần, đồng thời tách thành `N` bản ghi `DonHang` con tương ứng `N` gian hàng để từng Shop xử lý giao hàng và nhận tiền độc lập.

## 2. Quyết định Kỹ thuật
| Hạng mục | Giải pháp chọn | Lý do |
|---|---|---|
| **Chống tự mua (Self-Purchase)** | Kiểm tra `ChuSoHuuId == CurrentUser.Id` ở Backend | Ngăn chủ shop tự mua hàng của mình để cày doanh thu ảo hoặc rửa tiền. |
| **Voucher 2 tầng** | Tách `MaVoucherShop` & `MaVoucherSan` | Cho phép người mua dùng đồng thời mã giảm giá của Shop và mã của Sàn. |
| **Thanh toán KDpay** | Kiểm tra `DaKichHoat` & trừ `SoDuKhaDung` | Bảo đảm an toàn dòng tiền trước khi phát sinh đơn hàng. |
