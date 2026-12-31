# Tasks: RM-004 — Quản lý Sản phẩm Admin

**Input**: `/specs/004-rm-004-quan-ly-san-pham/` | **Status**: Completed | **Branch**: `004-rm-004-quan-ly-san-pham`

---

## Phase 1: Backend DDD 4 Layers
- [x] T001 Entity `SanPham` kế thừa `FullAuditedAggregateRoot<Guid>` kèm `CuaHangId`, `DanhMucId`.
- [x] T002 `SanPhamManager` cài đặt kiểm tra tồn kho (`GiamSoLuongTon`, `TangSoLuongTon`).
- [x] T003 `SanPhamAppService` triển khai CRUD + phân trang chuẩn ABP.

## Phase 2: Frontend Admin UI
- [x] T004 Xây dựng `AdminSanPhamComponent` (`/admin/san-pham`) với bảng phân trang và modal Reactive Form.
- [x] T005 Gắn `adminGuard` và hiển thị validation chi tiết trên form thêm/sửa sản phẩm.


## KDExpress · Phạm vi bổ sung

- [x] Bổ sung gram và ba kích thước cm cho sản phẩm. Kiểm tra số dương và cảnh báo sản phẩm cũ thiếu dữ liệu trước báo giá RM-019.
- [ ] Kiểm tra các ca nghiệm thu liên quan và cập nhật checklist chung. [Mục 03](../../docs/kdexpress-checklist.md#k03)
