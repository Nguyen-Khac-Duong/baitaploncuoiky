# Feature Specification: RM-005 — Giỏ Hàng, Voucher & Tách Đơn Đa Gian Hàng (Multi-vendor Split Order)

**Feature Branch**: `005-rm-005-gio-hang`  
**Updated**: 2026-11-26  
**Status**: Completed  
**Roadmap ID**: [RM-005](../../docs/roadmap.md#rm-005--giỏ-hàng-voucher--đặt-hàng-split-order-client-wave-2)  
**Input**: Quy trình giỏ hàng đa gian hàng, áp dụng Voucher 2 tầng (Shop + Sàn), 3 phương thức thanh toán (COD, VietQR, Ví KDpay) và tự động tách đơn con kèm ký quỹ Escrow.

---

## User Scenarios & Testing

### User Story 1 - Giỏ Hàng Đa Gian Hàng (Multi-Shop Cart) (Priority: P1)
Khách hàng thêm các sản phẩm từ nhiều gian hàng khác nhau vào giỏ hàng. Trang `/gio-hang` tự động nhóm các món hàng theo từng Shop, cho phép tăng/giảm số lượng (không vượt tồn kho), chọn/bỏ chọn từng món để thanh toán và chuyển sang `/thanh-toan`.

**Acceptance Scenarios**:
1. **Given** khách thêm 2 sản phẩm từ 2 shop khác nhau vào giỏ, **When** mở `/gio-hang`, **Then** các sản phẩm được nhóm rõ ràng theo từng gian hàng và tự động tính tạm tính theo nhóm được chọn.

### User Story 2 - Áp Dụng Voucher 2 Tầng & Thanh Toán Đa Phương Thức (Priority: P1)
Tại `/thanh-toan`, khách hàng chọn địa chỉ nhận hàng, áp dụng tối đa 1 **Voucher của Shop** và 1 **Voucher của Sàn**, chọn phương thức thanh toán (**COD**, **VietQR**, hoặc **Ví KDpay**) và bấm xác nhận đặt hàng.

**Acceptance Scenarios**:
1. **Given** khách chọn thanh toán bằng Ví KDpay khi đã kích hoạt ví và đủ số dư, **When** đặt hàng, **Then** hệ thống trừ đúng số tiền thực trả từ `ViKDpay.SoDuKhaDung` thông qua `ViKDpayManager.ThanhToanDonHangAsync` và ghi nhận giao dịch `ThanhToanDonHang`.
2. **Given** khách chưa kích hoạt Ví KDpay hoặc số dư không đủ, **When** bấm thanh toán bằng Ví KDpay, **Then** hệ thống báo lỗi thân thiện `UserFriendlyException` và điều hướng sang `/vi-kdpay?returnUrl=%2Fthanh-toan`.
3. **Given** khách chọn phương thức VietQR, **When** hoàn tất chuyển khoản và bấm xác nhận (`XacNhanThanhToanVietQrAsync`), **Then** đơn tổng chuyển trạng thái `DaThanhToan`.

### User Story 3 - Tách Đơn Hàng Con (Split Order), Chặn Tự Mua & Ký Quỹ Escrow (Priority: P1)
Khi gọi `TaoDonHangTongAsync`, hệ thống kiểm tra bảo mật chống gian lận, trừ tồn kho, tách 1 `DonHangTong` thành nhiều `DonHang` con theo từng Shop, tính hoa hồng sàn (`PhanTramHoaHong`) và đưa tiền thực nhận của từng Shop vào quỹ tạm giữ Escrow.

**Acceptance Scenarios**:
1. **Given** tài khoản `admin` hoặc Chủ shop cố tình đặt mua sản phẩm thuộc chính shop của mình, **When** gọi `TaoDonHangTongAsync`, **Then** hệ thống ném `UserFriendlyException` chặn đặt hàng.
2. **Given** đơn hàng hợp lệ gồm sản phẩm của 2 shop, **When** tạo đơn thành công, **Then** sinh 1 `DonHangTong`, 2 `DonHang` con, trừ tồn kho từng sản phẩm, gọi `ViCuaHangManager.GhiNhanDonHangMoiAsync` cộng vào `SoDuTamGiu` (Escrow) từng shop, và gửi thông báo cho cả Buyer và Seller.

---

## Requirements & Backend Integration
- **FR-001**: API ABP `IDonHangAppService`: `TaoDonHangTongAsync(CreateDonHangDto)`, `XacNhanThanhToanVietQrAsync(Guid donHangTongId)`.
- **FR-002**: Kiểm tra chặn Admin (`CurrentUser.IsInRole("admin")`) và chặn tự mua (`ChuSoHuuId == currentUserId`).
- **FR-003**: Áp dụng phân tách Voucher Shop (`MaVoucherShop`) và Voucher Sàn (`MaVoucherSan`), hỗ trợ tương thích ngược `MaVoucher`.
- **FR-004**: Tích hợp `ViKDpayManager.ThanhToanDonHangAsync` và `ViCuaHangManager.GhiNhanDonHangMoiAsync` trong cùng chu trình nghiệp vụ.

## Mở rộng KDExpress · Chưa nghiệm thu

Checkout gọi RM-019 theo từng shop. Tách giảm giá hàng và Freeship. Lưu phần tài trợ từng bên, phân bổ xuống kiện, giữ và hoàn ngân sách đúng phần. Tổng đơn con khớp đơn tổng, QR, KDpay và COD.

[Mục 03](../../docs/kdexpress-checklist.md#k03) · [Mục 04](../../docs/kdexpress-checklist.md#k04) · [Các việc cần làm](tasks.md)

<!-- CURRENT-BASELINE-2026-12-31 -->
## Bản cập nhật đối chiếu mã nguồn ngày 31/12/2026

**RM-005 — Giỏ hàng và checkout**

Giỏ nhiều shop, chọn món, voucher shop/sàn, báo cước rồi tách DonHangTong thành các DonHang theo shop. Máy chủ tính lại giá, tồn kho, voucher và tổng tiền.

Nguồn đối chiếu trong aspnet-core/src/testtttt88 hoặc Angular
Application/DonHangs/DonHangAppService.cs; angular/src/app/client

Phần cập nhật này thay thế nội dung cũ mâu thuẫn về nghiệp vụ. Các kịch bản còn phù hợp phía trên được giữ lại. Trạng thái thực hiện cần đối chiếu code và kiểm thử, không suy ra nghiệm thu toàn hệ thống từ nhãn Completed hoặc Chưa nghiệm thu cũ. Quy tắc xuyên phân hệ và hướng chuyển Java nằm tại [README](../../README.md).
