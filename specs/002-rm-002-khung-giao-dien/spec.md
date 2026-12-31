# Feature Specification: RM-002 — Khung Giao Diện & Bộ Lọc Phân Quyền (Multi-Shell Layout & RBAC)

**Feature Branch**: `002-rm-002-khung-giao-dien`  
**Updated**: 2026-11-26 (Upgraded with Standalone KDpay Portal Route)  
**Status**: Completed  
**Roadmap ID**: [RM-002](../../docs/roadmap.md#rm-002--khung-giao-diện--bộ-lọc-phân-quyền-shared-wave-0)  
**Input**: Kiến trúc khung giao diện đa phân hệ (Buyer, Seller, Admin, Standalone KDpay) và cơ chế bảo vệ tuyến đường RBAC cho sàn thương mại điện tử đa gian hàng.

---

## User Scenarios & Testing

### User Story 1 - Khung Khách Hàng (Buyer Shell Layout) (Priority: P1)
Khách hàng mua sắm tương tác với `KhungKhachHangComponent`: Header tìm kiếm sản phẩm toàn sàn, badge giỏ hàng cập nhật số lượng realtime qua Angular Signals, nút "Đơn hàng của tôi", menu tài khoản (Hồ sơ, Sổ địa chỉ, Ví KDpay, Kho Voucher, Đổi mật khẩu, Đăng ký mở gian hàng) và Dropdown chuông thông báo dành riêng cho người mua (`DoiTuongBuyer`).

**Acceptance Scenarios**:
1. **Given** người dùng đã đăng nhập với vai trò Buyer hoặc Seller, **When** truy cập `/cua-hang` hoặc `/don-hang-cua-toi`, **Then** hiển thị đầy đủ Header/Footer của Sàn và chuông thông báo chỉ lọc các thông báo `doiTuong == "buyer"`.
2. **Given** khách chưa đăng nhập, **When** bấm vào `/don-hang-cua-toi` hoặc `/tai-khoan`, **Then** `khachHangGuard` chặn truy cập và chuyển hướng sang `/dang-nhap` kèm `returnUrl`.

### User Story 2 - Khung Kênh Người Bán Độc Lập (Seller Shell Layout) (Priority: P1)
Người bán vận hành qua `KhungSellerComponent` (`/seller/*`): Sidebar nghiệp vụ shop (Tổng quan, Sản phẩm của tôi, Đơn hàng của shop, Khuyến mãi & Voucher, Đánh giá & Phản hồi, Ví tiền & Rút tiền, Cài đặt gian hàng), Header hiển thị tên shop, trạng thái hoạt động, tỷ lệ hoa hồng và Dropdown chuông thông báo dành riêng cho người bán (`DoiTuongSeller`).

**Acceptance Scenarios**:
1. **Given** tài khoản đã mở gian hàng hợp lệ, **When** truy cập `/seller/*`, **Then** `sellerGuard` cho phép vào không gian Kênh Người Bán với sidebar chuyên biệt và chuông thông báo `doiTuong == "seller"`.
2. **Given** tài khoản chưa mở gian hàng, **When** truy cập `/seller/tong-quan`, **Then** `sellerGuard` điều hướng sang `/seller/dang-ky` để đăng ký mở shop.

### User Story 3 - Khung Quản Trị Hệ Thống Sàn (Admin Shell Layout) (Priority: P1)
Platform Admin tương tác với `KhungChinhComponent` (`/admin/*`): Sidebar quản lý tổng quan sàn, danh mục, sản phẩm, đơn hàng, phê duyệt gian hàng, voucher sàn, phê duyệt lệnh rút tiền ví và quản lý tài khoản.

**Acceptance Scenarios**:
1. **Given** tài khoản có vai trò `admin`, **When** truy cập `/admin/*`, **Then** `adminGuard` cho phép truy cập toàn bộ phân hệ quản trị.
2. **Given** tài khoản Buyer/Seller thông thường cố truy cập `/admin/rut-tien`, **When** kích hoạt route, **Then** `adminGuard` từ chối và chuyển hướng về trang hợp lệ.

### User Story 4 - Tách Cổng Ví Điện Tử KDpay Độc Lập Cấp Root (Priority: P1)
Route `/vi-kdpay` được tách ra khỏi `KhungKhachHangComponent` thành route độc lập cấp root trong `app.routes.ts` (bảo vệ bởi `khachHangGuard`), giúp cả Buyer và Chủ shop đều truy cập cùng 1 Cổng Ví bên thứ 3 mà không bị dính header/footer của Sàn mua sắm, kèm nút quay lại đúng ngữ cảnh (`returnUrl`).

**Acceptance Scenarios**:
1. **Given** chủ shop từ `/seller/vi-tien` bấm "Rút Tiền Qua Ví KDpay", **When** chuyển sang `/vi-kdpay?returnUrl=%2Fseller%2Fvi-tien`, **Then** hiển thị Topbar độc lập của KDpay cùng nút "Quay lại Kênh Người Bán".

---

## Requirements & Backend Integration
- **FR-001**: 3 Standalone Layout Components (`KhungKhachHangComponent`, `KhungSellerComponent`, `KhungChinhComponent`) và Cổng Ví độc lập (`/vi-kdpay`) sử dụng Angular 18+ Standalone & Signals.
- **FR-002**: 3 Route Guards (`adminGuard`, `sellerGuard`, `khachHangGuard`) trong `xac-thuc.guard.ts` kiểm tra JWT/Session và vai trò người dùng trước khi kích hoạt tuyến đường.
- **FR-003**: Đồng bộ trạng thái đăng nhập và `CuaHang` sở hữu qua `XacThucService` và `DuLieuService`.

## Mở rộng KDExpress · Chưa nghiệm thu

Giới hạn đường dẫn theo vai trò và trạng thái hoạt động. Guard phải chặn truy cập chéo trước khi tải dữ liệu, API kiểm tra độc lập.

[Mục 12](../../docs/kdexpress-checklist.md#k12) · [Các việc cần làm](tasks.md)

<!-- CURRENT-BASELINE-2026-12-31 -->
## Bản cập nhật đối chiếu mã nguồn ngày 31/12/2026

**RM-002 — Khung giao diện và bảo vệ tuyến**

Angular standalone, Signals, Reactive Forms. Tách buyer, seller, admin, bưu cục và shipper. Kiểm tra quyền ở cả API và route, không chỉ ẩn nút.

Nguồn đối chiếu trong aspnet-core/src/testtttt88 hoặc Angular
angular/src/app/app.routes.ts; angular/src/app/he-thong/bao-ve

Phần cập nhật này thay thế nội dung cũ mâu thuẫn về nghiệp vụ. Các kịch bản còn phù hợp phía trên được giữ lại. Trạng thái thực hiện cần đối chiếu code và kiểm thử, không suy ra nghiệm thu toàn hệ thống từ nhãn Completed hoặc Chưa nghiệm thu cũ. Quy tắc xuyên phân hệ và hướng chuyển Java nằm tại [README](../../README.md).
