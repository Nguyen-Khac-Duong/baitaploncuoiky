
# Roadmap Build — Hệ thống Quản lý Cửa hàng & Bán hàng trực tuyến Đa Gian Hàng (testtttt88)

**Mục tiêu**: Thứ tự build, chuẩn hóa kiến trúc và hoàn thiện toàn bộ phân hệ của sàn thương mại điện tử đa gian hàng (Multi-vendor Marketplace) tích hợp Cổng Ví Điện Tử KDpay.  
**Cập nhật**: 2026-12-08  
**Trạng thái item**: `chưa` (mặc định) / `đang` / `xong`.

> **Nguồn liệt-kê-được**: [`angular/src/app/app.routes.ts`](../angular/src/app/app.routes.ts).  
> Đơn vị "màn/chức năng" = 1 route leaf hoặc phân hệ tương ứng với 1 view/màn hình người dùng, người bán, đối tác vận chuyển hoặc admin. Luật gộp: các dialog modal/form tạo-sửa gộp chung vào màn quản lý danh sách của thực thể; route chuyển hướng dedup vào item cha.  
> Tổng **18 phân hệ (RM-001 đến RM-018)**; các route khung (`/`, `/seller`, `/admin`) đóng vai trò container/layout gộp vào shared; `/vi-kdpay`, `/van-chuyen`, `/shipper` là các cổng độc lập cấp root.  
>  
> **Chiến lược đã chốt**:  
> 1. **Granularity**: Chia theo từng màn hình tương tác người dùng (Khách mua, Người bán, Admin sàn, Auth, Cổng Ví KDpay, Trợ lý ảo AI). Form tạo/sửa tích hợp trực tiếp trong màn danh sách hoặc modal.  
> 2. **Wave 0 = foundation**: Xác thực (Auth), Bảo vệ tuyến đường (RBAC Guards: `adminGuard`, `sellerGuard`, `khachHangGuard`), Khung giao diện dùng chung (Client Layout, Seller Layout, Admin Layout).  
> 3. **Ưu tiên**: Nghiệp vụ Cửa hàng & Quản lý Sản phẩm Wave 1; Giỏ hàng, Đơn hàng, Ví Escrow, Đổi trả, Đánh giá, Thông báo & Ví KDpay Wave 2; Báo cáo Thống kê, Quản trị sàn & Trợ lý ảo AI Wave 3.  
> 4. **Đánh số ID**: Bất biến từ `RM-001` đến `RM-014`, không dịch chuyển ID cũ.  
> 5. **Luật xử lý CRUD**: Giữ 1 item cho toàn bộ chu trình CRUD của cùng 1 màn hình.  
>  
> **Hạng mục NGOÀI nguồn** (tồn tại trong code ABP nhưng **không tạo item riêng**, parked):  
> - Các route phụ trợ ABP tích hợp sẵn: `/account`, `/identity`, `/tenant-management`, `/setting-management`, `/abp-home` — quản trị nền tảng của ABP Framework.  
>  
> **Cột `Spec`** = file đặc tả SỞ HỮU item trong `specs/`. Hiện **18/18 item có bộ tài liệu Spec-Kit đầy đủ**.  
> Tên thư mục quy chuẩn: `NNN-rm-NNN-<slug>`, `NNN` = mã RM của roadmap NÀY.

## Bảng tổng (thứ tự build)

