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
  - Lưu chặng đã lấy, chờ nhập kho. Nếu dùng trạng thái tổng quát dang_giao, phải kiểm tra chặng chi tiết trước khi hiển thị hoặc cho phép giao.
  - Lưu `ThoiGianLayHang = Clock.Now`.
  - Bắn thông báo cho Buyer biết Shipper đã lấy kiện hàng.

### US3 — Tab 2: Đang Đi Giao (`dang_giao`)
- Chỉ hiển thị kiện đã xuất kho giao khách và đúng người giữ trong danh sách đang giao.
  - Tên khách, SĐT, Địa chỉ giao, Mã vận đơn.
  - **Thẻ Thu Hộ (COD) nổi bật:**
    - Nếu đơn thanh toán COD: hiển thị đỏ/cam rõ ràng `Thu hộ COD: XX.XXX.XXX ₫`.
    - Nếu đơn đã thanh toán VietQR/KDpay: hiển thị xanh `0 ₫ (Đã thanh toán trước)`.
- **Hành động 1 — ✅ Giao Thành Công (`DELIVERED`):**
  - Mở hộp thoại xác nhận thu tiền COD (nếu là đơn COD) + ghi chú giao hàng (tùy chọn).
  - Ghi giao thành công và phát sinh công nợ nếu có thu COD. Chờ đối soát RM-022.
- **Hành động 2 — ❌ Giao Thất Bại (`RETRY` hoặc `DELIVERY_FAILED`):**
  - Mở hộp thoại chọn lý do (`Khách không nghe máy`, `Khách từ chối nhận`, `Sai địa chỉ / SĐT`).
  - Cho phép chọn 1 trong 2 hướng:
    - **Hẹn lại** lưu sự kiện theo từng lần, thời điểm hẹn, lý do và bàn giao lại kho trước lượt mới.
    - **DELIVERY_FAILED** chuyển kiện về kho hoàn, giao COD lấy trả shop. Chờ xác nhận và kiểm định trước khi cộng tồn.

### US4 — Tab 3: Lịch Sử & Đối Soát Tiền COD
- Hiển thị riêng kiện đã giao, giao lại và chuyển hoàn. Phiếu lập ở ứng dụng phải chờ kiểm đếm tại RM-021.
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
  - GetShipperOrdersAsync giới hạn đúng nhiệm vụ, lấy phương thức từ đơn tổng. Thiếu dữ liệu không mặc định thu COD.
  - Mở rộng `XuLyWebhookVanChuyenAsync` hỗ trợ thêm sự kiện `RETRY_DELIVERY` (lưu ghi chú hẹn giao lại, giữ `dang_giao`) bên cạnh `PICKED_UP`, `DELIVERED`, `DELIVERY_FAILED`.

### Frontend (`angular`)
- Route `/shipper` -> `ShipperAppComponent` (Standalone, Signals, Mobile frame 430px, 3 tabs: `Chờ lấy`, `Đang giao`, `Lịch sử COD`).
- Cập nhật `du-lieu.model.ts` & `du-lieu.service.ts` sửa đúng payload `suKien` và thêm `getShipperOrders()`.
- Cập nhật `SellerDonHangComponent` bỏ các nút Webhook khỏi giao diện Shop, thêm nút mở nhanh App Shipper.
- Cập nhật `DonHangCuaToiComponent` hiển thị thêm `ThoiGianLayHang` và `GhiChuVanChuyen` (nếu có).

## Mở rộng KDExpress · Chưa nghiệm thu

Giữ giao diện shipper và điều phối. Phân nhiệm vụ lấy, giao, trả shop. Quét, POD, giao lại và đối chiếu từng đơn theo người giữ. RM-020 ghi kho, RM-021 xác nhận tiền.

[Mục 05](../../docs/kdexpress-checklist.md#k05) · [Mục 06](../../docs/kdexpress-checklist.md#k06) · [Mục 07](../../docs/kdexpress-checklist.md#k07) · [Mục 09](../../docs/kdexpress-checklist.md#k09) · [Các việc cần làm](tasks.md)

## Bàn giao và trách nhiệm theo từng kiện

1. `codlay` nhận từ shop rồi bấm bàn giao (HAND_IN). Đến khi `buucuc` xác nhận IN, trách nhiệm vẫn thuộc COD lấy.
2. Bưu cục chọn bàn giao (DISPATCH). Kiện vẫn ở kho trong OUT_WAIT. Chỉ `codgiao` được nhận OUT. Khi đó đơn COD 5 triệu hiển thị −5 triệu.
3. Giao thành công chuyển nghĩa vụ giữ kiện sang giữ tiền. Lập phiếu chưa giảm nợ. Bưu cục nhận 3 triệu thì còn −2 triệu, nhận nốt thì về 0. Đối soát shop là bước riêng sau khi đủ điều kiện.
4. Giao lại qua HAND_IN → IN. Chuyển hoàn qua HAND_IN → RETURN_IN → DISPATCH_RETURN → RETURN_OUT → RETURN_HANDOFF. Shop xác nhận hoặc kiểm định để kết thúc. Kiện trả trước hoặc thu hồi sau giao chỉ theo dõi giá trị hàng khi giữ, không thu khách lần nữa.
5. Mất kiện cần biên bản và xác nhận của bưu cục. Kho chịu trách nhiệm trước khi nhân viên nhận. Nếu nhân viên đang giữ, KdeLossDebt ghi số COD dương của chiều đi hoặc giá trị hàng với đơn khác. LOSS_RECEIVE ghi nhận đủ bồi thường một lần, tách khỏi quỹ COD và khoản trả shop.

<!-- CURRENT-BASELINE-2026-12-31 -->
## Bản cập nhật đối chiếu mã nguồn ngày 31/12/2026

**RM-017 — App shipper**

Hai nhiệm vụ PICKUP và DELIVERY. Lấy theo shop, chọn kiện, ảnh, quét barcode/QR, giao/retry/hoàn, nộp COD theo đơn. Giao nhận hai phía. Không yêu cầu chia ca.

Nguồn đối chiếu trong aspnet-core/src/testtttt88 hoặc Angular
angular/src/app/van-chuyen/shipper-app.component.ts; Domain/DonHangs/KdExpressManager.cs

Phần cập nhật này thay thế nội dung cũ mâu thuẫn về nghiệp vụ. Các kịch bản còn phù hợp phía trên được giữ lại. Trạng thái thực hiện cần đối chiếu code và kiểm thử, không suy ra nghiệm thu toàn hệ thống từ nhãn Completed hoặc Chưa nghiệm thu cũ. Quy tắc xuyên phân hệ và hướng chuyển Java nằm tại [README](../../README.md).
