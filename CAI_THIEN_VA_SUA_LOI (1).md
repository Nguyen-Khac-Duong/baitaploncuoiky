# Danh sách cần sửa lỗi và cải thiện (BE + FE)

> Ngày quét: 2026-11-25. Cách làm: đọc mã nguồn tĩnh. Chưa build, chưa chạy thử, chưa tái hiện lỗi.
> Đường dẫn BE tính từ `aspnet-core/src/`. Đường dẫn FE tính từ `angular/src/app/`.
> Viết tắt: **App** = `testtttt88.Application`, **Dom** = `testtttt88.Domain`.

## Thứ tự ưu tiên sửa

1. BE-1 → BE-6 và FE-1 → FE-3: lỗ hổng tiền và quyền truy cập, sửa ngay.
2. Các mục **Cao**.
3. **Trung bình** và **Thấp**: refactor, hiệu năng.

---
    
# PHẦN 1. BACKEND (ASP.NET Core ABP)

## 🔴 Nghiêm trọng

| # | Vị trí | Vấn đề | Cách sửa |
|---|---|---|---|
| BE-1 | `App/DonHangs/DonHangAppService.cs:652-693`, `Dom/DonHangs/DonHang.cs:148-163` | **Seller tự tạo tiền vô hạn.** State machine cho đi vòng `hoan_thanh → yeu_cau_tra_hang → hoan_thanh`. Đường `tu_choi_tra_hang → hoan_thanh` cũng vậy. Lần nào vào `hoan_thanh` cũng gọi `QuyetToanDonHangAsync`, cộng tiền vào `SoDuKhaDung`, sau đó seller rút ra. | Chỉ buyer được chuyển sang `yeu_cau_tra_hang`, qua `GuiYeuCauTraHang`. Thêm cờ `DaQuyetToan` vào `DonHang` để chặn quyết toán lần hai. |
| BE-2 | `App/DonHangs/DonHangAppService.cs:297` | `GetByNguoiDungAsync` không có `[Authorize]`. Người ẩn danh truyền `soDienThoai` hoặc `nguoiDungId` là xem được đơn của người khác (tên, SĐT, địa chỉ). | Thêm `[Authorize]`, chỉ dùng `CurrentUser.Id`, bỏ hai tham số này. Sửa cả FE (`du-lieu.service.ts:305-311`). |
| BE-3 | `App/Vouchers/VoucherAppService.cs:178-198` | User chưa có shop tạo được **voucher sàn** giảm 100%, vì `CuaHangId = null`. Admin gán được voucher cho shop bất kỳ. | Thêm permission `Vouchers.*`. Voucher sàn chỉ admin tạo được. Seller luôn bị gán vào shop của chính mình. |
| BE-4 | `App/Vouchers/VoucherAppService.cs:250-292` | `Update` / `DoiTrangThaiKichHoat` / `Delete` chỉ yêu cầu `[Authorize]`, nên ai đăng nhập cũng sửa hoặc xoá được voucher của shop khác (IDOR). | Kiểm tra `voucher.CuaHangId == myShop.Id` hoặc quyền admin. |
| BE-5 | `App/SanPhams/SanPhamAppService.cs:248, 278` | `UpdateAsync` / `DeleteAsync` không kiểm tra người gọi có sở hữu sản phẩm. Seller A sửa giá, sửa tồn kho, xoá được sản phẩm của shop B. | So `sp.CuaHangId` với shop của user. Áp permission `SanPhams.Edit/Delete` (đã khai báo nhưng chưa dùng). |
| BE-6 | `App/SanPhams/SanPhamAppService.cs:202-205` | `CreateAsync` lấy `CuaHangId` từ client nên tạo được sản phẩm vào shop người khác. | Bỏ `CuaHangId` khỏi DTO, luôn lấy shop của `CurrentUser`. |

## 🟠 Cao