| ID | Màn | Module | Wave | Phụ thuộc | Spec | Trạng thái |
|----|-----|--------|------|-----------|------|------------|
| RM-001 | Đăng nhập & Đăng ký | auth | 0 | N/A | [001-rm-001-dang-nhap](../specs/001-rm-001-dang-nhap/spec.md) | xong |
| RM-002 | Khung giao diện & Bộ lọc phân quyền | shared | 0 | RM-001 | [002-rm-002-khung-giao-dien](../specs/002-rm-002-khung-giao-dien/spec.md) | xong |
| RM-003 | Cửa hàng & Danh mục sản phẩm | client | 1 | RM-002 | [003-rm-003-cua-hang](../specs/003-rm-003-cua-hang/spec.md) | xong |
| RM-004 | Quản lý Sản phẩm (Admin CRUD) | admin | 1 | RM-002 | [004-rm-004-quan-ly-san-pham](../specs/004-rm-004-quan-ly-san-pham/spec.md) | xong |
| RM-005 | Giỏ hàng, Voucher & Đặt hàng Split Order | client | 2 | RM-003, RM-014 | [005-rm-005-gio-hang](../specs/005-rm-005-gio-hang/spec.md) | xong |
| RM-006 | Quản lý Đơn hàng & Đơn hàng của tôi | don-hang | 2 | RM-004, RM-005 | [006-rm-006-quan-ly-don-hang](../specs/006-rm-006-quan-ly-don-hang/spec.md) | xong |
| RM-007 | Tổng quan Báo cáo & Trợ lý ảo AI | tong-hop | 3 | RM-004, RM-006 | [007-rm-007-tong-quan-ai](../specs/007-rm-007-tong-quan-ai/spec.md) | xong |
| RM-008 | Kênh Người Bán & Quản Lý Gian Hàng | seller | 1 | RM-002 | [008-rm-008-kenh-nguoi-ban](../specs/008-rm-008-kenh-nguoi-ban/spec.md) | xong |
| RM-009 | Ví Doanh Thu & Đối Soát Escrow Shop | seller | 2 | RM-008, RM-006, RM-014 | [009-rm-009-vi-tien-escrow](../specs/009-rm-009-vi-tien-escrow/spec.md) | xong |
| RM-010 | Yêu Cầu Trả Hàng & Hoàn Tiền | don-hang | 2 | RM-006, RM-009, RM-014 | [010-rm-010-tra-hang-hoan-tien](../specs/010-rm-010-tra-hang-hoan-tien/spec.md) | xong |
| RM-011 | Đánh Giá & Nhận Xét Sản Phẩm | client | 2 | RM-003, RM-006 | [011-rm-011-danh-gia-san-pham](../specs/011-rm-011-danh-gia-san-pham/spec.md) | xong |
| RM-012 | Hệ Thống Thông Báo Đa Kênh Buyer & Seller | shared | 2 | RM-006, RM-011 | [012-rm-012-he-thong-thong-bao](../specs/012-rm-012-he-thong-thong-bao/spec.md) | xong |
| RM-013 | Quản Trị Hệ Thống Sàn (Admin) | admin | 3 | RM-002, RM-009, RM-014 | [013-rm-013-quan-tri-san-admin](../specs/013-rm-013-quan-tri-san-admin/spec.md) | xong |
| RM-014 | Cổng Ví Điện Tử KDpay & Rút Tiền 3 Tầng | kdpay | 2 | RM-001, RM-002 | [014-rm-014-vi-kdpay](../specs/014-rm-014-vi-kdpay/spec.md) | xong |
| RM-015 | Vận Đơn J&T & Xử Lý Đơn Hàng Loạt | don-hang | 3 | RM-006, RM-008 | [015-rm-015-van-don-hang-loat](../specs/015-rm-015-van-don-hang-loat/spec.md) | xong |
| RM-016 | Phân Quyền Nhân Viên Shop (Owner & Staff) | seller | 3 | RM-008, RM-009 | [016-rm-016-nhan-vien-shop](../specs/016-rm-016-nhan-vien-shop/spec.md) | xong |
| RM-017 | App Shipper ĐVVC (Mobile Simulator) | shipper | 3 | RM-015 | [017-rm-017-app-shipper](../specs/017-rm-017-app-shipper/spec.md) | xong |
| RM-018 | Phân Quyền 7 Vai Trò RBAC, Giám Sát Sàn & ĐVVC | shared | 3 | RM-013, RM-016, RM-017 | [018-rm-018-phan-quyen-giam-sat-san](../specs/018-rm-018-phan-quyen-giam-sat-san/spec.md) | xong |

---

## Chi tiết

### RM-001 — Đăng nhập & Đăng ký (auth, Wave 0)

- **Mô tả**: Màn hình đăng nhập tài khoản và đăng ký tài khoản khách hàng mới; lưu phiên làm việc (OpenIddict JWT/Local state), tự động tải `CuaHang` sở hữu nếu có và phân định vai trò Admin / Seller / Khách hàng.
- **Nguồn**: `angular/src/app/auth/dang-nhap/dang-nhap.component.ts` (route: `/dang-nhap`, `/dang-ky`)
- **Thực thể/CRUD**: `IdentityUser` — Đăng nhập, Đăng ký, Đăng xuất, Lưu Token.
- **Backend**: ABP Account / Identity Service tích hợp sẵn qua OpenIddict.
- **Phụ thuộc**: N/A
- **Spec**: `specs/001-rm-001-dang-nhap/spec.md`
- **Trạng thái**: xong
- **Nợ phát sinh**:
  - (trống)

