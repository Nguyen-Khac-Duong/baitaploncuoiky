# Phase 0 Research: RM-006 — Quản lý Đơn hàng & Đơn hàng của tôi

## 1. Kiểm soát Vòng đời & Chống Lỗi Nghiệp vụ
- **Chống hủy ngang khi đang giao**: Buyer chỉ được tự hủy khi đơn ở `cho_xu_ly`; khi `dang_giao` shipper đã nhận hàng đi giao nên nút hủy bị ẩn trên UI và bị chặn ở `HuyDonHangAsync`.
- **Chống quyết toán trùng (Idempotency)**: Entity `DonHang` có cờ `DaQuyetToan` (`DanhDauDaQuyetToan()`) để đảm bảo mỗi đơn chỉ giải phóng Escrow sang Ví khả dụng đúng 1 lần.

## 2. Quyết định Kỹ thuật
| Hạng mục | Giải pháp chọn | Lý do |
|---|---|---|
| **Hoàn tiền hủy đơn** | Tự động hoàn về `ViKDpay` qua `HoanTienHuyDonAsync` | Người mua nhận lại 100% tiền thực trả ngay lập tức. |
| **Phân quyền truy cập đơn** | Kiểm tra `isBuyerOwner`, `isStoreOwner`, `hasAdminPermission` | Ngăn chặn sửa/hủy chéo đơn giữa các người dùng hoặc shop khác. |
