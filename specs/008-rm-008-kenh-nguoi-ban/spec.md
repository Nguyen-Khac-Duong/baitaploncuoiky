# Feature Specification: RM-008 — Kênh Người Bán & Quản Lý Gian Hàng (Seller Center)

**Feature Branch**: `008-rm-008-kenh-nguoi-ban`  
**Updated**: 2026-11-27 (Completed v2 Seller Upgrade)  
**Status**: Completed  
**Roadmap ID**: [RM-008](../../docs/roadmap.md#rm-008--kênh-người-bán--quản-lý-gian-hàng-seller-wave-1)  
**Input**: Không gian vận hành chuyên sâu cho Chủ Gian Hàng (Seller Center): từ mở shop, nhắc việc tổng quan, quản lý kho hàng thông minh, voucher, cài đặt đến ràng buộc chặt chẽ khi gian hàng bị khóa/tạm ngưng.

---

## User Scenarios & Testing

### User Story 1 - Đăng Ký Mở Gian Hàng & Tự Động Liên Kết Ví KDpay (Priority: P1) [Đã hoàn thành]
Người dùng đã có tài khoản truy cập `/seller/dang-ky` để đăng ký mở gian hàng với tên shop, mô tả, địa chỉ kho, hotline. Khi mở shop thành công, hệ thống tự động tạo `ViCuaHang` và tự động kích hoạt liên kết `ViKDpay` nếu tài khoản chưa kích hoạt ví.

**Acceptance Scenarios**:
1. **Given** người dùng hợp lệ truy cập `/seller/dang-ky`, **When** điền thông tin shop và nhấn "Đăng ký mở shop", **Then** tạo `CuaHang`, tạo `ViCuaHang` và gọi `ViKDpayManager.KichHoatViAsync(..., tuDongTuShop: true)`.
2. **Given** gian hàng đã tồn tại, **When** người bán truy cập `/seller`, **Then** `sellerGuard` nhận diện shop sở hữu và điều hướng vào `/seller/tong-quan`.

---

### User Story 2 - Bảng Điều Khiển Nhắc Việc Thông Minh (`/seller/tong-quan`) (Priority: P1) [Nâng cấp v2]
Chủ shop truy cập `/seller/tong-quan` không chỉ xem số liệu tĩnh mà phải thấy ngay **Khối "Việc Cần Làm Ngay" (Action Center)** để xử lý công việc hàng ngày nhanh nhất:
- Thẻ **Đơn chờ xác nhận**: Hiển thị số đơn `cho_xu_ly`. Bấm vào điều hướng thẳng tới `/seller/don-hang?tab=cho_xu_ly`.
- Thẻ **Yêu cầu trả hàng**: Hiển thị số đơn `yeu_cau_tra_hang`. Bấm vào điều hướng thẳng tới `/seller/don-hang?tab=yeu_cau_tra_hang`.
- Thẻ **Sản phẩm sắp hết / hết kho**: Hiển thị số sản phẩm có `SoLuongTon <= 5`. Bấm vào điều hướng thẳng tới `/seller/san-pham?filter=low_stock`.
- Hiển thị **Top sản phẩm bán chạy** của Shop và doanh thu thực nhận (sau hoa hồng sàn).

**Acceptance Scenarios**:
1. **Given** shop có 2 đơn `cho_xu_ly`, 1 đơn `yeu_cau_tra_hang` và 3 sản phẩm tồn kho `<= 5`, **When** chủ shop mở `/seller/tong-quan`, **Then** khối "Việc Cần Làm Ngay" hiển thị đúng 3 con số `2`, `1`, `3`.
2. **Given** chủ shop bấm vào thẻ "Đơn chờ xác nhận", **When** điều hướng sang `/seller/don-hang?tab=cho_xu_ly`, **Then** màn hình đơn hàng tự động mở đúng tab `Chờ xác nhận`.

---

### User Story 3 - Quản Lý Kho Hàng & Sản Phẩm Chuyên Sâu (`/seller/san-pham`) (Priority: P1) [Nâng cấp v2]
Chủ shop quản lý độc lập kho hàng của mình với đầy đủ công cụ lọc, tìm kiếm và cảnh báo tồn kho:
- **Thanh tìm kiếm**: Tìm tức thì theo tên sản phẩm.
- **Lọc theo Danh mục**: Dropdown chọn ngành hàng.
- **Lọc nhanh theo Trạng thái tồn kho** (hỗ trợ đọc `?filter=low_stock` từ URL):
  - `Tất cả`
  - `Còn hàng (> 5)` (badge xanh)
  - `Sắp hết hàng (1 - 5)` (badge cam)
  - `Hết hàng (0)` (badge đỏ)
- **Cập nhật nhanh tồn kho**: Cho phép tăng/giảm hoặc nhập nhanh số lượng tồn kho ngay trên dòng sản phẩm (hoặc modal sửa nhanh) mà không cần mở lại toàn bộ form chỉnh sửa sản phẩm.
- **Toàn vẹn dữ liệu**: Mọi thao tác thêm/sửa/xóa đều kiểm tra `ChuSoHuuId == CurrentUser.Id` ở Backend; xóa sản phẩm dùng Soft Delete (`IsDeleted = true`).

**Acceptance Scenarios**:
1. **Given** shop có 10 sản phẩm trong đó 2 sản phẩm có `SoLuongTon = 0` và 1 sản phẩm `SoLuongTon = 3`, **When** chọn lọc `Sắp hết / Hết hàng`, **Then** bảng chỉ hiển thị đúng 3 sản phẩm đó kèm tag màu cảnh báo.
2. **Given** chủ shop bấm cập nhật nhanh tồn kho từ `0` lên `20`, **When** lưu thành công, **Then** tồn kho cập nhật ngay ở DB và sản phẩm có thể đặt mua lại trên `/cua-hang`.

---

### User Story 4 - Ràng Buộc Nghiệp Vụ Khi Gian Hàng Bị Khóa / Chưa Duyệt (`TrangThai != DangHoatDong`) (Priority: P1) [Nâng cấp v2]
Khi Platform Admin khóa hoặc tạm ngưng gian hàng (`TamKhoa`) hoặc shop chưa được duyệt (`ChoDuyet`), hệ thống phải tự động bảo vệ người mua và chặn giao dịch mới:
- **Ẩn khỏi Sàn (`/cua-hang`)**: Các sản phẩm thuộc shop có `TrangThai != "DangHoatDong"` **không được hiển thị** trên danh sách sản phẩm công khai của sàn.
- **Trang Storefront (`/shop/:slug`)**: Hiển thị thông báo trạng thái *"Gian hàng hiện đang tạm ngưng hoạt động"* và ẩn nút thêm vào giỏ hàng.
- **Chặn đặt hàng ở Backend (`TaoDonHangTongAsync`)**: Nếu trong giỏ hàng cũ của khách có sản phẩm thuộc shop vừa bị khóa, Backend bắt buộc ném `UserFriendlyException` thông báo shop đã tạm ngưng.
- **Cảnh báo trong `/seller/*`**: Hiển thị banner cảnh báo đỏ trên đầu Kênh Người Bán nêu rõ shop đang bị tạm khóa và khóa nút đăng bán sản phẩm mới.

**Acceptance Scenarios**:
1. **Given** Admin bấm "Tạm khóa" shop `DHShop` tại `/admin/gian-hang`, **When** khách truy cập `/cua-hang`, **Then** toàn bộ sản phẩm của `DHShop` tự động ẩn khỏi danh sách sàn.
2. **Given** khách đã thêm sản phẩm của `DHShop` vào giỏ hàng từ trước khi shop bị khóa, **When** khách bấm Đặt hàng tại `/thanh-toan`, **Then** `TaoDonHangTongAsync` ném `UserFriendlyException` chặn tạo đơn.
3. **Given** chủ shop đang bị khóa đăng nhập vào `/seller/san-pham`, **When** tải trang, **Then** thấy banner cảnh báo gian hàng đang tạm khóa và không thể đăng sản phẩm mới.

---

### User Story 5 - Quản Lý Khuyến Mãi Voucher & Cài Đặt Gian Hàng (Priority: P2) [Đã hoàn thành]
Chủ shop tạo/tắt các mã giảm giá riêng của shop tại `/seller/voucher` và cập nhật thông tin ngân hàng thụ hưởng, hotline, banner, mô tả tại `/seller/cai-dat`.

---

## Requirements & Backend Integration
- **FR-001**: Phân hệ `/seller/*` dùng `KhungSellerComponent` bảo vệ bởi `sellerGuard` và hiển thị banner cảnh báo nếu `cuaHang.trangThai !== 'DangHoatDong'`.
- **FR-002**: `SanPhamAppService.GetListAsync` (khi gọi từ public `/cua-hang`) lọc bỏ các sản phẩm thuộc `CuaHang` có `TrangThai != CuaHang.TrangThaiDangHoatDong`; bổ sung API `CapNhatTonKhoNhanhAsync(Guid id, int soLuongTon)` kiểm tra chủ shop sở hữu.
- **FR-003**: `DonHangAppService.TaoDonHangTongAsync` kiểm tra `shop.TrangThai == CuaHang.TrangThaiDangHoatDong` trước khi cho phép tạo đơn.
- **FR-004**: `DonHangAppService.GetThongKeMyStoreAsync` trả về thêm các bộ đếm cho Action Center (`DonChoXacNhan`, `DonYeuCauTraHang`, `SanPhamSapHet`).
- **FR-005**: Frontend `SellerTongQuanComponent` và `SellerSanPhamComponent` dùng Angular 18 Signals (`computed` filter theo tên, danh mục, mức tồn kho, query params).

## Mở rộng KDExpress · Chưa nghiệm thu

Shop khai địa chỉ lấy và trả, báo sẵn sàng, bàn giao và xác nhận nhận hoàn. Hiển thị hành trình, tài chính, hoạt động và khiếu nại bảng kê.

[Mục 03](../../docs/kdexpress-checklist.md#k03) · [Mục 05](../../docs/kdexpress-checklist.md#k05) · [Mục 08](../../docs/kdexpress-checklist.md#k08) · [Mục 10](../../docs/kdexpress-checklist.md#k10) · [Các việc cần làm](tasks.md)

<!-- CURRENT-BASELINE-2026-12-31 -->
## Bản cập nhật đối chiếu mã nguồn ngày 31/12/2026

**RM-008 — Kênh người bán**

Owner quản lý sản phẩm, đơn, voucher, đánh giá, nhân viên, ví và cài đặt. Nhân viên không xem tài chính. Shop nhận tiền qua đối soát với sàn, KDExpress không chi thẳng ví shop.

Nguồn đối chiếu trong aspnet-core/src/testtttt88 hoặc Angular
angular/src/app/seller; Application/CuaHangs

Phần cập nhật này thay thế nội dung cũ mâu thuẫn về nghiệp vụ. Các kịch bản còn phù hợp phía trên được giữ lại. Trạng thái thực hiện cần đối chiếu code và kiểm thử, không suy ra nghiệm thu toàn hệ thống từ nhãn Completed hoặc Chưa nghiệm thu cũ. Quy tắc xuyên phân hệ và hướng chuyển Java nằm tại [README](../../README.md).