| # | Vị trí | Vấn đề | Cách sửa |
|---|---|---|---|
| BE-7 | `App/DonHangs/DonHangAppService.cs:895` | `XuLyTraHangAsync` luôn truyền `daQuyetToan: true`, kể cả với đơn đang giao (tiền còn ở escrow). Hậu quả: escrow kẹt mãi, `SoDuKhaDung` bị trừ sai. | Truyền đúng trạng thái quyết toán, dùng cờ `DaQuyetToan` ở BE-1. |
| BE-8 | `Dom/ViCuaHangs/ViCuaHang.cs:53-63, 113-117` | Khi ví không đủ tiền, số dư bị âm thầm kẹp về 0. Seller rút tiền trước rồi mới bị hoàn đơn thì sàn chịu lỗ, sổ cái lệch. | Ném lỗi, hoặc ghi công nợ âm. |
| BE-9 | `Dom/DonHangs/DonHang.cs:123` | `ThemChiTiet` hardcode hoa hồng `0.05m`, bỏ qua `PhanTramHoaHong` của shop. | Lưu `PhanTramHoaHong` thành field của `DonHang` và dùng giá trị đó. |
| BE-10 | `Dom/DonHangs/DonHang.cs:163` | Cho chuyển thẳng `cho_xu_ly → hoan_thanh`: seller hoàn thành đơn chưa giao rồi rút tiền. | Chỉ cho `dang_giao → hoan_thanh`, do buyer xác nhận hoặc tự động sau timeout. |
| BE-11 | `App/DanhMucs/DanhMucAppService.cs:184-233` | Create/Update/Delete danh mục chỉ yêu cầu `[Authorize]`, nên buyer cũng sửa được. | Thêm permission `DanhMucs.*`, chỉ cấp cho admin. |
| BE-12 | `testtttt88.HttpApi/Controllers/TepTinController.cs:24` | Upload ảnh không có `[Authorize]`, chỉ kiểm tra đuôi file. Ai cũng spam được file 10MB vào `wwwroot`. | Thêm `[Authorize]`, kiểm tra magic bytes, thêm rate limit. |
| BE-13 | `App/CuaHangs/CuaHangAppService.cs:31-50, 53, 71, 153` | API công khai trả về số tài khoản ngân hàng, email, SĐT, `ChuSoHuuId` của shop. | Tách DTO public và DTO dành cho chủ shop. |
| BE-14 | `App/ThongBaos/ThongBaoAppService.cs:115, 164` | Đánh dấu đã đọc / xoá thông báo không kiểm tra người sở hữu, nên thao tác được trên thông báo của người khác. | Lọc theo `NguoiDungId` hoặc shop. |
| BE-15 | `App/DonHangs/DonHangAppService.cs:385-636, 683-773, 874-898` | **Vi phạm AGENTS.md.** Khoảng 250 dòng nghiệp vụ (tách đơn, trừ kho, áp voucher, escrow, ví) nằm trong AppService. `DonHangManager` có inject nhưng không dùng (dòng 34, 53). | Dời logic này vào `DonHangManager`. |
| BE-16 | `App/DonHangs/DonHangAppService.cs:501-528`, `App/SanPhams/SanPhamAppService.cs:215` | Không kiểm tra `CuaHang.TrangThai`, nên vẫn mua được hàng của shop bị khoá hoặc chưa duyệt. | Chặn khi shop khác trạng thái `HoatDong`. |

## 🟡 Trung bình

