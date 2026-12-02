# Phase 0 Research: RM-015 — Vận Đơn J&T Express & Xử Lý Đơn Hàng Hàng Loạt

## 1. Quy trình Phối hợp Sàn - Shop - J&T
- Shop không thao tác trên app ngoài của J&T; toàn bộ thao tác tạo vận đơn và in phiếu diễn ra trên `/seller/don-hang`.
- Trạng thái `cho_lay_hang` giúp phân tách rõ: Shop đã đóng gói xong chờ shipper tới lấy vs Shipper đã lấy hàng đi giao (`dang_giao`).

## 2. Quyết định Kỹ thuật
| Hạng mục | Giải pháp chọn | Lý do |
|---|---|---|
| **Tạo vận đơn hàng loạt** | `TaoVanDonHangLoatAsync(List<Guid>)` | Xử lý nhanh 50–100 đơn/lượt, sinh `MaVanDon` và gán `NguoiXuLy`. |
| **Webhook ĐVVC** | `XuLyWebhookVanChuyenAsync` + UI Simulator | Mô phỏng chính xác cơ chế J&T bắn trạng thái `PICKED_UP` / `DELIVERED` / `DELIVERY_FAILED` về Sàn. |