---

### RM-002 — Khung giao diện & Bộ lọc phân quyền (shared, Wave 0)

- **Mô tả**: Bộ layout chuẩn gồm Khung khách hàng (`KhungKhachHangComponent`), Khung người bán (`KhungSellerComponent`) và Khung quản trị (`KhungChinhComponent`), tách riêng route `/vi-kdpay` làm Cổng Ví độc lập cấp root, kèm bộ lọc phân quyền (`adminGuard`, `sellerGuard`, `khachHangGuard`).
- **Nguồn**: `angular/src/app/client/layout/khung-khach-hang.component.ts`, `angular/src/app/seller/layout/khung-seller.component.ts`, `angular/src/app/admin/layout/khung-chinh.component.ts`, `angular/src/app/he-thong/bao-ve/xac-thuc.guard.ts`
- **Thực thể/CRUD**: `GiaoDienState`, `PhienDangNhap` — Quản lý trạng thái đăng nhập, menu điều hướng và phân quyền theo vai trò.
- **Backend**: ABP Authorization & Permissions API.
- **Phụ thuộc**: RM-001
- **Spec**: `specs/002-rm-002-khung-giao-dien/spec.md`
- **Trạng thái**: xong
- **Nợ phát sinh**:
  - (trống)

---

### RM-003 — Cửa hàng & Danh mục sản phẩm (client, Wave 1)

- **Mô tả**: Màn hình danh mục sản phẩm đa gian hàng: Xem lưới sản phẩm toàn sàn kèm badge gian hàng sở hữu, lọc danh mục, tìm kiếm, xem trang riêng từng Shop (`/shop/:slug`), và trang chi tiết sản phẩm (`/san-pham/:id`) tích hợp Tab đánh giá thực tế và số sao trung bình.
- **Nguồn**: `angular/src/app/client/cua-hang/cua-hang.component.ts`, `angular/src/app/client/chi-tiet-san-pham/chi-tiet-san-pham.component.ts`, `angular/src/app/client/chi-tiet-shop/chi-tiet-shop.component.ts`
- **Thực thể/CRUD**: `SanPham`, `DanhGiaSanPham` — Danh sách (List), Tìm kiếm (Search), Lọc danh mục (Filter), Chi tiết & Xem đánh giá.
- **Backend**: `ISanPhamAppService`, `IDanhGiaAppService`.
- **Phụ thuộc**: RM-002
- **Spec**: `specs/003-rm-003-cua-hang/spec.md`
- **Trạng thái**: xong
- **Nợ phát sinh**:
  - (trống)

---

### RM-004 — Quản lý Sản phẩm Admin (admin, Wave 1)

- **Mô tả**: Màn hình quản trị sản phẩm dành cho Admin sàn: Quản lý toàn bộ danh mục sản phẩm sàn, phân trang, thêm mới sản phẩm, sửa thông tin, điều chỉnh tồn kho, phân bổ gian hàng (`CuaHangId`) và xóa an toàn (Soft Delete).
- **Nguồn**: `angular/src/app/admin/san-pham/san-pham.component.ts` (route: `/admin/san-pham`)
- **Thực thể/CRUD**: `SanPham` — Create, Read, Update, Delete (Full Audited).
- **Backend**: `ISanPhamAppService`, `SanPhamManager` và `testtttt88DbContext`.
- **Phụ thuộc**: RM-002
- **Spec**: `specs/004-rm-004-quan-ly-san-pham/spec.md`
- **Trạng thái**: xong
- **Nợ phát sinh**:
  - (trống)

---

### RM-005 — Giỏ hàng, Voucher & Đặt hàng Split Order (client, Wave 2)

