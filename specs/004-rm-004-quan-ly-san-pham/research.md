# Phase 0 Research: RM-004 — Quản lý Sản phẩm Admin

## 1. Phân tích Nghiệp vụ & Ràng buộc
- **Soft Delete**: Khi xóa sản phẩm đã có trong lịch sử đơn hàng, `FullAuditedAggregateRoot<Guid>` tự động bật `IsDeleted = true` thay vì xóa cứng, đảm bảo không vỡ khóa ngoại `ChiTietDonHang`.
- **Phân bổ Gian hàng**: Admin có thể gán `CuaHangId` để phân phối sản phẩm về đúng shop sở hữu.

## 2. Quyết định Kỹ thuật
| Hạng mục | Giải pháp chọn | Lý do |
|---|---|---|
| **Validation** | Reactive Forms + Backend `UserFriendlyException` | Bắt lỗi ngay trên UI và bảo vệ dữ liệu ở tầng Domain/Application. |
| **Phân trang** | `PagedAndSortedResultRequestDto` của ABP | Hiệu năng cao khi số lượng sản phẩm toàn sàn tăng lớn. |
