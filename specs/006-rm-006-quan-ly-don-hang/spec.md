# Feature Specification: RM-006 — Quản Lý Đơn Hàng Đa Cấp, Hủy Đơn & Quyết Toán Escrow

**Feature Branch**: `006-rm-006-quan-ly-don-hang`  
**Updated**: 2026-11-27 (Completed v2 Seller Upgrade)  
**Status**: Completed  
**Roadmap ID**: [RM-006](../../docs/roadmap.md#rm-006--quản-lý-đơn-hàng--đơn-hàng-của-tôi-don-hang-wave-2)  
**Input**: Toàn bộ vòng đời xử lý đơn hàng đa cấp cho Buyer, Seller và Platform Admin, nâng cấp công cụ lọc, tìm kiếm, xem chi tiết/in phiếu giao hàng và kiểm soát chuyển trạng thái chặt chẽ cho Seller.

---

## User Scenarios & Testing

### User Story 1 - Khách Hàng Theo Dõi, Hủy Đơn & Xác Nhận Nhận Hàng (`/don-hang-cua-toi`) (Priority: P1) [Đã hoàn thành]
- Buyer chỉ tự hủy được khi đơn ở trạng thái `cho_xu_ly` (đã ẩn nút hủy và chặn ở API khi `dang_giao`).
- Hủy trước giao phải đối chiếu nguồn đã thanh toán, tồn, ngân sách và tạm giữ theo RM-010 và RM-014.
- Khách xác nhận đã nhận sau khi nhân viên ghi nhận giao thành công. Không cho tự xác nhận thay nhân viên hoặc ghi có ví từ nút này.

---

### User Story 2 - Người Bán Quản Lý, Lọc & Xử Lý Đơn Hàng Tối Ưu (`/seller/don-hang`) (Priority: P1) [Nâng cấp v2]
Chủ shop truy cập `/seller/don-hang` để vận hành đơn hàng hiệu quả với đầy đủ công cụ:
- **6 Tab lọc trạng thái kèm badge đếm số lượng**:
  1. `Tất cả`
  2. `Chờ xác nhận` (`cho_xu_ly`)
  3. `Đang giao` (`dang_giao`)
  4. `Chờ duyệt trả hàng` (`yeu_cau_tra_hang`)
  5. `Hoàn thành` (`hoan_thanh`)
  6. `Đã hủy / Đã trả` (`da_huy`, `tra_hang`, `tu_choi_tra_hang`)
- **Hỗ trợ URL Query Param `?tab=...`**: Tự động chọn đúng tab khi đi từ Action Center ở `/seller/tong-quan`.
- **Thanh tìm kiếm tức thì**: Tìm theo `Mã đơn hàng`, `Tên khách hàng` hoặc `Số điện thoại`.
- **Modal Chi Tiết Đơn & In Phiếu Giao Hàng**: Xem đầy đủ danh sách sản phẩm, địa chỉ giao nhận, ghi chú khách, bóc tách tiền hàng / hoa hồng sàn / thực nhận của shop, và nút **"In Phiếu Giao Hàng"** (mở print view sạch đẹp).
- **Chặn chuyển trạng thái sai luồng**: Không cho phép chuyển từ `hoan_thanh`, `da_huy`, `tra_hang` quay ngược về `cho_xu_ly` hoặc `dang_giao` (cả trên UI lẫn `DoiTrangThaiAsync`).

**Acceptance Scenarios**:
1. **Given** shop có 15 đơn thuộc các trạng thái khác nhau, **When** chủ shop bấm tab `Chờ xác nhận` hoặc gõ số điện thoại khách, **Then** bảng lọc đúng các đơn thỏa mãn và badge trên tab hiển thị chính xác số lượng.
2. **Given** chủ shop bấm "Xem chi tiết / Phiếu giao" trên một đơn hàng, **When** modal mở ra, **Then** hiển thị đầy đủ sản phẩm, tiền thực nhận sau hoa hồng và nút in phiếu giao hàng.
3. **Given** đơn hàng đã `hoan_thanh` hoặc `da_huy`, **When** gọi `DoiTrangThaiAsync` cố chuyển ngược về `cho_xu_ly`, **Then** Backend ném `UserFriendlyException` từ chối.

---

### User Story 3 - Admin Giám Sát Đơn Hàng Toàn Sàn (`/admin/don-hang`) (Priority: P2) [Đã hoàn thành]
Admin truy cập `/admin/don-hang` để tra cứu, lọc và giám sát toàn bộ đơn hàng của tất cả gian hàng trên sàn.

---

## Requirements & Backend Integration
- **FR-001**: API ABP `IDonHangAppService`: `GetDonHangTongByNguoiDungAsync`, `GetMyStoreOrdersAsync`, `GetPagedListAsync`, `DoiTrangThaiAsync`, `HuyDonHangAsync`, `XacNhanDaNhanHangAsync`.
- **FR-002**: `DonHangAppService.DoiTrangThaiAsync` chặn chuyển trạng thái ngược từ đơn đã đóng (`hoan_thanh`, `da_huy`, `tra_hang`).
- **FR-003**: `SellerDonHangComponent` dùng Angular Signals (`computed` filter theo tab + từ khóa + queryParam `tab`), bổ sung Modal Chi tiết & In phiếu giao hàng.

## Mở rộng KDExpress · Chưa nghiệm thu

Tách trạng thái đơn, vận chuyển, thanh toán, COD, đối soát và trả hàng. Hiển thị hành trình có thời gian, lần giao và nhánh hoàn. Khách chỉ đọc sự kiện công khai của mình.

[Mục 01](../../docs/kdexpress-checklist.md#k01) · [Mục 02](../../docs/kdexpress-checklist.md#k02) · [Các việc cần làm](tasks.md)

<!-- CURRENT-BASELINE-2026-12-31 -->
## Bản cập nhật đối chiếu mã nguồn ngày 31/12/2026

**RM-006 — Đơn hàng**

Đơn tổng giữ phương thức thanh toán, đơn con giữ shop và vận đơn. COD, KDpay, ChuyenKhoan. VietQR hiện là xác nhận mô phỏng của chính buyer, không admin duyệt. Chấp nhận đơn cũ DangXuLy còn chờ xử lý.

Nguồn đối chiếu trong aspnet-core/src/testtttt88 hoặc Angular
Domain/DonHangs; Application/DonHangs

Phần cập nhật này thay thế nội dung cũ mâu thuẫn về nghiệp vụ. Các kịch bản còn phù hợp phía trên được giữ lại. Trạng thái thực hiện cần đối chiếu code và kiểm thử, không suy ra nghiệm thu toàn hệ thống từ nhãn Completed hoặc Chưa nghiệm thu cũ. Quy tắc xuyên phân hệ và hướng chuyển Java nằm tại [README](../../README.md).
