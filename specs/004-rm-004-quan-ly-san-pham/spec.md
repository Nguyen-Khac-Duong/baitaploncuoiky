# Feature Specification: RM-004 — Quản Lý Sản Phẩm Sàn & Phân Phối Kho (Catalog Administration)

**Feature Branch**: `004-rm-004-quan-ly-san-pham`  
**Updated**: 2026-11-26  
**Status**: Completed  
**Roadmap ID**: [RM-004](../../docs/roadmap.md#rm-004--quản-lý-sản-phẩm-admin-crud-admin-wave-1)  
**Input**: Phân hệ quản trị danh mục sản phẩm toàn sàn dành cho Platform Admin với đầy đủ nghiệp vụ CRUD, tồn kho và liên kết gian hàng.

---

## User Scenarios & Testing

### User Story 1 - Quản Lý Sản Phẩm Toàn Sàn Dành Cho Admin (Priority: P1)
Admin sàn truy cập `/admin/san-pham` để kiểm soát toàn bộ sản phẩm trên hệ thống: xem danh sách dạng bảng, tìm kiếm, phân trang, theo dõi số lượng tồn kho, gán sản phẩm vào đúng Gian hàng (`CuaHangId`) và Danh mục (`DanhMucId`).

**Acceptance Scenarios**:
1. **Given** Admin đang ở `/admin/san-pham`, **When** tải trang hoặc chuyển trang phân trang, **Then** hiển thị danh sách sản phẩm toàn sàn kèm tên shop sở hữu, danh mục, giá bán và tồn kho.

### User Story 2 - Thêm Mới, Cập Nhật & Xóa An Toàn (Soft Delete) (Priority: P1)
Admin mở modal thêm mới hoặc chỉnh sửa sản phẩm với Reactive Forms kiểm tra hợp lệ dữ liệu (tên bắt buộc, giá > 0, tồn kho >= 0) và hỗ trợ xóa mềm (Soft Delete) để bảo toàn lịch sử đơn hàng cũ.

**Acceptance Scenarios**:
1. **Given** Admin nhập thông tin sản phẩm hợp lệ và lưu, **When** gọi `ISanPhamAppService.CreateAsync` hoặc `UpdateAsync`, **Then** dữ liệu được kiểm tra qua `SanPhamManager` và lưu xuống SQL Server.
2. **Given** Admin nhập giá <= 0 hoặc thiếu thông tin bắt buộc, **When** submit form, **Then** Reactive Form hiển thị lỗi chi tiết trực tiếp trên UI và chặn gửi request.
3. **Given** Admin xóa sản phẩm đã từng phát sinh đơn hàng, **When** gọi `DeleteAsync`, **Then** bản ghi được đánh dấu `IsDeleted = true` (Soft Delete) không làm hỏng chi tiết đơn hàng lịch sử.

---

## Requirements & Backend Integration
- **FR-001**: Thực thể Domain `SanPham` kế thừa `FullAuditedAggregateRoot<Guid>`, liên kết `CuaHangId` và `DanhMucId`.
- **FR-002**: `SanPhamManager` kiểm tra ràng buộc toàn vẹn tồn kho (`GiamSoLuongTon`, `TangSoLuongTon`) và ném `UserFriendlyException` khi vượt tồn kho.
- **FR-003**: DTOs `SanPhamDto`, `CreateUpdateSanPhamDto` trong `Application.Contracts`, ánh xạ qua `ObjectMapper`.
- **FR-004**: Giao diện Admin sử dụng Reactive Forms (`FormGroup`, `Validators`) và `adminGuard`.

## Mở rộng KDExpress · Chưa nghiệm thu

Bổ sung gram và ba kích thước cm cho sản phẩm. Kiểm tra số dương và cảnh báo sản phẩm cũ thiếu dữ liệu trước báo giá RM-019.

[Mục 03](../../docs/kdexpress-checklist.md#k03) · [Các việc cần làm](tasks.md)

<!-- CURRENT-BASELINE-2026-12-31 -->
## Bản cập nhật đối chiếu mã nguồn ngày 31/12/2026

**RM-004 — Sản phẩm và tồn kho**

Shop quản lý sản phẩm, ảnh, giá, danh mục, tồn kho và thông tin kiện. Admin kiểm duyệt, ẩn/khôi phục. Nhân viên được thêm/sửa theo quyền. Chống tồn kho âm khi đặt đồng thời.

Nguồn đối chiếu trong aspnet-core/src/testtttt88 hoặc Angular
Domain/SanPhams; Application/SanPhams

Phần cập nhật này thay thế nội dung cũ mâu thuẫn về nghiệp vụ. Các kịch bản còn phù hợp phía trên được giữ lại. Trạng thái thực hiện cần đối chiếu code và kiểm thử, không suy ra nghiệm thu toàn hệ thống từ nhãn Completed hoặc Chưa nghiệm thu cũ. Quy tắc xuyên phân hệ và hướng chuyển Java nằm tại [README](../../README.md).
