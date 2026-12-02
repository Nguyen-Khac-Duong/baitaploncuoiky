# Tasks: RM-017 — App Shipper ĐVVC (Mobile Simulator & Vận Hành Giao Nhận Độc Lập)

**Input**: `/specs/017-rm-017-app-shipper/` | **Status**: Completed | **Branch**: `017-rm-017-app-shipper`

---

## Phase 1: Backend Shipper Queries & Delivery Retry/Fail Logic
- [x] T001 Thêm `GhiChuVanChuyen` vào `DonHang` + tạo EF Core Migration `Added_ShippingNote_Shipper`.
- [x] T002 Cập nhật `DonHangDto` (`GhiChuVanChuyen`, `DiaChiShop`) và `GetShipperOrdersAsync` trong `DonHangAppService`.
- [x] T003 Bổ sung sự kiện `RETRY_DELIVERY` và lưu lý do vào `XuLyWebhookVanChuyenAsync`.

## Phase 2: Frontend Mobile App Shipper & Dọn dẹp Shop UI
- [x] T004 Sửa payload `WebhookVanChuyenInput` (`suKien`, `DELIVERY_FAILED`, `RETRY_DELIVERY`) & thêm `getShipperOrders()` trong `du-lieu.model.ts` / `du-lieu.service.ts`.
- [x] T005 Xây dựng `ShipperAppComponent` (`/shipper`) giao diện Mobile Simulator: màn hình đăng nhập giả lập (chọn tài xế J&T/GHN/VTP), 3 tab (`Chờ lấy`, `Đang giao`, `Lịch sử COD`), thanh quét/lọc mã vận đơn, modal Giao thành công (thu COD) & Giao thất bại (Hẹn lại / Hoàn hàng).
- [x] T006 Cập nhật `SellerDonHangComponent`: xóa các nút Webhook khỏi màn hình Shop, thêm nút `📥 Xuất File Gửi ĐVVC (CSV/Excel)` chuẩn import web J&T và nút mở nhanh App Shipper; cập nhật `DonHangCuaToiComponent` hiển thị ghi chú/thời gian lấy hàng.
