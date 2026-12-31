# Feature Specification: RM-016 — Phân Quyền Nhân Viên Shop (Sub-Account 2 Cấp: Owner & Staff)

**Feature Branch**: `016-rm-016-nhan-vien-shop`  
**Updated**: 2026-11-27 (BA Draft — Chờ duyệt)  
**Status**: Pending Approval  
**Roadmap ID**: [RM-016](../../docs/roadmap.md#rm-016--phân-quyền-nhân-viên-shop-owner--staff-seller-wave-3)  
**Input**: Cơ chế phân quyền 2 cấp (`Owner` và `Staff`) cho Kênh Người Bán (`/seller/*`), giúp 1 shop có thể thuê nhiều nhân viên cùng xử lý 1.000 đơn/ngày trên nhiều máy tính nhưng tuyệt đối không thể truy cập Ví tiền, Rút tiền, Cài đặt ngân hàng hay xóa phá dữ liệu gốc của Chủ shop.

---

## User Scenarios & Testing

### User Story 1 - Chủ Shop Quản Lý & Cấp Tài Khoản Nhân Viên (`/seller/nhan-vien`) (Priority: P1)
Chủ shop (`Owner` — `CuaHang.ChuSoHuuId == CurrentUser.Id`) truy cập `/seller/nhan-vien` để quản lý danh sách nhân viên phụ trách shop:
- Bấm **"Thêm Nhân Viên"**: Nhập `Họ tên`, `Email`, `Mật khẩu khởi tạo`.
  - Nếu Email chưa có trong hệ thống $\rightarrow$ Tự động tạo `IdentityUser` mới qua `IdentityUserManager` và gắn vào `NhanVienCuaHang` của shop với vai trò `Staff`.
  - Nếu Email đã là tài khoản khách hàng (không phải Admin hay Chủ shop khác) $\rightarrow$ Gắn trực tiếp vào shop.
- Bấm **Khóa / Mở khóa** hoặc **Xóa nhân viên**: Khi nhân viên nghỉ việc, bấm Khóa sẽ thu hồi ngay lập tức quyền truy cập Kênh Người Bán của nhân viên đó.

**Acceptance Scenarios**:
1. **Given** Chủ shop tại `/seller/nhan-vien`, **When** điền thông tin nhân viên mới (`nv1@gmail.com`) và bấm Thêm, **Then** tạo tài khoản `IdentityUser` + bản ghi `NhanVienCuaHang` (`VaiTro = "Staff"`, `DangHoatDong = true`).
2. **Given** Chủ shop bấm Khóa nhân viên `nv1@gmail.com`, **When** `nv1@gmail.com` cố truy cập `/seller/*` hoặc gọi API shop, **Then** hệ thống chặn truy cập và thông báo tài khoản nhân viên đã bị khóa.

### User Story 2 - Nhân Viên (`Staff`) Vận Hành Hàng Ngày Với Phạm Vi Giới Hạn (Priority: P1)
Nhân viên (`Staff`) đăng nhập bằng tài khoản riêng trên máy tính của mình, được `sellerGuard` nhận diện thuộc shop và vào Kênh Người Bán với **quyền vận hành tinh gọn**:
- **Được phép truy cập:**
  - `/seller/tong-quan` (xem việc cần làm & số lượng đơn hàng — ẩn hoặc chỉ xem cơ bản nếu cần).
  - `/seller/don-hang` (xác nhận đơn, gọi J&T tạo vận đơn hàng loạt, in phiếu, xử lý trả hàng).
  - `/seller/san-pham` (xem danh sách, thêm/sửa sản phẩm, cập nhật nhanh tồn kho — **không được xóa sản phẩm**).
  - `/seller/danh-gia` (xem & trả lời đánh giá khách hàng).
  - `/seller/voucher` (xem danh sách voucher).
- **Cấm tuyệt đối (Ẩn khỏi Sidebar + Chặn Route + Chặn 403 ở Backend API):**
  - `/seller/vi-tien` (Ví doanh thu & Đối soát Escrow).
  - `/vi-kdpay` của Chủ shop (nếu nhân viên tự vào `/vi-kdpay` thì chỉ thấy Ví cá nhân rỗng của chính tài khoản nhân viên đó, tuyệt đối không thấy tiền của Shop).
  - `/seller/cai-dat` (Thông tin ngân hàng thụ hưởng của Shop).
  - `/seller/nhan-vien` (Quản lý nhân viên).

**Acceptance Scenarios**:
1. **Given** tài khoản `Staff` đăng nhập vào `/seller`, **When** hiển thị Sidebar trong `KhungSellerComponent`, **Then** các mục `Ví Tiền & Rút Tiền`, `Cài Đặt Gian Hàng`, `Quản Lý Nhân Viên` bị ẩn hoàn toàn.
2. **Given** `Staff` cố tình gõ trực tiếp URL `/seller/vi-tien` hoặc `/seller/cai-dat`, **When** điều hướng, **Then** Route Guard chặn lại và chuyển về `/seller/don-hang` kèm thông báo chỉ Chủ shop mới có quyền truy cập.
3. **Given** `Staff` dùng Postman gọi API `ViCuaHangAppService`, `CuaHangAppService.UpdateMyShopAsync`, `SanPhamAppService.DeleteAsync`, hoặc `NhanVienCuaHangAppService`, **When** gửi request, **Then** Backend ném `UserFriendlyException` từ chối vì không phải `Owner`.

### User Story 3 - Truy Vết Trách Nhiệm Thao Tác (Audit Trail) (Priority: P2)
Mọi thao tác xử lý đơn hàng (`DoiTrangThaiAsync`, `TaoVanDonHangLoatAsync`, `HuyDonHangAsync`) đều tự động lưu `NguoiXuLy` theo tên/email của chính tài khoản đang đăng nhập (`Owner` hoặc `Staff`), giúp Chủ shop biết chính xác nhân viên nào đã duyệt hoặc hủy đơn.

**Acceptance Scenarios**:
1. **Given** `Staff A` bấm tạo vận đơn cho đơn `#DH001`, **When** Chủ shop xem chi tiết đơn `#DH001`, **Then** hiển thị rõ `Người xử lý: Staff A`.

---

## Requirements & Backend Integration
- **FR-001**: Thực thể Domain `NhanVienCuaHang` kế thừa `FullAuditedAggregateRoot<Guid>` (`CuaHangId`, `NguoiDungId`, `HoTen`, `Email`, `VaiTro` = `"Staff"`, `DangHoatDong`).
- **FR-002**: `CuaHangAppService.GetMyShopAsync` trả về `CuaHangDto` kèm `VaiTroTrongShop` (`"Owner"` | `"Staff"`): tìm theo `ChuSoHuuId == userId` trước, nếu không có thì tìm trong `NhanVienCuaHang` (`DangHoatDong == true`).
- **FR-003**: Tách 2 cấp kiểm tra quyền ở Backend:
  - `GetOwnerShopAsync()` (bắt buộc `ChuSoHuuId == userId`): dùng cho `ViCuaHangAppService`, `CuaHangAppService.UpdateMyShopAsync`, `NhanVienCuaHangAppService`, `SanPhamAppService.DeleteAsync`.
  - `GetAuthorizedShopAsync()` (cho phép `Owner` hoặc `Staff` đang `DangHoatDong`): dùng cho `DonHangAppService` (xử lý đơn), `SanPhamAppService` (xem/tạo/sửa/tồn kho), `DanhGiaAppService` (phản hồi đánh giá).
- **FR-004**: Frontend `ownerGuard` bảo vệ `/seller/vi-tien`, `/seller/cai-dat`, `/seller/nhan-vien`; `KhungSellerComponent` ẩn menu theo `sellerState.laChuShop()`.

## Mở rộng KDExpress · Chưa nghiệm thu

Tách quyền chuẩn bị, bàn giao, nhận hoàn và xem tài chính của Owner và Staff. Nhân viên không có quyền tài chính không được truy cập bảng kê bằng ID.

[Mục 05](../../docs/kdexpress-checklist.md#k05) · [Mục 08](../../docs/kdexpress-checklist.md#k08) · [Mục 12](../../docs/kdexpress-checklist.md#k12) · [Các việc cần làm](tasks.md)

<!-- CURRENT-BASELINE-2026-12-31 -->
## Bản cập nhật đối chiếu mã nguồn ngày 31/12/2026

**RM-016 — Nhân viên shop**

Owner tạo/gỡ nhân viên, tài khoản độc lập. Kiểm tra liên kết đang hoạt động. Staff không xem ví, ngân hàng, hoa hồng, bảng kê hoặc quản lý nhân viên.

Nguồn đối chiếu trong aspnet-core/src/testtttt88 hoặc Angular
Domain/CuaHangs/NhanVienCuaHang.cs; angular/src/app/seller

Phần cập nhật này thay thế nội dung cũ mâu thuẫn về nghiệp vụ. Các kịch bản còn phù hợp phía trên được giữ lại. Trạng thái thực hiện cần đối chiếu code và kiểm thử, không suy ra nghiệm thu toàn hệ thống từ nhãn Completed hoặc Chưa nghiệm thu cũ. Quy tắc xuyên phân hệ và hướng chuyển Java nằm tại [README](../../README.md).
