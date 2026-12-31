# Feature Specification: RM-011 — Đánh Giá & Nhận Xét Sản Phẩm (Reviews & Ratings)

**Feature Branch**: `011-rm-011-danh-gia-san-pham`  
**Updated**: 2026-11-26  
**Status**: Completed  
**Roadmap ID**: [RM-011](../../docs/roadmap.md#rm-011--đánh-giá--nhận-xét-sản-phẩm-client-wave-2)  
**Input**: Hệ thống chấm điểm 1-5 sao, nhận xét kèm ảnh thực tế từ đơn mua thành công và kênh phản hồi chính thức của chủ gian hàng.

---

## User Scenarios & Testing

### User Story 1 - Khách Hàng Chấm Điểm & Đánh Giá Sản Phẩm Đã Mua (Priority: P1)
Khách hàng sau khi nhận hàng (`hoan_thanh`) mở Modal Đánh giá từ `/don-hang-cua-toi`: chấm từ 1 đến 5 sao, viết nhận xét và đính kèm hình ảnh trải nghiệm thực tế.

**Acceptance Scenarios**:
1. **Given** đơn hàng hợp lệ thuộc sở hữu của Buyer, **When** gửi đánh giá qua `TaoDanhGiaDto`, **Then** đánh giá được lưu vào `AppDanhGiaSanPhams`, điểm sao trung bình của sản phẩm được tính lại tự động và bắn thông báo cho Seller.
2. **Given** đơn hàng từng có phát sinh hoàn trả, **When** lưu đánh giá, **Then** cờ `DonHangCoHoanTra` được đánh dấu để minh bạch thông tin.

### User Story 2 - Hiển Thị Đánh Giá Công Khai Trên Trang Chi Tiết Sản Phẩm (Priority: P1)
Người mua duyệt sản phẩm tại `/san-pham/:id` xem được điểm trung bình sao, tổng số lượt đánh giá và danh sách nhận xét kèm phản hồi của Shop.

**Acceptance Scenarios**:
1. **Given** sản phẩm có nhiều đánh giá, **When** mở `/san-pham/:id`, **Then** `GetDanhSachTheoSanPhamAsync` trả về đầy đủ danh sách đánh giá theo thứ tự mới nhất kèm phản hồi của shop.

### User Story 3 - Chủ Shop Xem & Phản Hồi Đánh Giá (Priority: P2)
Chủ shop truy cập `/seller/danh-gia` để theo dõi các đánh giá về sản phẩm thuộc shop của mình và gửi phản hồi trực tiếp tới khách hàng.

**Acceptance Scenarios**:
1. **Given** chủ shop gửi phản hồi qua `ShopPhanHoiAsync`, **When** lưu thành công, **Then** phản hồi hiển thị công khai dưới đánh giá và bắn thông báo `DoiTuongBuyer` tới người đánh giá.

---

## Requirements & Backend Integration
- **FR-001**: Thực thể Domain `DanhGiaSanPham` kế thừa `FullAuditedAggregateRoot<Guid>`.
- **FR-002**: `DanhGiaManager` xử lý logic xác thực đơn mua và cập nhật điểm trung bình sao.
- **FR-003**: API ABP `IDanhGiaAppService`: `TaoDanhGiaAsync`, `GetDanhSachTheoSanPhamAsync`, `GetDanhSachTheoShopAsync`, `ShopPhanHoiAsync`.

<!-- CURRENT-BASELINE-2026-12-31 -->
## Bản cập nhật đối chiếu mã nguồn ngày 31/12/2026

**RM-011 — Đánh giá**

Buyer đánh giá đơn hợp lệ, sao và ảnh; shop/nhân viên trả lời trong phạm vi shop. Kiểm tra quyền và quan hệ đơn hàng tại API.

Nguồn đối chiếu trong aspnet-core/src/testtttt88 hoặc Angular
Domain/DanhGias; Application/DanhGias

Phần cập nhật này thay thế nội dung cũ mâu thuẫn về nghiệp vụ. Các kịch bản còn phù hợp phía trên được giữ lại. Trạng thái thực hiện cần đối chiếu code và kiểm thử, không suy ra nghiệm thu toàn hệ thống từ nhãn Completed hoặc Chưa nghiệm thu cũ. Quy tắc xuyên phân hệ và hướng chuyển Java nằm tại [README](../../README.md).
