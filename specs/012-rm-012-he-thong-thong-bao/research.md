# Phase 0 Research: RM-012 — Hệ Thống Thông Báo Đa Kênh Buyer & Seller

## 1. Phân tích Vấn đề Đa Vai Trò
- Một tài khoản có thể vừa là Khách mua hàng, vừa là Chủ gian hàng. Nếu chỉ lọc theo `NguoiDungId`, thông báo đơn hàng mua và đơn hàng bán sẽ bị trộn lẫn.
- Giải pháp: Thêm cột `DoiTuong` (`buyer` / `seller`) để phân tách hoàn toàn 2 luồng thông báo.

## 2. Quyết định Kỹ thuật
| Hạng mục | Giải pháp chọn | Lý do |
|---|---|---|
| **Phân lập kênh** | Tham số `doiTuong` trên API & Entity | Rạch ròi 100% giữa giao diện Sàn và Kênh Người Bán. |
| **Điều hướng nhanh** | Trường `DuongDan` trên mỗi `ThongBao` | Bấm vào thông báo nhảy thẳng tới đúng đơn hàng/ví tiền liên quan. |
