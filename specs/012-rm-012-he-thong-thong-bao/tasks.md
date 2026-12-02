# Tasks: RM-012 — Hệ Thống Thông Báo Đa Kênh Buyer & Seller

**Input**: `/specs/012-rm-012-he-thong-thong-bao/` | **Status**: Completed | **Branch**: `012-rm-012-he-thong-thong-bao`

---

## Phase 1: Backend Multi-Channel Notifications
- [x] T001 Entity `ThongBao` có `DoiTuong` (`buyer` | `seller`), `NguoiDungId`, `CuaHangId`, `DuongDan`.
- [x] T002 `ThongBaoAppService` lọc theo `doiTuong`, hỗ trợ đọc từng mục, đọc tất cả và xóa.

## Phase 2: Frontend Bell Dropdowns
- [x] T003 Tích hợp chuông thông báo `buyer` trong `KhungKhachHangComponent`.
- [x] T004 Tích hợp chuông thông báo `seller` trong `KhungSellerComponent`.
