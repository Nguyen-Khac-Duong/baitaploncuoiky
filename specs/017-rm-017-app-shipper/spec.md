# Feature Specification: RM-017 — App Shipper ĐVVC (Mobile Simulator & Vận Hành Giao Nhận Độc Lập)

**Feature Branch**: `017-rm-017-app-shipper` | **RM ID**: `RM-017` | **Status**: Pending Approval

---

## 1. Bối cảnh & Vấn đề cần giải quyết
Hiện tại ở bản RM-015, các nút cập nhật trạng thái giao nhận (`Webhook: Đã Lấy Hàng`, `Giao Thành Công`, `Bom Hàng`) đang đặt trực tiếp trong màn hình của **Shop (`/seller/don-hang`)**. Điều này chưa đúng thực tế vì:
1. **Sai vai trò (Separation of Duties):** Chủ Shop/Nhân viên Shop không được phép tự bấm "Giao thành công" để tự quyết toán tiền Escrow về ví mình.
2. **Trải nghiệm thiếu trực quan:** Shipper J&T/GHN ngoài đời thao tác trên **điện thoại di động** (quét mã vận đơn khi lấy hàng, xem tiền thu hộ COD, xác nhận giao thành công hoặc báo lý do giao thất bại).

**Giải pháp RM-017:** Tách hoàn toàn quyền vận hành giao nhận sang một cổng **App Shipper ĐVVC (`/shipper`)** giao diện Mobile App (khung điện thoại), độc lập với Kênh Người Bán.

---

## 2. User Stories & Luồng Nghiệp Vụ

### US1 — Giao diện App Shipper trên điện thoại (`/shipper`) & Đăng nhập Giả lập
- **Truy cập:** Route độc lập `/shipper` (không dùng khung Seller hay Buyer), thiết kế dạng **Mobile App Simulator** (khung điện thoại ~430px căn giữa màn hình trên nền tối/xám nhẹ).
- **Màn hình Đăng nhập Shipper giả lập:**
  - Giao diện đăng nhập app tài xế ĐVVC (không cần tạo user DB phức tạp, lưu phiên giả lập ở `localStorage`): cho phép nhập tên/SĐT hoặc bấm chọn nhanh 1 trong 3 hồ sơ tài xế mẫu (`Nguyễn Văn Tài - J&T Express`, `Trần Minh Quân - GHN`, `Lê Hoàng Nam - Viettel Post`).
  - Sau khi vào app, hiển thị tên tài xế, ĐVVC đang trực và nút **Đăng xuất / Đổi tài xế**.
- **Thanh tìm / Quét mã vận đơn nhanh:** Ô nhập mã vận đơn (`JT...`, `GHN...`, `VTP...`) ở đầu màn hình để lọc nhanh hoặc mở ngay kiện hàng cần xử lý.

### US2 — Tab 1: Chờ Lấy Hàng (`cho_lay_hang`)
- Hiển thị danh sách các đơn hàng Shop đã lên vận đơn nhưng Shipper chưa đến lấy:
  - Mã vận đơn, Tên ĐVVC, Tên Shop & địa chỉ lấy hàng, danh sách sản phẩm tóm tắt.
- **Hành động:** Bấm nút **📦 Xác nhận đã lấy hàng** -> gọi API cập nhật sự kiện `PICKED_UP`:
  - Đơn chuyển từ `cho_lay_hang` -> `dang_giao`.
  - Lưu `ThoiGianLayHang = Clock.Now`.
  - Bắn thông báo cho Buyer biết Shipper đã lấy kiện hàng.

### US3 — Tab 2: Đang Đi Giao (`dang_giao`)
- Hiển thị danh sách các đơn đang trên đường giao đến khách:
  - Tên khách, SĐT, Địa chỉ giao, Mã vận đơn.
  - **Thẻ Thu Hộ (COD) nổi bật:**
    - Nếu đơn thanh toán COD: hiển thị đỏ/cam rõ ràng `Thu hộ COD: XX.XXX.XXX ₫`.
    - Nếu đơn đã thanh toán VietQR/KDpay: hiển thị xanh `0 ₫ (Đã thanh toán trước)`.
- **Hành động 1 — ✅ Giao Thành Công (`DELIVERED`):**
  - Mở hộp thoại xác nhận thu tiền COD (nếu là đơn COD) + ghi chú giao hàng (tùy chọn).
  - Gọi API cập nhật sự kiện `DELIVERED` -> đơn chuyển `hoan_thanh` và **tự động quyết toán Escrow vào Ví Shop**.
