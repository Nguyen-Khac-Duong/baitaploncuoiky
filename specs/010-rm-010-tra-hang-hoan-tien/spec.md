# Feature Specification: RM-010 — Yêu Cầu Trả Hàng & Hoàn Tiền (Return & Refund)

**Feature Branch**: `010-rm-010-tra-hang-hoan-tien`  
**Updated**: 2026-11-26 (Added 7-Day Return Window & KDpay Refund Integration)  
**Status**: Completed  
**Roadmap ID**: [RM-010](../../docs/roadmap.md#rm-010--yêu-cầu-trả-hàng--hoàn-tiền-don-hang-wave-2)  
**Input**: Quy trình khiếu nại trả hàng, kiểm tra thời hạn 7 ngày sau giao hàng, duyệt/từ chối và hoàn tiền tự động về Ví KDpay.

---

## User Scenarios & Testing

### User Story 1 - Khách Hàng Gửi Yêu Cầu Trả Hàng / Hoàn Tiền Trong 7 Ngày (Priority: P1)
Khách hàng từ `/don-hang-cua-toi` có thể gửi yêu cầu trả hàng/hoàn tiền khi đơn đang giao (`dang_giao`) hoặc đã hoàn thành (`hoan_thanh`) trong thời hạn **7 ngày** kể từ thời điểm hoàn thành giao hàng, kèm lý do, mô tả và hình ảnh minh họa.

**Acceptance Scenarios**:
1. **Given** đơn hàng ở trạng thái `dang_giao` hoặc `hoan_thanh` trong vòng 7 ngày, **When** Buyer gửi `YeuCauTraHangDto`, **Then** trạng thái chuyển `yeu_cau_tra_hang`, lưu lý do, ghi chú, hình ảnh và thông báo cho Seller.
2. **Given** đơn hàng đã `hoan_thanh` quá 7 ngày, **When** Buyer gọi `YeuCauTraHangAsync`, **Then** hệ thống ném `UserFriendlyException` từ chối vì quá thời hạn đổi trả.
3. **Given** khách cố gửi yêu cầu trả hàng cho đơn của người khác, **When** gọi API, **Then** hệ thống ném `UserFriendlyException` chặn truy cập trái phép.

### User Story 2 - Người Bán / Admin Tiếp Nhận, Duyệt Hoặc Từ Chối Trả Hàng (Priority: P1)
Người bán tại `/seller/don-hang` hoặc Admin tại `/admin/don-hang` xem bằng chứng và gọi `XuLyTraHangAsync`:
- **Chấp thuận (`DongY = true`):** Đơn chuyển `tra_hang`, hoàn lại tồn kho sản phẩm, đối soát trừ quỹ Shop (hoặc giảm Escrow nếu chưa quyết toán) và hoàn 100% tiền về `ViKDpay` của Buyer nếu đã thanh toán online.
- **Từ chối (`DongY = false`):** Đơn chuyển `tu_choi_tra_hang` kèm lý do phản hồi gửi thông báo cho Buyer.

**Acceptance Scenarios**:
1. **Given** đơn hàng đang ở trạng thái `yeu_cau_tra_hang` đã thanh toán bằng KDpay/VietQR, **When** Seller/Admin duyệt đồng ý trả hàng, **Then** tồn kho được hoàn lại (`TangSoLuongTon`) và `ViKDpayManager.HoanTienHuyDonAsync` hoàn tiền ngay vào Ví KDpay của Buyer.

---

## Requirements & Backend Integration
- **FR-001**: API ABP `IDonHangAppService.YeuCauTraHangAsync` (kiểm tra mốc 7 ngày `Clock.Now - (LastModificationTime ?? CreationTime) <= 7 ngày`) & `XuLyTraHangAsync`.
- **FR-002**: Tự động hoàn kho cho toàn bộ chi tiết đơn hàng (`SanPham.TangSoLuongTon`).
- **FR-003**: Tự động hoàn tiền về `ViKDpay` qua `ViKDpayManager.HoanTienHuyDonAsync` và đối soát `ViCuaHang`.
