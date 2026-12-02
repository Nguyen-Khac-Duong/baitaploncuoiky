# Tasks: RM-013 — Quản Trị Hệ Thống Sàn (Admin)

**Input**: `/specs/013-rm-013-quan-tri-san-admin/` | **Status**: Completed | **Branch**: `013-rm-013-quan-tri-san-admin`

---

## Phase 1: Core Admin Modules
- [x] T001 Hoàn thiện `AdminDanhMucComponent`, `AdminGianHangComponent`, `AdminVoucherComponent`, `AdminTaiKhoanComponent`.
- [x] T002 Bảo vệ toàn bộ phân hệ bởi `adminGuard` và ABP Permissions.

## Phase 2: Unified Payout Approval
- [x] T003 Cập nhật `GetAdminPayoutRequestsAsync` hợp nhất lệnh rút `>= 50tr` của cả Chủ shop và Buyer thuần.
- [x] T004 Cập nhật `XuLyRutTienAsync` đồng bộ trạng thái `GiaoDichKDpay` (`ChoXuLy` -> `ThanhCong` / `TuChoi`).
