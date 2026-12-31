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
KDExpress xử lý các sự kiện từ nhân viên đúng nhiệm vụ, có mã sự kiện để chống lặp.
- **PICKED_UP** xác nhận COD lấy đang giữ kiện. Bắt buộc nhập và xuất kho trước khi giao.
- **DELIVERED** ghi giao thành công và nợ COD nếu có. Chờ phiên RM-022.
- **DELIVERY_FAILED** ghi thất bại và chuyển nhánh giao lại hoặc hoàn qua RM-020. Chưa trả tồn hoặc hoàn tiền tại bước này.

Mô phỏng bằng tài khoản KDExpress trong môi trường thử nghiệm. Shop không được tự phát sự kiện giao hàng.

**Acceptance Scenarios**:
1. Nhận sự kiện lấy hàng hợp lệ thì lưu giờ, người giữ và trạng thái chờ nhập kho.
2. Khi giao thành công chỉ cập nhật giao và nghĩa vụ thu. Số dư khả dụng giữ nguyên.

---

## Requirements & Backend Integration
- **FR-001**: Bổ sung vào Entity `DonHang`: `DonViVanChuyen` (`string?`), `MaVanDon` (`string?`), `ThoiGianLayHang` (`DateTime?`), `NguoiXuLy` (`string?`), và hằng số trạng thái `TrangThaiChoLayHang = "cho_lay_hang"`.
- **FR-002**: `IDonHangAppService`: bổ sung `TaoVanDonHangLoatAsync(TaoVanDonHangLoatDto)` và `XuLyWebhookVanChuyenAsync(WebhookVanChuyenDto)`.
- **FR-003**: Shop chọn nhiều đơn, tạo và in tem hàng loạt, xem danh sách chờ lấy. Chỉ nhân viên được phân công mới cập nhật giao nhận.
- **FR-004**: Khách xem mã vận đơn KDExpress, chặng thực và sự kiện công khai. Chỉ tự hủy khi chờ xử lý.

## Mở rộng KDExpress · Chưa nghiệm thu

Gom kiện theo shop, in tem, phân công COD lấy, quét mã và ghi lý do lấy thất bại. Sự kiện vận đơn phải kiểm tra chặng và nhân viên, hàng qua kho RM-020.

[Mục 05](../../docs/kdexpress-checklist.md#k05) · [Mục 07](../../docs/kdexpress-checklist.md#k07) · [Các việc cần làm](tasks.md)

<!-- CURRENT-BASELINE-2026-12-31 -->
## Bản cập nhật đối chiếu mã nguồn ngày 31/12/2026

**RM-015 — Vận đơn hàng loạt**

CSV dùng mã đơn; backend xác định tiền và đủ điều kiện. Cấp mã KDExpress, bỏ qua đơn hủy/chưa thanh toán/đã cấp, giữ dòng chưa xử lý để báo. Xuất CSV chỉ đơn đủ điều kiện, trả trước COD 0. Tem CODE128.

Nguồn đối chiếu trong aspnet-core/src/testtttt88 hoặc Angular
Application/DonHangs/DonHangAppService.cs; angular/src/app/van-chuyen

Phần cập nhật này thay thế nội dung cũ mâu thuẫn về nghiệp vụ. Các kịch bản còn phù hợp phía trên được giữ lại. Trạng thái thực hiện cần đối chiếu code và kiểm thử, không suy ra nghiệm thu toàn hệ thống từ nhãn Completed hoặc Chưa nghiệm thu cũ. Quy tắc xuyên phân hệ và hướng chuyển Java nằm tại [README](../../README.md).