- **Mô tả**: Quản lý giỏ hàng đa gian hàng (`/gio-hang`) và trang thanh toán (`/thanh-toan`): Chặn Admin đặt mua & chặn Chủ shop tự mua sản phẩm của chính mình; hỗ trợ áp dụng đồng thời Voucher Shop + Voucher Sàn; 3 phương thức thanh toán (**COD**, **VietQR**, **Ví KDpay**); tách 1 Đơn tổng (`DonHangTong`) thành các Đơn con (`DonHang`) theo từng Shop và đưa tiền vào quỹ bảo chứng tạm giữ Escrow.
- **Nguồn**: `angular/src/app/client/gio-hang/gio-hang.component.ts`, `angular/src/app/client/thanh-toan/thanh-toan.component.ts` (route: `/gio-hang`, `/thanh-toan`)
- **Thực thể/CRUD**: `MonGioHang`, `DonHangTong`, `DonHang`, `ChiTietDonHang`, `Voucher` — Thêm, Bớt, Áp Voucher, Tách đơn con theo shop, Thanh toán KDpay/VietQR/COD, Tạm giữ Escrow.
- **Backend**: `IDonHangAppService.TaoDonHangTongAsync`, `XacNhanThanhToanVietQrAsync`, `ViKDpayManager.ThanhToanDonHangAsync`, `ViCuaHangManager.GhiNhanDonHangMoiAsync`.
- **Phụ thuộc**: RM-003, RM-014
- **Spec**: `specs/005-rm-005-gio-hang/spec.md`
- **Trạng thái**: xong
- **Nợ phát sinh**:
  - (trống)

---

### RM-006 — Quản lý Đơn hàng & Đơn hàng của tôi (don-hang, Wave 2)

- **Mô tả**: Vòng đời đơn hàng đa cấp: Khách hàng theo dõi tại `/don-hang-cua-toi` (chỉ tự hủy khi đơn ở trạng thái `cho_xu_ly`; chặn tự hủy khi `dang_giao`; xác nhận đã nhận hàng khi `dang_giao` để quyết toán Escrow; gửi Yêu cầu trả hàng trong 7 ngày và Đánh giá 1-5★); Người bán quản lý đơn của shop tại `/seller/don-hang`; Admin giám sát toàn sàn tại `/admin/don-hang`.
- **Nguồn**: `angular/src/app/admin/don-hang/don-hang.component.ts`, `angular/src/app/seller/don-hang/seller-don-hang.component.ts`, `angular/src/app/client/don-hang-cua-toi/don-hang-cua-toi.component.ts`
- **Thực thể/CRUD**: `DonHang`, `ChiTietDonHang` — Tra cứu danh sách, Đổi trạng thái, Hủy đơn hoàn tiền Ví KDpay, Xác nhận nhận hàng quyết toán Escrow, Gửi yêu cầu hoàn trả.
- **Backend**: `IDonHangAppService`, `DonHangManager`, `ViCuaHangManager`, `ViKDpayManager`.
- **Phụ thuộc**: RM-004, RM-005
- **Spec**: `specs/006-rm-006-quan-ly-don-hang/spec.md`
- **Trạng thái**: xong
- **Nợ phát sinh**:
  - (trống)

---

### RM-007 — Tổng quan Báo cáo & Trợ lý ảo AI (tong-hop, Wave 3)

- **Mô tả**: Dashboard phân tích chỉ số kinh doanh toàn sàn (doanh thu, đơn hàng, sản phẩm cảnh báo hết kho) kết hợp hộp thoại Chatbot AI Gemini tư vấn sản phẩm trực quan.
- **Nguồn**: `angular/src/app/admin/tong-quan/tong-quan.component.ts`, `angular/src/app/components/chat-bot/chat-bot.component.ts`
- **Thực thể/CRUD**: `ThongKeDashboard`, `GeminiChatSession` — Đọc thống kê và tương tác Google Gemini AI.
- **Backend**: `DonHangAppService.GetThongKeDashboardAsync`, Service Gemini Frontend (`gemini.service.ts`).
- **Phụ thuộc**: RM-004, RM-006
- **Spec**: `specs/007-rm-007-tong-quan-ai/spec.md`
- **Trạng thái**: xong
- **Nợ phát sinh**:
  - (trống)

---

### RM-008 — Kênh Người Bán & Quản Lý Gian Hàng (seller, Wave 1)

- **Mô tả**: Phân hệ Kênh Người Bán (Seller Center) chuyên biệt: Đăng ký mở shop (`/seller/dang-ky` — tự động kích hoạt liên kết Ví KDpay nếu chưa có), Bảng điều khiển kinh doanh (`/seller/tong-quan`), Quản lý kho hàng shop (`/seller/san-pham`), Khuyến mãi & Voucher shop (`/seller/voucher`) và Cài đặt thông tin shop (`/seller/cai-dat`).
- **Nguồn**: `angular/src/app/seller/` (layout: `KhungSellerComponent`, route: `/seller/*`)
- **Thực thể/CRUD**: `CuaHang`, `SanPham`, `Voucher` — Đăng ký, Cập nhật thông tin, Quản lý kho hàng và Voucher thuộc shop.
- **Backend**: `ICuaHangAppService`, `ISanPhamAppService`, `IVoucherAppService`.
- **Phụ thuộc**: RM-002
- **Spec**: `specs/008-rm-008-kenh-nguoi-ban/spec.md`
- **Trạng thái**: xong
- **Nợ phát sinh**:
  - (trống)

