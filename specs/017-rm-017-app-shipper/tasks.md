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


## KDExpress · Phạm vi bổ sung

- [x] Giữ giao diện shipper và điều phối. Phân nhiệm vụ lấy, giao, trả shop. Quét, POD, giao lại và đối chiếu từng đơn theo người giữ. RM-020 ghi kho, RM-021 xác nhận tiền.
- [ ] Kiểm tra các ca nghiệm thu liên quan và cập nhật checklist chung. [Mục 05](../../docs/kdexpress-checklist.md#k05) · [Mục 06](../../docs/kdexpress-checklist.md#k06) · [Mục 07](../../docs/kdexpress-checklist.md#k07) · [Mục 09](../../docs/kdexpress-checklist.md#k09)

[Phạm vi kiểm thử và bằng chứng 31/12/2026](../../docs/kdexpress-checklist.md#kd3112).
