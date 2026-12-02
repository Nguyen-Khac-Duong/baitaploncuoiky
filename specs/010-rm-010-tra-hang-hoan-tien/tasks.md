# Tasks: RM-010 — Yêu Cầu Trả Hàng & Hoàn Tiền

**Input**: `/specs/010-rm-010-tra-hang-hoan-tien/` | **Status**: Completed | **Branch**: `010-rm-010-tra-hang-hoan-tien`

---

## Phase 1: Backend Return & Refund Rules
- [x] T001 Cài đặt `YeuCauTraHangAsync` kiểm tra quyền sở hữu và thời hạn tối đa 7 ngày sau khi giao thành công.
- [x] T002 Cài đặt `XuLyTraHangAsync` hoàn kho, đối soát ví shop và hoàn tiền về `ViKDpay`.

## Phase 2: Frontend Return Flow
- [x] T003 Hoàn thiện Modal gửi yêu cầu trả hàng tại `DonHangCuaToiComponent`.
- [x] T004 Hoàn thiện thao tác duyệt/từ chối trả hàng tại `SellerDonHangComponent`.
