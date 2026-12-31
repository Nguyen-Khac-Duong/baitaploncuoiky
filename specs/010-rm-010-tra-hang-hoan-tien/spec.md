# Feature Specification: RM-010 — Yêu Cầu Trả Hàng & Hoàn Tiền (Return & Refund)

**Feature Branch**: `010-rm-010-tra-hang-hoan-tien`  
**Updated**: 2026-11-26 (Added 7-Day Return Window & KDpay Refund Integration)  
**Status**: Completed  
**Roadmap ID**: [RM-010](../../docs/roadmap.md#rm-010--yêu-cầu-trả-hàng--hoàn-tiền-don-hang-wave-2)  
**Input**: Quy trình khiếu nại trả hàng, kiểm tra thời hạn 7 ngày sau giao hàng, duyệt/từ chối và hoàn tiền tự động về Ví KDpay.

---

## User Scenarios & Testing

### User Story 1 - Khách Hàng Gửi Yêu Cầu Trả Hàng / Hoàn Tiền Trong 7 Ngày (Priority: P1)
Khách có thể gửi yêu cầu trả hàng sau giao trong 7 ngày tính từ mốc giao thực tế. Từ chối trước khi nhận dùng quy trình chuyển hoàn qua kho.

**Acceptance Scenarios**:
1. Đơn đã giao trong hạn cho phép mở hồ sơ kèm lý do và bằng chứng. Đơn chưa giao dùng luồng chuyển hoàn.
2. **Given** đơn hàng đã `hoan_thanh` quá 7 ngày, **When** Buyer gọi `YeuCauTraHangAsync`, **Then** hệ thống ném `UserFriendlyException` từ chối vì quá thời hạn đổi trả.
3. **Given** khách cố gửi yêu cầu trả hàng cho đơn của người khác, **When** gọi API, **Then** hệ thống ném `UserFriendlyException` chặn truy cập trái phép.

### User Story 2 - Người Bán / Admin Tiếp Nhận, Duyệt Hoặc Từ Chối Trả Hàng (Priority: P1)
Người bán tại `/seller/don-hang` hoặc Admin tại `/admin/don-hang` xem bằng chứng và gọi `XuLyTraHangAsync`:
- **Chấp thuận** mở nhiệm vụ thu hồi. Sau xác nhận và kiểm định, chỉ cộng tồn hàng đủ điều kiện. Ghi hoàn tiền và điều chỉnh phần các bên đúng một lần.
- **Từ chối (`DongY = false`):** Đơn chuyển `tu_choi_tra_hang` kèm lý do phản hồi gửi thông báo cho Buyer.

**Acceptance Scenarios**:
1. Duyệt trả hàng chỉ mở hồ sơ. Khi có biên bản nhận và kiểm định, hoàn theo nguồn đã xác minh và ghi điều chỉnh đúng một lần. Nếu hàng hỏng, không cộng tồn bán được.

---

## Requirements & Backend Integration
- **FR-001**: API ABP `IDonHangAppService.YeuCauTraHangAsync` (kiểm tra mốc 7 ngày `Clock.Now - (LastModificationTime ?? CreationTime) <= 7 ngày`) & `XuLyTraHangAsync`.
- **FR-002**: Tự động hoàn kho cho toàn bộ chi tiết đơn hàng (`SanPham.TangSoLuongTon`).
- **FR-003**: Hoàn theo nguồn thanh toán đã xác minh, xử lý riêng COD đã thu. Điều chỉnh tạm giữ hoặc bút toán đã chốt theo RM-009, RM-014 và RM-022.

## Mở rộng KDExpress · Chưa nghiệm thu

Tách chuyển hoàn trước giao khỏi trả hàng sau giao. Hàng đi ngược qua RM-020. Kiểm định trước khi cộng tồn và xử lý hoàn tiền, phí, hoa hồng, ngân sách theo bên chịu trách nhiệm.

[Mục 08](../../docs/kdexpress-checklist.md#k08) · [Các việc cần làm](tasks.md)

<!-- CURRENT-BASELINE-2026-12-31 -->
## Bản cập nhật đối chiếu mã nguồn ngày 31/12/2026

**RM-010 — Trả hàng và hoàn tiền**

Buyer yêu cầu, shop xử lý, lấy hàng ngược, kho hoàn, trả shop, shop xác nhận. Hoàn theo phương thức gốc và chứng từ, chống hoàn hai lần. Theo dõi phí hoàn và bên chịu ở sàn.

Nguồn đối chiếu trong aspnet-core/src/testtttt88 hoặc Angular
Application/DonHangs/DonHangAppService.cs; Domain/DonHangs/KdExpressManager.cs

Phần cập nhật này thay thế nội dung cũ mâu thuẫn về nghiệp vụ. Các kịch bản còn phù hợp phía trên được giữ lại. Trạng thái thực hiện cần đối chiếu code và kiểm thử, không suy ra nghiệm thu toàn hệ thống từ nhãn Completed hoặc Chưa nghiệm thu cũ. Quy tắc xuyên phân hệ và hướng chuyển Java nằm tại [README](../../README.md).
