# Implementation Plan: RM-018 — Phân Quyền 7 Vai Trò RBAC, Giám Sát Sàn & Đối Tác ĐVVC

## 1. Kiến trúc Phân Quyền & Giám Sát
- **Backend (`aspnet-core`):**
  - `SanPhamAppService`: Tách quyền kiểm duyệt Admin (`GetAdminAllListAsync`, `KhoiPhucSanPhamAsync`, `DeleteAsync`) khỏi quyền chỉnh sửa hàng hóa của Shop; chặn `UpdateAsync` khi `CurrentUser.IsInRole("admin")`.
  - `DonHangAppService`: Hỗ trợ Admin xem danh sách đơn toàn sàn (`GetListAsync`), thống kê tài chính Escrow (`GetAdminFinancialSummaryAsync`) và truy vết nhật ký `GetNhatKyDonHangAsync`.
  - `NhanVienVanChuyenAppService`: Bổ sung `GetAllCarriersForAdminAsync` (`GET /api/app/nhan-vien-van-chuyen/carriers-for-admin`) và `AdminToggleCarrierStatusAsync` với kiểm tra `[Authorize(Roles = "admin")]` / `CurrentUser.IsInRole("admin")`.
- **Frontend (`angular`):**
  - `AdminVanChuyenComponent` (`/admin/van-chuyen`), nâng cấp `SanPhamComponent` (`/admin/san-pham`), nâng cấp `DonHangComponent` (`/admin/don-hang`).
  - Hệ thống 5 Guards (`adminGuard`, `sellerGuard`, `ownerGuard`, `khachHangGuard`, `buyerPortalGuard`) trong `xac-thuc.guard.ts` và role predicates trong `XacThucService`.
  - Phủ **47/47 file `.spec.ts`** kiểm thử toàn bộ component, service, guard và interceptor bằng Vitest.