---

### RM-009 — Ví Doanh Thu & Đối Soát Escrow Shop (seller, Wave 2)

- **Mô tả**: Màn hình quản lý doanh thu gian hàng và đối soát Escrow (`/seller/vi-tien`): Theo dõi Số dư khả dụng (hợp nhất đồng bộ 2 chiều với Ví KDpay), Quỹ Tạm giữ Escrow (tách biệt hoàn toàn khỏi `SoDuDongBang` rút tiền), Đang chờ duyệt rút, Đã rút thành công và Ledger biến động. Mọi thao tác rút tiền của Chủ shop được điều hướng về Cổng Ví KDpay (`/vi-kdpay?returnUrl=/seller/vi-tien`) để tránh trùng lặp nghiệp vụ.
- **Nguồn**: `angular/src/app/seller/vi-tien/seller-vi-tien.component.ts`, `angular/src/app/admin/rut-tien/rut-tien.component.ts`
- **Thực thể/CRUD**: `ViCuaHang`, `GiaoDichVi`, `YeuCauRutTien` — Tạm giữ Escrow, Quyết toán doanh thu, Đồng bộ Ví KDpay, Đối soát Ledger.
- **Backend**: `ViCuaHangManager`, `IViCuaHangAppService`.
- **Phụ thuộc**: RM-008, RM-006, RM-014
- **Spec**: `specs/009-rm-009-vi-tien-escrow/spec.md`
- **Trạng thái**: xong
- **Nợ phát sinh**:
  - (trống)

---

### RM-010 — Yêu Cầu Trả Hàng & Hoàn Tiền (don-hang, Wave 2)

- **Mô tả**: Quy trình xử lý khiếu nại và đổi trả đơn hàng: Khách hàng gửi yêu cầu kèm lý do và ảnh bằng chứng tại `/don-hang-cua-toi` (trong thời hạn 7 ngày kể từ khi hoàn thành giao hàng); Người bán hoặc Admin tiếp nhận, kiểm tra và duyệt/từ chối tại `/seller/don-hang`. Tự động hoàn kho, trừ tiền ví shop và hoàn 100% tiền về Ví KDpay cho Buyer khi được duyệt.
- **Nguồn**: Modal hoàn trả tại `don-hang-cua-toi.component.ts`, Xử lý tại `seller-don-hang.component.ts`
- **Thực thể/CRUD**: `DonHang`, `ChiTietDonHang`, `ViKDpay` — `YeuCauTraHangAsync`, `XuLyTraHangAsync`, `HoanTienHuyDonAsync`.
- **Backend**: `DonHangAppService.YeuCauTraHangAsync`, `DonHangAppService.XuLyTraHangAsync`, `ViKDpayManager.HoanTienHuyDonAsync`.
- **Phụ thuộc**: RM-006, RM-009, RM-014
- **Spec**: `specs/010-rm-010-tra-hang-hoan-tien/spec.md`
- **Trạng thái**: xong
- **Nợ phát sinh**:
  - (trống)

---

### RM-011 — Đánh Giá & Nhận Xét Sản Phẩm (client, Wave 2)

- **Mô tả**: Hệ thống đánh giá trải nghiệm mua sắm: Khách hàng chấm điểm 1-5 sao, viết nhận xét và đính kèm ảnh thực tế sau khi nhận hàng (`/don-hang-cua-toi`); xem đánh giá công khai tại `/san-pham/:id`; Người bán phản hồi nhận xét tại `/seller/danh-gia`.
- **Nguồn**: Modal đánh giá tại `don-hang-cua-toi.component.ts`, Tab đánh giá tại `chi-tiet-san-pham.component.ts`, Quản lý tại `seller-danh-gia.component.ts`
- **Thực thể/CRUD**: `DanhGiaSanPham` — Tạo đánh giá, Xem danh sách theo sản phẩm, Shop phản hồi.
- **Backend**: `IDanhGiaAppService`, `DanhGiaManager`.
- **Phụ thuộc**: RM-003, RM-006
- **Spec**: `specs/011-rm-011-danh-gia-san-pham/spec.md`
- **Trạng thái**: xong
- **Nợ phát sinh**:
  - (trống)

