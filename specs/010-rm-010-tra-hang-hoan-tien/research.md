# Phase 0 Research: RM-010 — Yêu Cầu Trả Hàng & Hoàn Tiền

## 1. Quy tắc Đổi trả & Hoàn tiền
- **Giới hạn 7 ngày**: Ngăn việc lạm dụng trả hàng đối với đơn đã hoàn thành quá lâu (`TotalDays > 7` kể từ `LastModificationTime ?? CreationTime`).
- **Hoàn tiền về Ví KDpay**: Khi duyệt trả hàng cho đơn đã thanh toán online (`KDpay` hoặc `VietQR`), gọi `ViKDpayManager.HoanTienHuyDonAsync` để tiền về ngay số dư khả dụng của Buyer.

## 2. Quyết định Kỹ thuật
| Hạng mục | Giải pháp chọn | Lý do |
|---|---|---|
| **Hoàn kho** | Gọi `SanPham.TangSoLuongTon` khi duyệt đồng ý | Đảm bảo số lượng tồn kho thực tế khớp lại khi hàng được trả về. |
| **Thông báo 2 chiều** | Gửi `ThongBao` cho cả Buyer và Seller | Minh bạch tiến trình xử lý khiếu nại. |