| # | Vị trí | Vấn đề | Cách sửa |
|---|---|---|---|
| BE-17 | `App/DonHangs/DonHangAppService.cs:483, 506` | `MaDon` sinh từ giây + `Random(100,999)`, không kiểm tra trùng. Có thể đụng unique index và làm hỏng cả lần checkout. | Dùng GUID ngắn hoặc sequence. |
| BE-18 | `Dom/ViCuaHangs/ViCuaHang.cs:46` | Voucher giảm 100% làm tổng tiền = 0, `CongTienTamGiu` ném `BusinessException` nên checkout lỗi. | Bỏ qua khi số tiền = 0. |
| BE-19 | `App/DonHangs/DonHangAppService.cs:737-758` | Hủy đơn hoặc trả hàng không hoàn lại lượt dùng voucher. Không giới hạn số lượt mỗi user được dùng. | Thêm `Voucher.HoanLuot()` và bảng lượt dùng theo user. |
| BE-20 | `App/DonHangs/DonHangAppService.cs:593-610, 948` | Giảm giá của voucher sàn chỉ trừ ở đơn tổng. Đơn con, escrow và dashboard vẫn tính giá chưa giảm, nên số liệu lệch nhau. | Phân bổ phần giảm xuống từng đơn con, hoặc lưu riêng một trường "sàn trợ giá". |
| BE-21 | `App/DonHangs/DonHangAppService.cs:385, 415-417` | Người chưa đăng nhập tạo được đơn, nên bot có thể giữ hết tồn kho. Kiểm tra "tự mua hàng của shop mình" dựa vào `NguoiDungId` do client gửi. | Bắt buộc đăng nhập, dùng `CurrentUser.Id`. |
| BE-22 | `App/DonHangs/DonHangAppService.cs:528, 549, 601` | Khi hai người cùng mua (tranh chấp), user nhận lỗi 409 `AbpDbConcurrencyException` thô. | Bắt lỗi và đổi thành `UserFriendlyException` "Hết hàng, vui lòng thử lại". |
| BE-23 | `testtttt88.HttpApi.Host/appsettings.json:13, 17` | `DefaultPassPhrase` viết cứng trong file đã commit. `RequireHttpsMetadata: false`. | Chuyển sang biến môi trường hoặc `appsettings.secrets.json`. |
| BE-24 | `Dom/OpenIddict/OpenIddictDataSeedContributor.cs:94-98` | Client public `testtttt88_App` bật grant `Password` và `ClientCredentials`. | Chỉ giữ AuthorizationCode + RefreshToken. |
| BE-25 | `App/Vouchers/VoucherAppService.cs:144` | `GetDanhSachAsync` công khai, liệt kê mọi voucher kể cả voucher đã tắt. | Thêm `[Authorize]` và lọc theo chủ shop hoặc admin. |
| BE-26 | `Contracts/Vouchers/VoucherDto.cs:44-57`, `Contracts/DanhGias/DanhGiaDto.cs:26-37`, `YeuCauTraHangDto` | DTO thiếu validation: % giảm > 100, số lượng âm, ngày kết thúc trước ngày bắt đầu. Chuỗi không giới hạn độ dài trong khi DB giới hạn 256 ký tự, nhập dài sẽ lỗi SQL. | Thêm `[Range]`, `[MaxLength]`, và validate chéo giữa các field. |

## 🟢 Thấp / Hiệu năng / Dead code

