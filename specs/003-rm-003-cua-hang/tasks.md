# Tasks: RM-003 — Cửa hàng & Danh mục sản phẩm

**Input**: `/specs/003-rm-003-cua-hang/` | **Status**: Completed | **Branch**: `003-rm-003-cua-hang`

---

## Phase 1: Catalog & Storefront (User Story 1 & 2)
- [x] T001 Kiểm tra `ISanPhamAppService.GetListAsync` trả về đầy đủ `CuaHangId`, `TenCuaHang`, `DanhMucId`, `SoLuongTon`.
- [x] T002 Hoàn thiện `CuaHangComponent` (`/cua-hang`) với lưới sản phẩm, bộ lọc danh mục và tìm kiếm bằng Angular Signals.
- [x] T003 Hoàn thiện `ChiTietShopComponent` (`/shop/:slug`) hiển thị thông tin gian hàng và sản phẩm thuộc shop.

## Phase 2: Product Detail & Reviews (User Story 3)
- [x] T004 Hoàn thiện `ChiTietSanPhamComponent` (`/san-pham/:id`) hiển thị giá, mô tả, tồn kho và nút thêm vào giỏ hàng.
- [x] T005 Tích hợp tab Đánh giá sản phẩm gọi `IDanhGiaAppService` hiển thị sao trung bình và nhận xét thực tế.