---

### RM-012 — Hệ Thống Thông Báo Đa Kênh Buyer & Seller (shared, Wave 2)

- **Mô tả**: Hệ thống thông báo thời gian thực phân lập rạch ròi theo phân hệ (`doiTuong`: `buyer` / `seller`): Người mua nhận thông báo vận chuyển, giao hàng, nhắc đánh giá, phản hồi hoàn trả; Người bán nhận thông báo đơn mới cần đóng gói, đánh giá mới, yêu cầu hoàn tiền và tiền về ví.
- **Nguồn**: Dropdown chuông tại `KhungKhachHangComponent` và `KhungSellerComponent`
- **Thực thể/CRUD**: `ThongBao` — Lấy danh sách, Đếm chưa đọc, Đánh dấu đã đọc, Xóa thông báo theo phân hệ.
- **Backend**: `IThongBaoAppService`, `ThongBaoAppService`.
- **Phụ thuộc**: RM-006, RM-011
- **Spec**: `specs/012-rm-012-he-thong-thong-bao/spec.md`
- **Trạng thái**: xong
- **Nợ phát sinh**:
  - (trống)

---

### RM-013 — Quản Trị Hệ Thống Sàn (admin, Wave 3)

- **Mô tả**: Phân hệ quản trị nền tảng toàn diện dành cho Platform Admin: Quản lý cây danh mục sản phẩm sàn (`/admin/danh-muc`), Quản lý & duyệt danh sách gian hàng (`/admin/gian-hang`), Voucher sàn (`/admin/voucher`), Đối soát & duyệt lệnh rút tiền `>= 50tr` cho cả Chủ shop và Buyer thuần (`/admin/rut-tien`, tự động đồng bộ trạng thái về lịch sử KDpay), Phân quyền tài khoản (`/admin/tai-khoan`).
- **Nguồn**: `angular/src/app/admin/` (layout: `KhungChinhComponent`, route: `/admin/*`)
- **Thực thể/CRUD**: `DanhMuc`, `CuaHang`, `YeuCauRutTien`, `GiaoDichKDpay`, `Voucher`, `IdentityUser` — CRUD danh mục, Phê duyệt shop, Phê duyệt rút tiền & đồng bộ KDpay.
- **Backend**: `IDanhMucAppService`, `ICuaHangAppService`, `IViCuaHangAppService`, ABP Identity.
- **Phụ thuộc**: RM-002, RM-009, RM-014
- **Spec**: `specs/013-rm-013-quan-tri-san-admin/spec.md`
- **Trạng thái**: xong
- **Nợ phát sinh**:
  - (trống)

---

### RM-014 — Cổng Ví Điện Tử KDpay & Cơ Chế Rút Tiền 3 Tầng (kdpay, Wave 2)

- **Mô tả**: Cổng Ví Điện Tử bên thứ 3 độc lập (`/vi-kdpay`) hợp nhất 1 số dư khả dụng chung cho cả Buyer và Chủ shop: Kích hoạt ví tường minh (SĐT + tự đặt PIN 6 số), Đổi PIN / Quên PIN qua mật khẩu đăng nhập (khóa tạm 5 phút nếu sai 5 lần), Nạp tiền qua VietQR, Nhận hoàn tiền hủy/trả đơn, và **Cơ chế A — Rút tiền 3 tầng bảo mật với Stepper 3 bước**:
  - Hạn mức tự động trong ngày `< 10.000.000 đ`: PIN 6 số $\rightarrow$ Giải ngân tức thì.
  - Hạn mức tự động trong ngày `10.000.000 đ` đến `< 50.000.000 đ`: PIN 6 số + Email OTP thật qua Gmail SMTP $\rightarrow$ Giải ngân tức thì.
  - Lệnh `>= 50.000.000 đ` hoặc vượt hạn mức tự động `50.000.000 đ/ngày` (chống chia nhỏ `9.999.999 đ` / `49.999.999 đ`): PIN + Email OTP $\rightarrow$ Đóng băng chuyển Admin duyệt (`/admin/rut-tien`).
  - Phân trang lịch sử biến động (6 giao dịch/trang), hiển thị số tiền đang chờ Admin duyệt và badge trạng thái.