| # | Vị trí | Vấn đề | Cách sửa |
|---|---|---|---|
| BE-27 | `App/DanhMucs/DanhMucAppService.cs:51, 130` | `GetTreeAsync` nạp toàn bộ bảng SanPham chỉ để đếm. `GetListAsync` phân trang sau khi đã nạp hết vào RAM. | `GroupBy` + `Count` chạy dưới DB. |
| BE-28 | `App/SanPhams/SanPhamAppService.cs:179`, `App/DonHangs/DonHangAppService.cs:173` | Lấy danh sách không phân trang. | Thêm phân trang. |
| BE-29 | `App/DanhGias/DanhGiaAppService.cs:70-74, 151-154, 164, 221-224, 241-244` | N+1: mỗi review chạy 3 query. Thống kê kéo toàn bộ review về RAM. | Lấy theo lô (batch) danh sách Id, aggregate dưới DB. |
| BE-30 | `SanPhamAppService.cs:153`, `ViCuaHangAppService.cs:60,83,145,175`, `VoucherAppService.cs:95,109,127,152`, `DanhGiaAppService.cs:148,164,218,239`, `ThongBaoAppService.cs:78,86,105,109,145,151,186,192` | Gọi `.ToList()` / `.Count()` / `.Sum()` đồng bộ trên IQueryable, chặn thread. | Dùng `AsyncExecuter.*Async`. |
| BE-31 | `App/ThongBaos/ThongBaoAppService.cs:154-158, 195-198` | Update/delete từng dòng trong vòng lặp. | `UpdateManyAsync` / `DeleteManyAsync`. |
| BE-32 | `App/DonHangs/DonHangAppService.cs:80-83`, `App/DanhGias/DanhGiaAppService.cs:64-67` | `try/catch` quanh `InsertAsync` không có tác dụng, vì lỗi chỉ phát sinh lúc commit. `TaoThongBaoAsync` bị lặp ở 2 service. | Gom về `ThongBaoManager`, bỏ catch. |
| BE-33 | `App/DonHangs/DonHangAppService.cs:436-438` | Đoạn fallback `defaultShop` là dead code. | Xoá. |
| BE-34 | `Dom/DonHangs/DonHangManager.cs:32-146`, `App/testtttt88ApplicationMappers.cs:8-33` | Manager có code chết, trùng lặp với AppService. Mapper đã khai báo nhưng các service vẫn map tay. | Dùng `ObjectMapper.Map` (theo AGENTS.md). |
| BE-35 | `App/DonHangs/DonHangAppService.cs:279-290, 664-668, 776, 856-860, 932` | Kiểm tra "chủ shop" lặp lại 3 lần, mỗi lần query CuaHang 2 lần. | Gộp thành một hàm private. |
| BE-36 | `DonHangAppService.cs:287, 672, 864`, `ViCuaHang.cs:46, 87-88`, `DonHangTong.cs:55`, `Voucher.cs:50` | Dùng `BusinessException` với chuỗi không phải error code. AGENTS.md yêu cầu `UserFriendlyException`. | Đổi sang `UserFriendlyException`. |
| BE-37 | `DonHangAppService.cs:387`, `SanPhamAppService.cs:195`, `CuaHangAppService.cs:86, 121`, `testtttt88PermissionDefinitionProvider.cs` | Kiểm tra quyền bằng `IsInRole("admin")` viết cứng tên role. Voucher, DanhMuc, DanhGia, ThongBao chưa có permission. | Định nghĩa permission, dùng `[Authorize(Permission)]`. |
| BE-38 | `Dom/ViCuaHangs/ViCuaHangManager.cs:58, 80, 130, 191-206` | `SoDuSauGiaoDich` ghi sai số dư cho giao dịch escrow. `"HoanTien"` là magic string. Duyệt rút tiền không ghi `GiaoDichVi`. | Sửa cách ghi sổ cái, tạo hằng số, ghi giao dịch khi duyệt rút. |
| BE-39 | `Dom/.../GiaoDichVi.cs:9`, `Dom/DonHangs/ChiTietDonHang.cs:6` | Không kế thừa `FullAuditedAggregateRoot`, lệch với câu chữ của AGENTS.md. Tuy vậy hợp lý về DDD: sổ cái không xoá, còn `ChiTietDonHang` là entity con. | Ghi chú ngoại lệ vào AGENTS.md, không cần sửa. |

**Đã kiểm tra, không có lỗi:** tiền dùng `decimal(18,2)`; AppService chạy trong UoW mặc định; CORS giới hạn theo `App:CorsOrigins`; có `ConcurrencyStamp` nên không bán vượt tồn.

---

# PHẦN 2. FRONTEND (Angular)

## 🔴 Nghiêm trọng

| # | Vị trí | Vấn đề | Cách sửa |
|---|---|---|---|
| FE-1 | `he-thong/dich-vu/du-lieu.service.ts:305-311`, `client/don-hang-cua-toi/don-hang-cua-toi.component.ts:239` | Gọi API lấy đơn kèm `soDienThoai` / `nguoiDungId` (xem BE-2). | Bỏ tham số, backend lấy user hiện tại. |
| FE-2 | `client/thanh-toan/thanh-toan.component.html:421` | Số tiền trên QR lấy từ `tongThanhToanSauGiam()`, tính theo giỏ hàng. Sau khi đặt hàng, giỏ đã bị xoá các món vừa mua, nên **QR hiện 0đ hoặc sai số tiền**. | Dùng `donHangTongVuaTao.tongTien` do server trả về. |
| FE-3 | `client/thanh-toan/thanh-toan.component.ts:62-64, 323-327` | STK và tên chủ tài khoản viết cứng (`0987654321`, `TRAN DINH DUONG`). `xacNhanDaChuyenKhoan()` báo "Thanh toán thành công" mà không hỏi server. | Lấy thông tin tài khoản từ API. Việc xác nhận thanh toán do backend làm (webhook hoặc admin duyệt). |

