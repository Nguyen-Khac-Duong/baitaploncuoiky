# Tasks: RM-013 — Quản Trị Hệ Thống Sàn (Admin)

**Input**: `/specs/013-rm-013-quan-tri-san-admin/` | **Status**: Completed | **Branch**: `013-rm-013-quan-tri-san-admin`

---

## Phase 1: Core Admin Modules
- [x] T001 Hoàn thiện `AdminDanhMucComponent`, `AdminGianHangComponent`, `AdminVoucherComponent`, `AdminTaiKhoanComponent`.
- [x] T002 Bảo vệ toàn bộ phân hệ bởi `adminGuard` và ABP Permissions.

## Phase 2: Unified Payout Approval
- [x] T003 Cập nhật `GetAdminPayoutRequestsAsync` hợp nhất lệnh rút `>= 50tr` của cả Chủ shop và Buyer thuần.
- [x] T004 Cập nhật `XuLyRutTienAsync` đồng bộ trạng thái `GiaoDichKDpay` (`ChoXuLy` -> `ThanhCong` / `TuChoi`).


## KDExpress · Phạm vi bổ sung

- [ ] Quản lý tỷ lệ hoa hồng mặc định 5% trên cơ sở tiền hàng, ngân sách và chi thực tế. Tách doanh thu đã thu, chờ thu và công nợ KDExpress. Không mặc định tạo ví Admin.
- [ ] Kiểm tra các ca nghiệm thu liên quan và cập nhật checklist chung. [Mục 04](../../docs/kdexpress-checklist.md#k04) · [Mục 11](../../docs/kdexpress-checklist.md#k11)

Đã tách hoa hồng chờ đối soát, đã ghi sổ và tài trợ. Báo cáo theo kỳ xem từng chứng từ. [Bằng chứng ngày 31/12](../../docs/kdexpress-checklist.md#kd3112).