- **Nguồn**: `angular/src/app/client/vi-kdpay/vi-kdpay.component.ts`, `.html`, `.scss` (route độc lập: `/vi-kdpay`)
- **Thực thể/CRUD**: `ViKDpay`, `GiaoDichKDpay` — Kích hoạt, Quản lý PIN, Gửi Email OTP, Nạp tiền, Rút tiền 3 tầng, Phân trang lịch sử.
- **Backend**: `IViKDpayAppService`, `ViKDpayAppService`, `ViKDpayManager`, `SmtpSettings` (`appsettings.json`).
- **Phụ thuộc**: RM-001, RM-002
- **Spec**: `specs/014-rm-014-vi-kdpay/spec.md`
- **Trạng thái**: xong
- **Nợ phát sinh**:
  - (trống)

---

### RM-015 — Vận Đơn & Xử Lý Đơn Hàng Loạt (don-hang, Wave 3)

- **Mô tả**: Kết nối cấp mã vận đơn (`J&T Express`, `GHN`, `Viettel Post`), xử lý đơn hàng loạt ở Kênh Người Bán (`/seller/don-hang`), xuất file CSV gửi ĐVVC và in tem phiếu giao hàng chuẩn `CODE128`.
- **Nguồn**: `angular/src/app/seller/don-hang/seller-don-hang.component.ts`
- **Thực thể/CRUD**: `DonHang` (`MaVanDon`, `DonViVanChuyen`, `ThoiGianLayHang`).
- **Backend**: `DonHangAppService.TaoVanDonHangLoatAsync`, `TaoVanDonTuMaDonAsync`.
- **Phụ thuộc**: RM-006, RM-008
- **Spec**: `specs/015-rm-015-van-don-hang-loat/spec.md`
- **Trạng thái**: xong

---

### RM-016 — Phân Quyền Nhân Viên Shop `Owner` & `Staff` (seller, Wave 3)

- **Mô tả**: Tạo tài khoản phụ `ShopStaff` (`/seller/nhan-vien`), giới hạn phạm vi thao tác tại `/seller/*` qua `ownerGuard`, ghi nhận `NguoiXuLy` và nhật ký hoạt động `NhatKyHoatDongShop`, thống kê hiệu suất nhân viên.
- **Nguồn**: `angular/src/app/seller/nhan-vien/seller-nhan-vien.component.ts`, `angular/src/app/he-thong/bao-ve/xac-thuc.guard.ts`
- **Thực thể/CRUD**: `NhanVienCuaHang`, `NhatKyHoatDongShop`.
- **Backend**: `NhanVienCuaHangAppService`, `NhatKyHoatDongShopManager`, `CuaHangAppService`.
- **Phụ thuộc**: RM-008, RM-009
- **Spec**: `specs/016-rm-016-nhan-vien-shop/spec.md`
- **Trạng thái**: xong

---

### RM-017 — KDExpress Portal (`/van-chuyen`) & App Shipper Mobile (`/shipper`) (shipper, Wave 3)

- **Mô tả**: Tách quyền ĐVVC 2 cấp (`CarrierLead` và `CarrierShipper`): Web Trưởng Bưu Cục import CSV cấp mã vận đơn, quản lý đội ngũ và điều phối Shipper, in tem `CODE128`; App Shipper Mobile 4 tab quét mã vạch `html5-qrcode`, chụp ảnh POD khi giao thành công, báo giao thất bại/hoàn hàng và nộp tiền mặt COD.
- **Nguồn**: `angular/src/app/van-chuyen/van-chuyen-portal.component.ts`, `angular/src/app/van-chuyen/shipper-app.component.ts`
- **Thực thể/CRUD**: `NhanVienVanChuyen`, `DonHang` (`ShipperId`, `TenShipper`, `AnhPOD`, `DaNopCod`, `GhiChuVanChuyen`).
- **Backend**: `NhanVienVanChuyenAppService`, `DonHangAppService` (`GetShipperOrdersAsync`, `QuetLayHangAsync`, `XuLyWebhookVanChuyenAsync`, `NopTienCodAsync`).
- **Phụ thuộc**: RM-015
- **Spec**: `specs/017-rm-017-app-shipper/spec.md`
- **Trạng thái**: xong

---