## 🟠 Cao

| # | Vị trí | Vấn đề | Cách sửa |
|---|---|---|---|
| FE-4 | `he-thong/dich-vu/xac-thuc.service.ts:24, 378-390`, `he-thong/bao-ve/xac-thuc.guard.ts:21` | User và `vaiTro` đọc từ localStorage, không kiểm tra token. Sửa localStorage thành `vaiTro:'admin'` là vào được giao diện admin. Token hết hạn mà UI vẫn coi là đã đăng nhập. | Lấy user từ `ConfigStateService` và chỉ tin khi `hasValidAccessToken()`. |
| FE-5 | `he-thong/dich-vu/xac-thuc.service.ts:36, 67, 174-175, 190` | Key dùng chung `tt88_last_shipping_info` làm user sau được tự điền tên, SĐT, địa chỉ của user trước. | Chỉ lưu theo userId, bỏ key chung. |
| FE-6 | `he-thong/dich-vu/xac-thuc.service.ts:133-144`, `du-lieu.service.ts:39` | Đăng xuất không xoá giỏ hàng và thông tin giao hàng. | Xoá khi đăng xuất, hoặc đặt key theo userId. |
| FE-7 | `he-thong/dich-vu/du-lieu.service.ts:110, 117-132, 525, 835-844` | Giỏ lưu nguyên object `SanPham` (giá, tồn kho) và không bao giờ đồng bộ lại, nên giá và tồn có thể cũ. | Chỉ lưu `{sanPhamId, soLuong}`, lấy giá mới từ API. |
| FE-8 | `services/gemini.service.ts:30-36, 205` | API key Gemini lưu plaintext trong localStorage. Trình duyệt gọi Gemini trực tiếp và gửi kèm toàn bộ catalog. | Chuyển phần gọi Gemini sang proxy ở backend. |
| FE-9 | `he-thong/dich-vu/du-lieu.service.ts:195-196, 228, 241` | Service `root` gọi API đơn hàng của admin ngay khi khởi động, nên mọi khách đều bị lỗi 401/403. Tải 1000 sản phẩm lúc khởi động. | Chỉ tải khi component admin cần (lazy), thêm phân trang. |

## 🟡 Trung bình

| # | Vị trí | Vấn đề | Cách sửa |
|---|---|---|---|
| FE-10 | `admin/components/header/header.component.ts:80`, `seller/layout/khung-seller.component.ts:106` | Subscribe `router.events` không hủy, gây rò bộ nhớ. Toàn app có khoảng 124 `.subscribe(`, hầu hết không hủy. | Dùng `takeUntilDestroyed()`. |
| FE-11 | `client/chi-tiet-san-pham/chi-tiet-san-pham.component.ts:54-66`, `client/chi-tiet-shop/chi-tiet-shop.component.ts:28` | Subscribe lồng trong `paramMap`, gây race condition khi chuyển trang nhanh. | `paramMap.pipe(switchMap(...))`. |
| FE-12 | `client/thanh-toan/thanh-toan.component.ts:179-187` | `valueChanges` ghi localStorage ở mỗi lần gõ phím, không hủy subscription. | Thêm `debounceTime` và `takeUntilDestroyed`. |
| FE-13 | `seller/layout/khung-seller.component.ts:106`, `client/thanh-toan/thanh-toan.component.ts:406`, 3 file spec (header, san-pham, don-hang) | **Dùng `any`** (vi phạm AGENTS.md). | Type guard `e is NavigationEnd`. Dùng `donHangTong.maDonTong`. |
| FE-14 | `client/don-hang-cua-toi/*.html:35,219,237`, `seller/danh-gia/seller-danh-gia.component.ts:227`, `seller/don-hang/seller-don-hang.component.ts:157`, `admin/rut-tien`, `admin/don-hang/*.html`, `client/cua-hang/*.html`, `components/chat-bot/*.html:187,237`, `client/thanh-toan/*.html:198` | **Dùng `ngModel`** thay cho Reactive Forms (vi phạm AGENTS.md). Form đánh giá không có validation. | Đổi sang `FormControl` và hiển thị lỗi. |
| FE-15 | `admin/voucher/admin-voucher.component.ts:633-642`, `seller/voucher/seller-voucher.component.ts:476-485`, `seller/vi-tien/seller-vi-tien.component.ts:394-401`, `seller/san-pham/seller-san-pham.component.ts:280-284` | Có Validators nhưng lỗi không hiện trên UI, chỉ báo qua toast. | Hiện lỗi dưới từng ô khi `touched && errors`. |
| FE-16 | `admin-voucher.component.ts:637`, `seller-voucher.component.ts:480` | Thiếu validate chéo: `ngayKetThuc > ngayBatDau`; `giaTriGiam ≤ 100` khi giảm theo %. | Thêm validator cấp FormGroup. |
| FE-17 | `seller/layout/khung-seller.component.ts:73-100` | Kiểm tra trạng thái shop làm trong `ngOnInit`, không làm trong guard. Đoạn 73-87 lặp lại việc của `sellerGuard`. | Đưa vào `sellerGuard`, xoá đoạn lặp. |

