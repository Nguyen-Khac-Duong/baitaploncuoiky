# Tasks: RM-008 — Kênh Người Bán & Quản Lý Gian Hàng

**Input**: `/specs/008-rm-008-kenh-nguoi-ban/` | **Status**: Completed (v2 Upgrade) | **Branch**: `008-rm-008-kenh-nguoi-ban`

---

## Phase 1: Nền tảng Seller Center (Đã hoàn thành)
- [x] T001 Cài đặt `CuaHangAppService` đăng ký mở shop, tạo `ViCuaHang` và tự động liên kết `ViKDpay`.
- [x] T002 Xây dựng `SellerStateService` và `sellerGuard` bảo vệ phân hệ `/seller/*`.
- [x] T003 Hoàn thiện `SellerVoucherComponent` và `SellerCaiDatComponent`.

## Phase 2: Ràng buộc Shop bị khóa (`TamKhoa`) — Backend & Frontend (v2)
- [x] T004 [Backend] Trong `SanPhamAppService.GetListAsync` (hoặc endpoint public catalog), chỉ trả về sản phẩm của `CuaHang` có `TrangThai == DangHoatDong`.
- [x] T005 [Backend] Trong `DonHangAppService.TaoDonHangTongAsync`, kiểm tra tất cả gian hàng trong đơn phải ở trạng thái `DangHoatDong`, nếu bị `TamKhoa` ném `UserFriendlyException`.
- [x] T006 [Frontend] Trong `KhungSellerComponent` & `SellerSanPhamComponent`, hiển thị banner cảnh báo nếu shop đang `TamKhoa` và vô hiệu hóa nút thêm sản phẩm mới.
- [x] T007 [Frontend] Trong `ChiTietShopComponent` (`/shop/:slug`), hiển thị thông báo tạm ngưng hoạt động nếu shop đang `TamKhoa`.

## Phase 3: Bảng điều khiển Nhắc việc Thông minh `/seller/tong-quan` (v2)
- [x] T008 [Backend] Bổ sung `DonChoXacNhan`, `DonYeuCauTraHang`, `SanPhamSapHet` vào `GetThongKeMyStoreAsync` (hoặc tính toán chuẩn xác).
- [x] T009 [Frontend] Thiết kế khối **"Việc Cần Làm Ngay (Action Center)"** trên `SellerTongQuanComponent` với link điều hướng `?tab=...` và `?filter=low_stock`.

## Phase 4: Quản lý Kho hàng chuyên sâu `/seller/san-pham` (v2)
- [x] T010 [Backend] Thêm API `ISanPhamAppService.CapNhatTonKhoNhanhAsync(Guid id, int soLuongTon)` kiểm tra quyền sở hữu `ChuSoHuuId == CurrentUser.Id`.
- [x] T011 [Frontend] Nâng cấp `SellerSanPhamComponent`: thêm ô tìm kiếm tên, lọc theo danh mục, lọc trạng thái kho (`Tất cả`, `Còn hàng`, `Sắp hết <= 5`, `Hết hàng = 0`), đọc `?filter=low_stock` từ URL và nút cập nhật nhanh tồn kho.


## KDExpress · Phạm vi bổ sung

- [ ] Shop khai địa chỉ lấy và trả, báo sẵn sàng, bàn giao và xác nhận nhận hoàn. Hiển thị hành trình, tài chính, hoạt động và khiếu nại bảng kê.
- [ ] Kiểm tra các ca nghiệm thu liên quan và cập nhật checklist chung. [Mục 03](../../docs/kdexpress-checklist.md#k03) · [Mục 05](../../docs/kdexpress-checklist.md#k05) · [Mục 08](../../docs/kdexpress-checklist.md#k08) · [Mục 10](../../docs/kdexpress-checklist.md#k10)

Đã thêm địa chỉ nhận hoàn riêng và lưu địa chỉ tại thời điểm đặt. Kiện được nhóm theo cửa hàng và điểm lấy. [Bằng chứng ngày 31/12](../../docs/kdexpress-checklist.md#kd3112).
