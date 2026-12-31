# Feature Specification: RM-012 — Hệ Thống Thông Báo Đa Kênh Buyer & Seller

**Feature Branch**: `012-rm-012-he-thong-thong-bao`  
**Updated**: 2026-11-26  
**Status**: Completed  
**Roadmap ID**: [RM-012](../../docs/roadmap.md#rm-012--hệ-thống-thông-báo-đa-kênh-buyer--seller-shared-wave-2)  
**Input**: Hệ thống thông báo tách biệt kênh Buyer và Seller theo `doiTuong`, tự động kích hoạt theo các sự kiện đơn hàng, hoàn trả, đánh giá và ví tiền.

---

## User Scenarios & Testing

### User Story 1 - Phân Lập Độc Lập Kênh Thông Báo Giữa Buyer và Seller (Priority: P1)
Hệ thống phân định rạch ròi phạm vi thông báo theo trường `DoiTuong` (`buyer` hoặc `seller`), đảm bảo người dùng kiêm cả 2 vai trò (khách mua và chủ shop) không bị lẫn thông báo giữa hai phân hệ.

**Acceptance Scenarios**:
1. **Given** người dùng đang ở phân hệ Khách mua (`KhungKhachHangComponent`), **When** mở chuông thông báo, **Then** chỉ hiển thị các thông báo có `doiTuong == "buyer"`.
2. **Given** người dùng đang ở Kênh Người Bán (`KhungSellerComponent`), **When** mở chuông thông báo, **Then** chỉ hiển thị các thông báo có `doiTuong == "seller"`.

### User Story 2 - Kích Hoạt Tự Động Theo Vòng Đời Nghiệp Vụ (Priority: P1)
Thông báo tự động phát sinh khi có sự kiện:
- **Buyer**: Đặt hàng thành công, đơn đang vận chuyển, giao hàng thành công & mời đánh giá, phản hồi hoàn trả, shop phản hồi đánh giá.
- **Seller**: Có đơn hàng mới, khách gửi đánh giá mới, khách yêu cầu trả hàng, tiền quyết toán về Ví Khả Dụng.

**Acceptance Scenarios**:
1. **Given** đơn hàng chuyển sang `hoan_thanh`, **When** `XacNhanDaNhanHangAsync` chạy xong, **Then** tạo đồng thời 1 thông báo `DoiTuongSeller` (cộng doanh thu) và 1 thông báo `DoiTuongBuyer` (mời đánh giá).

### User Story 3 - Tương Tác Đánh Dấu Đã Đọc & Xóa Thông Báo (Priority: P2)
Người dùng có thể đánh dấu đã đọc từng thông báo, đánh dấu đã đọc tất cả hoặc xóa thông báo theo đúng kênh đang mở mà không ảnh hưởng kênh còn lại.

**Acceptance Scenarios**:
1. **Given** người dùng bấm "Đánh dấu tất cả đã đọc" tại Kênh Người Bán, **When** gọi `IThongBaoAppService`, **Then** chỉ các thông báo `DoiTuongSeller` được cập nhật đã đọc, badge chưa đọc về 0.

---

## Requirements & Backend Integration
- **FR-001**: Thực thể Domain `ThongBao` kế thừa `FullAuditedAggregateRoot<Guid>`, có `DoiTuong`, `NguoiDungId`, `CuaHangId`, `DaDoc`, `DuongDan`.
- **FR-002**: API ABP `IThongBaoAppService` hỗ trợ lọc theo `doiTuong` và đếm số chưa đọc.
- **FR-003**: Frontend Angular Signals cập nhật badge số lượng chưa đọc tức thì trên cả `KhungKhachHangComponent` và `KhungSellerComponent`.

## Mở rộng KDExpress · Chưa nghiệm thu

Phát sự kiện sau commit cho đúng nhóm người nhận, chống trùng và tải bù khi kết nối lại. Có thông báo lấy, giao lại, chuyển hoàn, thanh toán và ngoại lệ.

[Mục 02](../../docs/kdexpress-checklist.md#k02) · [Các việc cần làm](tasks.md)

<!-- CURRENT-BASELINE-2026-12-31 -->
## Bản cập nhật đối chiếu mã nguồn ngày 31/12/2026

**RM-012 — Thông báo và audit**

Thông báo đúng buyer/shop/đối tượng, đánh dấu đã đọc. Timeline đơn ghi tác nhân, thời gian và thao tác. Ẩn các chứng từ tài chính khỏi người không có quyền.

Nguồn đối chiếu trong aspnet-core/src/testtttt88 hoặc Angular
Domain/ThongBaos; Domain/CuaHangs/NhatKyHoatDongShop.cs

Phần cập nhật này thay thế nội dung cũ mâu thuẫn về nghiệp vụ. Các kịch bản còn phù hợp phía trên được giữ lại. Trạng thái thực hiện cần đối chiếu code và kiểm thử, không suy ra nghiệm thu toàn hệ thống từ nhãn Completed hoặc Chưa nghiệm thu cũ. Quy tắc xuyên phân hệ và hướng chuyển Java nằm tại [README](../../README.md).
