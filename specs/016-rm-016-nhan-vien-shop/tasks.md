# Tasks: RM-016 — Phân Quyền Nhân Viên Shop (Owner & Staff)

**Input**: `/specs/016-rm-016-nhan-vien-shop/` | **Status**: Completed | **Branch**: `016-rm-016-nhan-vien-shop`

---

## Phase 1: Backend Entity, Auth & Staff API
- [x] T001 Tạo Entity `NhanVienCuaHang`, cấu hình `testtttt88DbContext` và tạo EF Core Migration.
- [x] T002 Bổ sung `VaiTroTrongShop` vào `CuaHangDto` và cập nhật `GetMyShopAsync` nhận diện cả `Owner` và `Staff` đang hoạt động.
- [x] T003 Tạo `INhanVienCuaHangAppService` & `NhanVienCuaHangAppService` (danh sách, thêm nhân viên tự tạo `IdentityUser`, khóa/mở khóa, xóa).
- [x] T004 Tách kiểm tra quyền `Owner` vs `Staff` tại `DonHangAppService`, `SanPhamAppService` (chặn `DeleteAsync` với Staff), `ViCuaHangAppService` (chỉ `Owner`).

## Phase 2: Frontend Guards, Menu & Staff Page
- [x] T005 Cập nhật `SellerStateService` (`laChuShop = computed(...)`) và thêm `ownerGuard` bảo vệ `/seller/vi-tien`, `/seller/cai-dat`, `/seller/nhan-vien`.
- [x] T006 Cập nhật `KhungSellerComponent` ẩn menu tài chính/cài đặt/nhân viên khi là `Staff` và ẩn nút xóa sản phẩm ở `SellerSanPhamComponent`.
- [x] T007 Xây dựng `SellerNhanVienComponent` (`/seller/nhan-vien`) với Reactive Form thêm nhân viên và nút khóa/mở khóa.