- **Hành động 2 — ❌ Giao Thất Bại (`RETRY` hoặc `DELIVERY_FAILED`):**
  - Mở hộp thoại chọn lý do (`Khách không nghe máy`, `Khách từ chối nhận`, `Sai địa chỉ / SĐT`).
  - Cho phép chọn 1 trong 2 hướng:
    - **Hẹn giao lại (lưu ghi chú):** Giữ đơn ở trạng thái `dang_giao`, ghi lại lý do/lần giao thất bại vào ghi chú vận chuyển.
    - **Xác nhận Hoàn hàng về Shop (`DELIVERY_FAILED`):** Chuyển đơn sang `da_huy`, tự động hoàn tồn kho sản phẩm và hoàn tiền KDpay (nếu đơn đã thanh toán online).

### US4 — Tab 3: Lịch Sử & Đối Soát Tiền COD
- Hiển thị các đơn đã xử lý xong (`hoan_thanh`, `da_huy` do giao lỗi).
- Thẻ thống kê nhanh trong ca: **Số đơn giao thành công**, **Số đơn hoàn**, và **Tổng tiền mặt COD đã thu hộ**.

### US5 — Dọn dẹp màn hình Shop (`/seller/don-hang`), Xuất File J&T & Đồng bộ DTO
- **Phía Shop (`/seller/don-hang`):**
  - Xóa bỏ các nút `Webhook: Đã Lấy Hàng`, `Giao Thành Công`, `Bom Hàng` khỏi cột Thao Tác.
  - Shop giữ quyền: **Tạo vận đơn** (mô phỏng API ĐVVC trả về mã vận đơn), **In phiếu giao hàng** (đơn lẻ/hàng loạt), và **Duyệt trả hàng**.
  - **Bổ sung nút `📥 Xuất File Gửi ĐVVC (CSV/Excel)`:** Xuất các đơn đang chọn (hoặc đơn `Chờ xác nhận` / `Chờ lấy hàng`) ra file `.csv` (UTF-8 BOM mở chuẩn tiếng Việt trên Excel) với đầy đủ cột chuẩn import lên web J&T (`Mã đơn hàng`, `Mã vận đơn`, `ĐVVC`, `Tên người nhận`, `SĐT`, `Địa chỉ`, `Sản phẩm`, `Tổng SL`, `Tiền thu hộ COD`, `Ghi chú`).
  - Thêm nút tiện ích mở nhanh `/shipper` ở tab mới để người dùng test luồng Shipper thuận tiện.
- **Sửa lỗi DTO Webhook:** Đồng bộ tên field (`suKien` thay vì `trangThaiSuKien`, và `DELIVERY_FAILED` thay vì `FAILED_DELIVERY`) giữa Backend & Frontend.

---

## 3. Thiết kế Kỹ thuật (ABP DDD + Angular 18)

### Backend (`aspnet-core`)
- `DonHang.cs`: Bổ sung `GhiChuVanChuyen` (`string?`, max 500) để lưu lịch sử ghi chú giao lại / lý do giao thất bại của Shipper (tạo EF Core migration `Added_ShippingNote_Shipper`).
- `DonHangDto.cs` & `DonHangAppService.cs`:
  - Trả về `GhiChuVanChuyen`, `TenShop`, `DiaChiShop` (để App Shipper hiển thị địa chỉ lấy hàng của Shop).
  - Bổ sung API `GetShipperOrdersAsync(string? donViVanChuyen)` cho phép App Shipper lấy danh sách các đơn có `MaVanDon != null` (thuộc `cho_lay_hang`, `dang_giao`, `hoan_thanh`, `da_huy`).
  - Mở rộng `XuLyWebhookVanChuyenAsync` hỗ trợ thêm sự kiện `RETRY_DELIVERY` (lưu ghi chú hẹn giao lại, giữ `dang_giao`) bên cạnh `PICKED_UP`, `DELIVERED`, `DELIVERY_FAILED`.

### Frontend (`angular`)
- Route `/shipper` -> `ShipperAppComponent` (Standalone, Signals, Mobile frame 430px, 3 tabs: `Chờ lấy`, `Đang giao`, `Lịch sử COD`).
- Cập nhật `du-lieu.model.ts` & `du-lieu.service.ts` sửa đúng payload `suKien` và thêm `getShipperOrders()`.
- Cập nhật `SellerDonHangComponent` bỏ các nút Webhook khỏi giao diện Shop, thêm nút mở nhanh App Shipper.
- Cập nhật `DonHangCuaToiComponent` hiển thị thêm `ThoiGianLayHang` và `GhiChuVanChuyen` (nếu có).
