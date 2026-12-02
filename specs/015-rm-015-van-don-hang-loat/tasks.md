# Tasks: RM-015 — Vận Đơn J&T Express & Xử Lý Đơn Hàng Hàng Loạt

**Input**: `/specs/015-rm-015-van-don-hang-loat/` | **Status**: Completed | **Branch**: `015-rm-015-van-don-hang-loat`

---

## Phase 1: Backend Schema & Shipping Logic
- [x] T001 Thêm `DonViVanChuyen`, `MaVanDon`, `ThoiGianLayHang`, `NguoiXuLy` và `TrangThaiChoLayHang` vào `DonHang` + tạo EF Core Migration.
- [x] T002 Cập nhật `DonHangDto` và `MapToDto` trả về đầy đủ thông tin vận đơn.
- [x] T003 Cài đặt `TaoVanDonHangLoatAsync` sinh mã vận đơn J&T/GHN/VTP và chuyển sang `cho_lay_hang`.
- [x] T004 Cài đặt `XuLyWebhookVanChuyenAsync` xử lý `PICKED_UP`, `DELIVERED` (quyết toán Escrow) và `DELIVERY_FAILED` (hoàn kho + hoàn tiền KDpay).

## Phase 2: Frontend Bulk Actions & Print
- [x] T005 Cập nhật `SellerDonHangComponent`: thêm tab `Chờ lấy hàng`, checkbox chọn nhiều đơn, nút Tạo vận đơn hàng loạt & In phiếu hàng loạt.
- [x] T006 Thêm giao diện mô phỏng Shipper J&T quét mã vận đơn (Webhook Simulator) để test luồng tự động.
- [x] T007 Cập nhật `DonHangCuaToiComponent` hiển thị trạng thái `Chờ lấy hàng` và `Mã vận đơn` cho Buyer.