### RM-018 — Phân Quyền 7 Vai Trò RBAC, Giám Sát Sàn & Đối Tác ĐVVC (shared, Wave 3)

- **Mô tả**: Chuẩn hóa tách quyền Platform Admin (chỉ duyệt/gỡ/khôi phục sản phẩm vi phạm thay vì sửa hàng của Shop, giám sát toàn bộ đơn hàng kèm Timeline `NhatKyHoatDongShop` và bộ lọc gian hàng, quản lý & khóa/mở tài khoản ĐVVC tại `/admin/van-chuyen`), đồng thời phủ **47/47 unit spec Angular** gồm đầy đủ ma trận kiểm thử 7 vai trò (`xac-thuc.guard.spec.ts`, `xac-thuc.service.spec.ts`, `seller-state.service.spec.ts`, `xac-thuc.interceptor.spec.ts`, `thong-bao.service.spec.ts`, `gemini.service.spec.ts`).
- **Nguồn**: `angular/src/app/admin/van-chuyen/admin-van-chuyen.component.ts`, `angular/src/app/admin/san-pham/san-pham.component.ts`, `angular/src/app/admin/don-hang/don-hang.component.ts`, `angular/src/app/he-thong/bao-ve/xac-thuc.guard.spec.ts`, `angular/src/app/he-thong/dich-vu/xac-thuc.service.spec.ts`
- **Thực thể/CRUD**: `NhatKyHoatDongShop`, `NhanVienVanChuyen`, `SanPham`, `DonHang`, `CuaHang`.
- **Backend**: `SanPhamAppService` (`GetAdminAllListAsync`, `KhoiPhucSanPhamAsync`, chặn Admin `UpdateAsync`), `DonHangAppService` (`GetAdminFinancialSummaryAsync`, `GetNhatKyDonHangAsync`), `NhanVienVanChuyenAppService` (`GetAllCarriersForAdminAsync`, `AdminToggleCarrierStatusAsync`).
- **Phụ thuộc**: RM-013, RM-016, RM-017
- **Spec**: `specs/018-rm-018-phan-quyen-giam-sat-san/spec.md`
- **Trạng thái**: xong

## Nâng cấp KDExpress · cập nhật RM cũ và thêm RM-019 đến RM-022

[Điểm tiếp tục và bảng phân công theo RM](kdexpress-handoff.md) · [Checklist nghiệp vụ và nghiệm thu](kdexpress-checklist.md)

Trạng thái hoàn thành ở trên áp dụng cho phạm vi cũ. Tiến độ nâng cấp được theo dõi riêng trong checklist.

### RM-019 — Bảng giá và báo giá vận chuyển

Lead quản lý giá. Shop cung cấp dữ liệu kiện. Checkout nhận báo giá, không sửa đơn giá. RM-005 quản lý giỏ và xác nhận đặt hàng.

[Đặc tả](../specs/019-rm-019-bang-gia-cuoc/spec.md) · [Công việc](../specs/019-rm-019-bang-gia-cuoc/tasks.md) · Chưa nghiệm thu

### RM-020 — Kho bưu cục và bàn giao kiện

Bưu cục kiểm nhận. Nhân viên lấy, giao hoặc trả shop ký nhận kiện được giao. RM-015 quản lý mã vận đơn, RM-017 quản lý nhiệm vụ.

[Đặc tả](../specs/020-rm-020-kho-buu-cuc/spec.md) · [Công việc](../specs/020-rm-020-kho-buu-cuc/tasks.md) · Chưa nghiệm thu

### RM-021 — Quỹ COD và công nợ nhân viên

Shipper lập phiếu. Người kiểm đếm độc lập duyệt khoản thực nhận. RM-017 hiển thị phiếu cá nhân. RM-022 đọc số đã thu đủ.

[Đặc tả](../specs/021-rm-021-quy-cod/spec.md) · [Công việc](../specs/021-rm-021-quy-cod/tasks.md) · Chưa nghiệm thu

### RM-022 — Phiên đối soát KDExpress, Shop và sàn

Bưu cục lập phiên, Shop đối chiếu, sàn giám sát và xác nhận phần liên quan. RM-009 quản lý ví Shop, RM-014 xử lý chuyển tiền. Không cần tạo ví Admin.

[Đặc tả](../specs/022-rm-022-doi-soat-ba-ben/spec.md) · [Công việc](../specs/022-rm-022-doi-soat-ba-ben/tasks.md) · Chưa nghiệm thu
