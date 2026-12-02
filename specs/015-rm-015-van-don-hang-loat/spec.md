# Feature Specification: RM-015 — Vận Đơn J&T Express & Xử Lý Đơn Hàng Hàng Loạt

**Feature Branch**: `015-rm-015-van-don-hang-loat`  
**Updated**: 2026-11-27 (BA Draft — Chờ duyệt)  
**Status**: Pending Approval  
**Roadmap ID**: [RM-015](../../docs/roadmap.md#rm-015--vận-đơn-jt--xử-lý-đơn-hàng-loạt-don-hang-wave-3)  
**Input**: Quy trình phối hợp giữa Kênh Người Bán (`/seller/don-hang`), Sàn TMĐT và Đơn vị vận chuyển (J&T Express / GHN / GHTK) cho phép xử lý 1.000 đơn/ngày bằng duyệt hàng loạt, sinh mã vận đơn, in phiếu hàng loạt và đồng bộ trạng thái qua Webhook ĐVVC.

---

## User Scenarios & Testing

### User Story 1 - Duyệt & Tạo Vận Đơn J&T Hàng Loạt (`/seller/don-hang`) (Priority: P1)
Khi shop có nhiều đơn `Chờ xác nhận (cho_xu_ly)`, Chủ shop hoặc Nhân viên Shop (`Staff`) có thể tick chọn nhiều đơn cùng lúc (hoặc chọn tất cả trên trang) $\rightarrow$ chọn Đơn vị vận chuyển (`J&T Express`, `GHN`, `Viettel Post`) $\rightarrow$ bấm **"Xác nhận & Tạo vận đơn hàng loạt"**.
- Hệ thống sinh **Mã vận đơn (`MaVanDon`)** duy nhất cho từng đơn (VD: `JT261127XXXXXX`).
- Đơn chuyển sang trạng thái trung gian **`Chờ lấy hàng (cho_lay_hang)`** (chưa chuyển thẳng `dang_giao`, vì shipper chưa quét lấy hàng khỏi kho).
- Ghi nhận `NguoiXuLyId` / `TenNguoiXuLy` để truy vết nhân viên thao tác.

**Acceptance Scenarios**:
1. **Given** shop có 10 đơn ở trạng thái `cho_xu_ly`, **When** nhân viên tick chọn 10 đơn và bấm "Tạo vận đơn J&T hàng loạt", **Then** cả 10 đơn đều được cấp `MaVanDon` bắt đầu bằng `JT...`, gán `DonViVanChuyen = "J&T Express"` và chuyển trạng thái `cho_lay_hang`.
2. **Given** trong danh sách chọn có đơn không ở trạng thái `cho_xu_ly`, **When** gọi API tạo vận đơn hàng loạt, **Then** hệ thống chỉ xử lý các đơn hợp lệ hoặc báo lỗi rõ ràng.

### User Story 2 - In Phiếu Giao Hàng Hàng Loạt Có Mã Vận Đơn (Priority: P1)
Nhân viên shop tick chọn nhiều đơn ở trạng thái `cho_lay_hang` $\rightarrow$ bấm **"In phiếu giao hàng hàng loạt"** để in ra hàng loạt tem vận đơn trên 1 trang in (mỗi đơn 1 khung tem riêng biệt `page-break-after: always`):
- Hiển thị Logo ĐVVC (`J&T Express`), **Mã vận đơn lớn + mã vạch/QR mô phỏng**, Tên/SĐT/Địa chỉ người nhận, danh sách sản phẩm cần nhặt kho, và **Tiền thu hộ COD** (`0 đ` nếu khách đã trả KDpay/VietQR, hoặc `TongTien` nếu COD).

**Acceptance Scenarios**:
1. **Given** nhân viên chọn 5 đơn `cho_lay_hang`, **When** bấm "In phiếu giao hàng hàng loạt", **Then** mở giao diện xem trước & in 5 phiếu tem vận đơn có đầy đủ `MaVanDon` và số tiền COD chính xác.

### User Story 3 - Đồng Bộ Trạng Thái Tự Động Từ Shipper / Webhook ĐVVC (Priority: P1)
Khi shipper J&T đến kho quét mã vận đơn hoặc giao hàng cho khách, J&T bắn tín hiệu Webhook về Endpoint của Sàn (`WebhookVanChuyenAsync`) để tự động chuyển trạng thái đơn hàng mà Shop không cần bấm tay:
- **`PICKED_UP` (Shipper đã lấy hàng):** Chuyển `cho_lay_hang` $\rightarrow$ `dang_giao` (kèm `ThoiGianLayHang` và thông báo Buyer).
- **`DELIVERED` (Giao thành công):** Chuyển `dang_giao` $\rightarrow$ `hoan_thanh`, tự động quyết toán Escrow sang Ví Shop (`DaQuyetToan = true`) và mời Buyer đánh giá.
- **`DELIVERY_FAILED` / `RETURNED` (Khách bom hàng / Hoàn về kho):** Chuyển về `da_huy` (hoặc trạng thái hoàn), hoàn tồn kho sản phẩm, trừ Escrow shop và hoàn tiền Ví KDpay nếu khách đã trả trước.

Để phục vụ demo/kiểm thử không cần API Key thật của J&T, cung cấp thêm **Bảng Mô Phỏng Shipper J&T** (dành cho Admin hoặc nút test nhanh theo `MaVanDon`) gọi thẳng endpoint Webhook này.

**Acceptance Scenarios**:
1. **Given** đơn hàng đang ở trạng thái `cho_lay_hang` với `MaVanDon = JT123456`, **When** J&T Webhook gửi sự kiện `PICKED_UP`, **Then** đơn tự động chuyển `dang_giao` và lưu thời gian lấy hàng.
2. **Given** đơn đang `dang_giao`, **When** J&T Webhook gửi sự kiện `DELIVERED`, **Then** đơn chuyển `hoan_thanh` và quyết toán tiền thực nhận vào Ví Khả Dụng của Shop.

---

## Requirements & Backend Integration
- **FR-001**: Bổ sung vào Entity `DonHang`: `DonViVanChuyen` (`string?`), `MaVanDon` (`string?`), `ThoiGianLayHang` (`DateTime?`), `NguoiXuLy` (`string?`), và hằng số trạng thái `TrangThaiChoLayHang = "cho_lay_hang"`.
- **FR-002**: `IDonHangAppService`: bổ sung `TaoVanDonHangLoatAsync(TaoVanDonHangLoatDto)` và `XuLyWebhookVanChuyenAsync(WebhookVanChuyenDto)`.
- **FR-003**: Frontend `SellerDonHangComponent`: thêm tab **`Chờ lấy hàng (cho_lay_hang)`**, checkbox chọn nhiều đơn, nút **Tạo vận đơn hàng loạt**, **In phiếu hàng loạt**, và **Cổng mô phỏng Webhook J&T** (ở Admin/Seller test).
- **FR-004**: Cập nhật Buyer `/don-hang-cua-toi`: hiển thị thêm bước `Chờ lấy hàng` và `Mã vận đơn J&T` để khách theo dõi hành trình; giữ nguyên quy tắc Buyer chỉ tự hủy được khi `cho_xu_ly` (đã tạo vận đơn `cho_lay_hang` hoặc `dang_giao` không được tự hủy ngang).
