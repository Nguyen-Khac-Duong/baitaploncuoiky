# Feature Specification: RM-009 — Ví Doanh Thu & Đối Soát Escrow Shop (Multi-vendor Escrow Wallet)

**Feature Branch**: `009-rm-009-vi-tien-escrow`  
**Updated**: 2026-11-26 (Refactored to Escrow Ledger & Unified KDpay Withdrawal)  
**Status**: Completed  
**Roadmap ID**: [RM-009](../../docs/roadmap.md#rm-009--ví-doanh-thu--đối-soát-escrow-shop-seller-wave-2)  
**Input**: Hệ thống quản lý dòng tiền doanh thu gian hàng, quỹ tạm giữ Escrow đơn hàng, đối soát Ledger và đồng bộ số dư khả dụng với Cổng Ví KDpay.

---

## User Scenarios & Testing

### User Story 1 - Tạm Giữ Tiền Bảo Chứng Đơn Hàng (Escrow) Độc Lập (Priority: P1)
Khi có đơn hàng mới phát sinh, tiền hàng được ghi nhận vào quỹ `SoDuTamGiu` (Escrow) của `ViCuaHang`. Quỹ `SoDuTamGiu` của Shop được tách biệt hoàn toàn với `SoDuDongBang` (tiền chờ duyệt rút) của Ví KDpay, đảm bảo không bao giờ bị ghi đè nhầm lẫn giữa tiền đơn hàng và tiền rút.

**Acceptance Scenarios**:
1. **Given** đơn hàng mới tạo cho Shop, **When** gọi `ViCuaHangManager.GhiNhanDonHangMoiAsync`, **Then** `ViCuaHang.SoDuTamGiu` tăng tương ứng và ghi 1 dòng `GiaoDichVi` (`CongTamGiu`).
2. **Given** đơn hàng bị hủy trước khi giao, **When** gọi `HuyDonTamGiuAsync`, **Then** `ViCuaHang.SoDuTamGiu` giảm tương ứng (`>= 0`) và ghi nhận `TruTamGiuHuyDon`.

### User Story 2 — Giải phóng tiền theo chứng từ RM-022
Giao thành công chuyển khoản dự kiến sang chờ đối soát. Chỉ giải phóng tạm giữ và ghi có khả dụng khi xác nhận thanh toán phiên thành công.

**Acceptance Scenarios**:
1. Đơn hoàn thành chưa thanh toán phiên không làm tăng khả dụng. Xác nhận phiên hợp lệ hai lần chỉ giải phóng tạm giữ và ghi có thực nhận một lần.

### User Story 3 - Đối Soát Ledger & Điều Hướng Rút Tiền Thống Nhất Qua Ví KDpay (Priority: P1)
Tại `/seller/vi-tien`, chủ shop theo dõi 4 chỉ số (`Số dư khả dụng`, `Tạm giữ Escrow`, `Đang chờ duyệt rút`, `Đã rút thành công`), cập nhật tài khoản ngân hàng mặc định và đối soát 2 bảng Ledger (`Lịch sử biến động` + `Lịch sử yêu cầu rút tiền`). Thao tác rút tiền được chuyển thẳng sang Cổng Ví KDpay (`/vi-kdpay?returnUrl=/seller/vi-tien`) thay vì mở modal rút tiền trùng lặp tại Seller Center.

**Acceptance Scenarios**:
1. **Given** chủ shop ở `/seller/vi-tien`, **When** bấm "Rút Tiền Qua Ví KDpay", **Then** trình duyệt chuyển sang `/vi-kdpay?returnUrl=%2Fseller%2Fvi-tien` để thực hiện rút tiền theo Cơ chế A (3 tầng bảo mật) mà vẫn có nút quay lại Kênh Người Bán.
2. **Given** chủ shop rút tiền thành công hoặc tạo lệnh `>= 50tr` trên `/vi-kdpay`, **When** quay lại `/seller/vi-tien`, **Then** số dư khả dụng, số tiền chờ duyệt và bảng Ledger hiển thị đồng bộ chính xác 100%.

---

## Requirements & Backend Integration
- **FR-001**: Thực thể Domain: `ViCuaHang`, `GiaoDichVi`, `YeuCauRutTien` kế thừa `FullAuditedAggregateRoot<Guid>`.
- **FR-002**: Tách sổ ví Shop và KDpay. Không sao chép số dư hoặc tiền tạm giữ từ ví này sang ví khác.
- **FR-003**: `ViCuaHangAppService.GetLichSuGiaoDichAsync` hợp nhất lịch sử `GiaoDichVi` và `GiaoDichKDpay` của chủ shop để đối soát minh bạch.
- **FR-004**: `SellerViTienComponent` sử dụng Angular 18 Signals, Reactive Forms (cho cập nhật ngân hàng) và loại bỏ modal rút tiền trùng lặp.

## Mở rộng KDExpress · Chưa nghiệm thu

Tách tiền dự kiến, tạm giữ, khả dụng và đã rút. Nhận lệnh ghi có từ phiên RM-022 khi thanh toán thành công, kiểm tra mã giao dịch duy nhất và xử lý đảo có tham chiếu.

[Mục 10](../../docs/kdexpress-checklist.md#k10) · [Mục 11](../../docs/kdexpress-checklist.md#k11) · [Các việc cần làm](tasks.md)

<!-- CURRENT-BASELINE-2026-12-31 -->
## Bản cập nhật đối chiếu mã nguồn ngày 31/12/2026

**RM-009 — Ví shop và escrow**

Theo dõi tiền tạm giữ, khả dụng, giao dịch, rút tiền, hoàn và bồi thường. Sau KDExpress chốt với sàn, owner lập bảng kê DRAFT và APPROVE; hệ thống sàn ghi PAY và ghi có ví shop trong giao dịch. Chống chi trùng.

Nguồn đối chiếu trong aspnet-core/src/testtttt88 hoặc Angular
Domain/ViCuaHangs; Domain/DonHangs/PhienDoiSoat.cs

Phần cập nhật này thay thế nội dung cũ mâu thuẫn về nghiệp vụ. Các kịch bản còn phù hợp phía trên được giữ lại. Trạng thái thực hiện cần đối chiếu code và kiểm thử, không suy ra nghiệm thu toàn hệ thống từ nhãn Completed hoặc Chưa nghiệm thu cũ. Quy tắc xuyên phân hệ và hướng chuyển Java nằm tại [README](../../README.md).