## 🟢 Thấp

| # | Vị trí | Vấn đề | Cách sửa |
|---|---|---|---|
| FE-18 | `he-thong/dich-vu/du-lieu.service.ts` (867 dòng) | God service: khoảng 90 method thuộc 12 miền, URL ghép bằng chuỗi. | Tách theo miền: Cart, Voucher, Order… |
| FE-19 | `admin/voucher/admin-voucher.component.ts` (783 dòng), `seller/voucher/seller-voucher.component.ts` (625 dòng) | Logic gần như trùng nhau, template và style viết inline. | Gộp thành một component với input `cuaHangId`, tách template và style ra file riêng. |
| FE-20 | `seller/seller.component.ts` + `.html` (~885 dòng) | Không được route hay import ở đâu: code chết. | Xoá. |
| FE-21 | `services/mock-products.ts` | Chỉ được import ở `gemini.service.ts:4` và `chat-bot.component.ts:5`, nhưng không dùng. | Xoá file và các import. |
| FE-22 | `client/gio-hang/gio-hang.component.ts:12`, `client/chi-tiet-san-pham/chi-tiet-san-pham.component.ts:13`, `client/tai-khoan/tai-khoan.component.ts:13` | Import `FormsModule` thừa. | Xoá. |
| FE-23 | `admin/components/header/header.component.ts:20`, `admin/danh-muc/danh-muc.component.ts:21`, `he-thong/dich-vu/thong-bao.service.ts:5`, `du-lieu.service.ts:41,58,68`, `services/gemini.service.ts:6,13` | Interface nằm ngoài `shared/mo-hinh`. `ThongBaoItem` trùng tên nhưng khác shape với `du-lieu.model.ts:330`. | Chuyển vào `shared/mo-hinh`. |
| FE-24 | `he-thong/dich-vu/du-lieu.service.ts:533-560` | `datHang()` ném `throw new Error` đồng bộ trong hàm trả Observable. Gửi kèm `tienGiamVoucher*` do client tự tính, dù backend đã tính lại. | Dùng `throwError(...)`, bỏ các field thừa. |
| FE-25 | `admin-voucher:747`, `seller-voucher:589`, `seller-san-pham:391`, `seller-don-hang:352,382` | Dùng `confirm()` native trong khi app đã có NzModal. Không component nào dùng `OnPush`. | Đổi sang `NzModalService.confirm`, áp dụng `OnPush` dần. |

**Đã kiểm tra, không có lỗi:** không còn `NgModule`; mọi `@for` đều có `track`; không dùng `bypassSecurityTrust`; `returnUrl` không gây open redirect; `environments/*` không chứa secret.
