# Feature Specification: RM-003 — Cửa Hàng & Danh Mục Sản Phẩm Đa Gian Hàng (Marketplace Catalog)

**Feature Branch**: `003-rm-003-cua-hang`  
**Updated**: 2026-11-26  
**Status**: Completed  
**Roadmap ID**: [RM-003](../../docs/roadmap.md#rm-003--cửa-hàng--danh-mục-sản-phẩm-client-wave-1)  
**Input**: Giao diện khám phá sản phẩm toàn sàn, trang gian hàng riêng (Storefront) và trang chi tiết sản phẩm tích hợp đánh giá thực tế.

---

## User Scenarios & Testing

### User Story 1 - Khám Phá Sản Phẩm Toàn Sàn & Lọc Đa Tiêu Chí (Priority: P1)
Khách hàng truy cập `/cua-hang` để xem lưới sản phẩm của tất cả các gian hàng đang hoạt động trên sàn. Mỗi thẻ sản phẩm hiển thị ảnh, tên, giá bán, badge danh mục, badge tên gian hàng (`TenCuaHang`) và trạng thái tồn kho, hỗ trợ lọc theo danh mục ngành hàng và tìm kiếm theo từ khóa.

**Acceptance Scenarios**:
1. **Given** người dùng tại `/cua-hang`, **When** chọn một danh mục hoặc nhập từ khóa tìm kiếm, **Then** danh sách sản phẩm cập nhật tức thì theo điều kiện lọc thông qua Angular Signals.
2. **Given** sản phẩm có số lượng tồn kho bằng 0, **When** hiển thị trên lưới sản phẩm, **Then** hiển thị trạng thái hết hàng và không cho phép thêm vào giỏ hàng vượt tồn kho.

### User Story 2 - Xem Trang Riêng Gian Hàng (Storefront) (Priority: P1)
Khách hàng có thể bấm vào tên hoặc badge của một gian hàng để truy cập `/shop/:slug`, xem thông tin giới thiệu, địa chỉ, hotline, banner của shop và danh sách sản phẩm riêng do chính shop đó cung cấp.

**Acceptance Scenarios**:
1. **Given** người dùng bấm vào liên kết gian hàng `DHShop`, **When** điều hướng tới `/shop/:slug`, **Then** hệ thống tải thông tin `CuaHang` và chỉ hiển thị các sản phẩm có `CuaHangId` khớp với shop đó.

### User Story 3 - Trang Chi Tiết Sản Phẩm & Tích Hợp Đánh Giá (Priority: P1)
Khách hàng truy cập `/san-pham/:id` để xem đầy đủ mô tả, hình ảnh, giá bán, tồn kho, nút chọn số lượng thêm vào giỏ hàng, và Tab Đánh Giá Nhận Xét hiển thị điểm sao trung bình, đánh giá thực tế kèm ảnh từ người mua trước và phản hồi của Shop.

**Acceptance Scenarios**:
1. **Given** sản phẩm đã có đánh giá từ người mua, **When** mở `/san-pham/:id`, **Then** hệ thống gọi `IDanhGiaAppService` để hiển thị điểm trung bình sao và danh sách nhận xét kèm phản hồi của chủ shop (nếu có).

---

## Requirements & Backend Integration
- **FR-001**: API ABP `ISanPhamAppService.GetListAsync` trả về `SanPhamDto` kèm `CuaHangId`, `TenCuaHang`, `DanhMucId`, `SoLuongTon`.
- **FR-002**: API ABP `ICuaHangAppService` cung cấp thông tin Storefront theo `slug` hoặc `id`.
- **FR-003**: Tích hợp dữ liệu đánh giá thực tế từ `IDanhGiaAppService.GetDanhSachTheoSanPhamAsync`.
- **FR-004**: Frontend Angular 18 Standalone Components (`CuaHangComponent`, `ChiTietSanPhamComponent`, `ChiTietShopComponent`) dùng Signals.
