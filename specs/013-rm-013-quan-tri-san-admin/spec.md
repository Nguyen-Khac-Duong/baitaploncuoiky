# Feature Specification: RM-013 — Quản Trị Hệ Thống Sàn (Platform Administration)

**Feature Branch**: `013-rm-013-quan-tri-san-admin`  
**Updated**: 2026-11-26 (Upgraded Payout Approval for Both Sellers & Pure Buyers >= 50M)  
**Status**: Completed  
**Roadmap ID**: [RM-013](../../docs/roadmap.md#rm-013--quản-trị-hệ-thống-sàn-admin-wave-3)  
**Input**: Phân hệ quản trị nền tảng toàn diện cho Platform Admin: Danh mục, Gian hàng, Voucher sàn, Tài khoản và Duyệt lệnh rút tiền `>= 50tr` cho cả Chủ shop & Buyer thuần.

---

## User Scenarios & Testing

### User Story 1 - Quản Lý Danh Mục Ngành Hàng & Voucher Sàn (Priority: P1)
Platform Admin truy cập `/admin/danh-muc` để quản lý cây danh mục sản phẩm toàn sàn và `/admin/voucher` để tạo/quản lý các mã giảm giá cấp Sàn (`CuaHangId == null`).

**Acceptance Scenarios**:
1. **Given** Admin tạo hoặc sửa danh mục tại `/admin/danh-muc`, **When** lưu thay đổi, **Then** danh mục cập nhật ngay trên bộ lọc của `/cua-hang` và form sản phẩm.

### User Story 2 - Quản Lý & Phê Duyệt Hồ Sơ Gian Hàng (Priority: P1)
Platform Admin truy cập `/admin/gian-hang` để kiểm tra danh sách toàn bộ gian hàng, khóa/mở khóa gian hàng vi phạm và điều chỉnh tỷ lệ hoa hồng sàn (`PhanTramHoaHong`).

**Acceptance Scenarios**:
1. **Given** Admin điều chỉnh tỷ lệ hoa hồng của một shop, **When** lưu, **Then** các đơn hàng mới phát sinh từ shop đó tự động tính hoa hồng theo tỷ lệ mới.

### User Story 3 - Đối Soát & Duyệt Lệnh Rút Tiền (>= 50tr) Cho Cả Chủ Shop & Buyer Thuần (Priority: P1)
Admin truy cập `/admin/rut-tien` để xem tất cả yêu cầu rút tiền đang chờ duyệt — bao gồm cả `YeuCauRutTien` của Chủ shop và `GiaoDichKDpay` (`ChoXuLy`) của Buyer thuần chưa mở shop — và thực hiện **Đã chuyển tiền** hoặc **Từ chối**.

**Acceptance Scenarios**:
1. **Given** có lệnh rút `>= 50tr` từ Chủ shop hoặc Buyer thuần, **When** Admin mở `/admin/rut-tien`, **Then** `GetAdminPayoutRequestsAsync` hợp nhất hiển thị đầy đủ cả 2 loại yêu cầu kèm thông tin ngân hàng thụ hưởng.
2. **Given** Admin bấm "Đã chuyển tiền" (`XuLyRutTienAsync` với `DongY = true`), **When** xử lý xong, **Then** trạng thái cập nhật thành công ở cả bảng shop lẫn `GiaoDichKDpay` (`ThanhCong`), tiền đóng băng được giải phóng và cộng vào `TongTienDaRut`.
3. **Given** Admin bấm "Từ chối" kèm lý do (`DongY = false`), **When** xử lý xong, **Then** tiền được hoàn trả về `SoDuKhaDung` và `GiaoDichKDpay` chuyển trạng thái `TuChoi`.

---

## Requirements & Backend Integration
- **FR-001**: Bảo vệ toàn bộ `/admin/*` bởi `adminGuard` và phân quyền ABP `testtttt88Permissions`.
- **FR-002**: `ViCuaHangAppService.GetAdminPayoutRequestsAsync` và `XuLyRutTienAsync` xử lý đồng bộ cả `YeuCauRutTien` (Chủ shop) và `GiaoDichKDpay` (Buyer thuần).
- **FR-003**: Giao diện Standalone Components: `AdminDanhMucComponent`, `AdminGianHangComponent`, `AdminRutTienComponent`, `AdminVoucherComponent`, `AdminTaiKhoanComponent`.

## Mở rộng KDExpress · Chưa nghiệm thu

Quản lý tỷ lệ hoa hồng mặc định 5% trên cơ sở tiền hàng, ngân sách và chi thực tế. Tách doanh thu đã thu, chờ thu và công nợ KDExpress. Không mặc định tạo ví Admin.

[Mục 04](../../docs/kdexpress-checklist.md#k04) · [Mục 11](../../docs/kdexpress-checklist.md#k11) · [Các việc cần làm](tasks.md)

<!-- CURRENT-BASELINE-2026-12-31 -->
## Bản cập nhật đối chiếu mã nguồn ngày 31/12/2026

**RM-013 — Quản trị sàn**

Quản lý shop, sản phẩm, đơn, tài khoản, danh mục, voucher, lệnh rút và giám sát. Không bắt admin xác nhận thanh toán VietQR mô phỏng. Sàn phân bổ phí hoàn shop sau xác minh.

Nguồn đối chiếu trong aspnet-core/src/testtttt88 hoặc Angular
angular/src/app/admin; Application

Phần cập nhật này thay thế nội dung cũ mâu thuẫn về nghiệp vụ. Các kịch bản còn phù hợp phía trên được giữ lại. Trạng thái thực hiện cần đối chiếu code và kiểm thử, không suy ra nghiệm thu toàn hệ thống từ nhãn Completed hoặc Chưa nghiệm thu cũ. Quy tắc xuyên phân hệ và hướng chuyển Java nằm tại [README](../../README.md).
