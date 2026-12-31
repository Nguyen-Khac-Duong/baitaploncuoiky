# Marketplace, KDpay và KDExpress

Bản chuyển giao theo mã nguồn ngày 31/12/2026. Mục tiêu là xây lại backend Java Spring Boot, giữ nghiệp vụ và Angular hiện tại. Đây là dự án cá nhân có thanh toán mô phỏng. Tài liệu không khẳng định đã nghiệm thu mọi nhánh hay tích hợp ngân hàng thật.

## Nguồn cần chuyển cùng dự án

- Toàn bộ specs/ gồm 22 RM và các file kèm theo.
- angular/src cùng package.json, lockfile, cấu hình Angular và public assets để giữ giao diện.
- aspnet-core/src để đối chiếu Domain, Application.Contracts, Application, EntityFrameworkCore, HttpApi.Host.
- aspnet-core/test để chuyển các tình huống nghiệp vụ quan trọng.
- specs-java/ là tài liệu hỗ trợ có từ trước, phải đối chiếu bản cập nhật RM và code hiện tại khi mâu thuẫn.
- Không sao chép mật khẩu, khóa dịch vụ, token hoặc dữ liệu cá nhân sang tài liệu công khai.

## Kiến trúc và quyền

Hiện tại dùng ASP.NET Core ABP, SQL Server, OpenIddict và Angular standalone với Signals/Reactive Forms. Java cần thay các chức năng ABP bằng Spring Security, JPA/Hibernate, validation, mapping DTO, audit, soft delete và migration Flyway/Liquibase. Dùng BigDecimal cho tiền, UUID cho định danh, transaction cho nghiệp vụ tiền/kho và khóa/chống ghi trùng.

Các cổng gồm buyer, seller, admin, /van-chuyen và /shipper. Vai trò gồm buyer, owner, ShopStaff, admin, CarrierLead và CarrierShipper. PICKUP/DELIVERY là nhiệm vụ của shipper. Owner có thể mua hàng. API phải kiểm tra quyền sở hữu dữ liệu. Route guard chỉ là lớp giao diện.

Nguồn API chính là Application.Contracts và các AppService. Angular gọi trong he-thong/dich-vu/du-lieu.service.ts, xác thực trong xac-thuc.service.ts. Java phải giữ payload, đường dẫn hoặc thêm adapter tương thích. Xuất OpenAPI từ backend đang chạy và đối chiếu trước khi triển khai. Không giả định tên phương thức C# tự suy ra chính xác mọi URL ABP.

## Danh mục 22 RM

| RM | Phân hệ | Quy tắc hiện tại |
|---|---|---|
| [RM-001](specs/001-rm-001-dang-nhap/spec.md) | Đăng nhập đa vai trò | Xác thực OAuth/OpenIddict, đăng ký buyer, hồ sơ, đổi mật khẩu, điều hướng theo quyền. ShopStaff mất liên kết shop phải nhận thông báo và được đổi tài khoản, không tự đăng xuất. Tài khoản chủ shop đồng thời có thể mua hàng. |
| [RM-002](specs/002-rm-002-khung-giao-dien/spec.md) | Khung giao diện và bảo vệ tuyến | Angular standalone, Signals, Reactive Forms. Tách buyer, seller, admin, bưu cục và shipper. Kiểm tra quyền ở cả API và route, không chỉ ẩn nút. |
| [RM-003](specs/003-rm-003-cua-hang/spec.md) | Gian hàng | Buyer đăng ký shop, admin duyệt/khóa, chủ shop quản lý hồ sơ và ngân hàng, trang công khai theo slug. Cách ly dữ liệu theo CuaHangId và chủ sở hữu. |
| [RM-004](specs/004-rm-004-quan-ly-san-pham/spec.md) | Sản phẩm và tồn kho | Shop quản lý sản phẩm, ảnh, giá, danh mục, tồn kho và thông tin kiện. Admin kiểm duyệt, ẩn/khôi phục. Nhân viên được thêm/sửa theo quyền. Chống tồn kho âm khi đặt đồng thời. |
| [RM-005](specs/005-rm-005-gio-hang/spec.md) | Giỏ hàng và checkout | Giỏ nhiều shop, chọn món, voucher shop/sàn, báo cước rồi tách DonHangTong thành các DonHang theo shop. Máy chủ tính lại giá, tồn kho, voucher và tổng tiền. |
| [RM-006](specs/006-rm-006-quan-ly-don-hang/spec.md) | Đơn hàng | Đơn tổng giữ phương thức thanh toán, đơn con giữ shop và vận đơn. COD, KDpay, ChuyenKhoan. VietQR hiện là xác nhận mô phỏng của chính buyer, không admin duyệt. Chấp nhận đơn cũ DangXuLy còn chờ xử lý. |
| [RM-007](specs/007-rm-007-tong-quan-ai/spec.md) | Tổng quan và AI | Dashboard theo vai trò, số liệu từ API; chatbot Gemini dùng cấu hình môi trường. Không nhúng khóa bí mật. AI hỗ trợ tư vấn, không quyết định thanh toán hay tự ghi sổ. |
| [RM-008](specs/008-rm-008-kenh-nguoi-ban/spec.md) | Kênh người bán | Owner quản lý sản phẩm, đơn, voucher, đánh giá, nhân viên, ví và cài đặt. Nhân viên không xem tài chính. Shop nhận tiền qua đối soát với sàn, KDExpress không chi thẳng ví shop. |
| [RM-009](specs/009-rm-009-vi-tien-escrow/spec.md) | Ví shop và escrow | Theo dõi tiền tạm giữ, khả dụng, giao dịch, rút tiền, hoàn và bồi thường. Sau KDExpress chốt với sàn, owner lập bảng kê DRAFT và APPROVE; hệ thống sàn ghi PAY và ghi có ví shop trong giao dịch. Chống chi trùng. |
| [RM-010](specs/010-rm-010-tra-hang-hoan-tien/spec.md) | Trả hàng và hoàn tiền | Buyer yêu cầu, shop xử lý, lấy hàng ngược, kho hoàn, trả shop, shop xác nhận. Hoàn theo phương thức gốc và chứng từ, chống hoàn hai lần. Theo dõi phí hoàn và bên chịu ở sàn. |
| [RM-011](specs/011-rm-011-danh-gia-san-pham/spec.md) | Đánh giá | Buyer đánh giá đơn hợp lệ, sao và ảnh; shop/nhân viên trả lời trong phạm vi shop. Kiểm tra quyền và quan hệ đơn hàng tại API. |
| [RM-012](specs/012-rm-012-he-thong-thong-bao/spec.md) | Thông báo và audit | Thông báo đúng buyer/shop/đối tượng, đánh dấu đã đọc. Timeline đơn ghi tác nhân, thời gian và thao tác. Ẩn các chứng từ tài chính khỏi người không có quyền. |
| [RM-013](specs/013-rm-013-quan-tri-san-admin/spec.md) | Quản trị sàn | Quản lý shop, sản phẩm, đơn, tài khoản, danh mục, voucher, lệnh rút và giám sát. Không bắt admin xác nhận thanh toán VietQR mô phỏng. Sàn phân bổ phí hoàn shop sau xác minh. |
| [RM-014](specs/014-rm-014-vi-kdpay/spec.md) | Ví KDpay | Kích hoạt ví, PIN, nạp mô phỏng VietQR, thanh toán, hoàn và rút. Giữ khóa PIN, OTP và duyệt rút theo ngưỡng trong ViKDpayManager; không suy diễn ngưỡng từ giao diện. |
| [RM-015](specs/015-rm-015-van-don-hang-loat/spec.md) | Vận đơn hàng loạt | CSV dùng mã đơn; backend xác định tiền và đủ điều kiện. Cấp mã KDExpress, bỏ qua đơn hủy/chưa thanh toán/đã cấp, giữ dòng chưa xử lý để báo. Xuất CSV chỉ đơn đủ điều kiện, trả trước COD 0. Tem CODE128. |
| [RM-016](specs/016-rm-016-nhan-vien-shop/spec.md) | Nhân viên shop | Owner tạo/gỡ nhân viên, tài khoản độc lập. Kiểm tra liên kết đang hoạt động. Staff không xem ví, ngân hàng, hoa hồng, bảng kê hoặc quản lý nhân viên. |
| [RM-017](specs/017-rm-017-app-shipper/spec.md) | App shipper | Hai nhiệm vụ PICKUP và DELIVERY. Lấy theo shop, chọn kiện, ảnh, quét barcode/QR, giao/retry/hoàn, nộp COD theo đơn. Giao nhận hai phía. Không yêu cầu chia ca. |
| [RM-018](specs/018-rm-018-phan-quyen-giam-sat-san/spec.md) | Phân quyền và giám sát | Buyer, owner, ShopStaff, admin, CarrierLead, CarrierShipper; PICKUP/DELIVERY là nhiệm vụ shipper. Owner có quyền buyer; carrier không thấy hoa hồng/shop thực nhận hoặc được tự trả shop. |
| [RM-019](specs/019-rm-019-bang-gia-cuoc/spec.md) | Bảng cước | Bưu cục công bố giá theo vùng, trọng lượng, kích thước và dịch vụ hiện có trong BangCuoc. Chụp phiên bản báo giá khi checkout. Chưa có căn cứ khẳng định tính km bản đồ trực tiếp. Freeship shop/sàn vẫn trả đủ cước hãng. |
| [RM-020](specs/020-rm-020-kho-buu-cuc/spec.md) | Kho và trách nhiệm kiện | READY → PICKED → IN_WAIT → WAREHOUSE → OUT_WAIT → OUT. COD lấy giữ đến khi bưu cục IN. OUT_WAIT vẫn thuộc kho, COD giao OUT mới nhận trách nhiệm. Trả hàng qua RETURN_IN_WAIT → RETURN_STOCK → RETURN_OUT_WAIT → RETURN_OUT → RETURN_WAIT → RETURNED. Shop xác nhận mới giải phóng trách nhiệm người trả. |
| [RM-021](specs/021-rm-021-quy-cod/spec.md) | Quỹ COD | DELIVERED phát sinh tiền shipper giữ; SUBMIT chỉ lập phiếu. RECEIVE độc lập nhận từng phần; đủ mới DaNopCod và đóng phiếu. EXCESS giữ tiền thừa riêng. Đang giữ hàng chịu ParcelValue kể cả trả trước/COD 0; giao xong chịu COD còn thiếu; LOST ghi nợ bồi thường người đang giữ. Kho chịu kiện tại WAREHOUSE/OUT_WAIT và các chặng hoàn tương ứng. |
| [RM-022](specs/022-rm-022-doi-soat-ba-ben/spec.md) | Đối soát vận chuyển và doanh thu | Hai luồng độc lập. KDExpress CARRIER_CLEAR với sàn ghi cước và trừ COD một lần, chưa ghi ví shop. Owner DRAFT/APPROVE với sàn mới PAY ví shop. Số chuyển sàn = COD - cước hãng, âm là sàn trả hãng. Không lộ hoa hồng, voucher sàn và tiền shop cho carrier. FEE_PLATFORM/FEE_EXPRESS ở bưu cục; FEE_SHOP do sàn thu lại từ shop sau xác minh, không trả hãng lần hai. |

## Tiền và trách nhiệm

DonHangTong giữ buyer, phương thức COD/KDpay/ChuyenKhoan và trạng thái thanh toán. DonHang là đơn theo shop, ChiTietDonHang chụp dữ liệu hàng. Trạng thái bán hàng và chặng logistics là hai trường riêng.

Giá trị trách nhiệm kiện dùng ParcelValue, ưu tiên KdeHeld, có đường lùi cho đơn cũ. Giữ hàng thì chịu giá trị hàng cả đơn trả trước hoặc COD 0. Giao thành công giải phóng trách nhiệm hàng và phát sinh COD nếu cần. Nộp phiếu không xóa nợ, bưu cục nhận thực tiền mới giảm nợ. Nhận kho và xuất kho cần xác nhận hai phía, không chuyển trách nhiệm chỉ vì đã phân công.

Ví dụ khách trả 1.030.000đ, cước 30.000đ. Shipper nộp đủ, bưu cục chốt CARRIER_CLEAR, chuyển sàn 1.000.000đ và ghi cước 30.000đ. Sàn tự tính hoa hồng/voucher và trả shop. Nếu khách được freeship và trả 1.000.000đ, hãng vẫn hưởng 30.000đ, chuyển sàn 970.000đ. Nếu trả trước, sàn giữ tiền và trả cước hãng. Số chuyển sàn âm thể hiện sàn phải trả hãng.

Quỹ COD là tổng QuyCod, cước là Cuoc, giao dịch với sàn là PlatformTransfer/ChuyenSan. CARRIER_CLEAR và PAY của sàn không được cùng trừ COD hay cùng ghi cước. Không cộng ba ô tài chính thành tổng tài sản. Ô 1 là COD đang giữ, ô 2 là cước chưa chốt, ô 3 là cước đã chốt sau điều chỉnh. Phí hoàn, tiền thừa, bồi thường và hoàn tiền phải có chứng từ riêng.

Chống trùng bằng khóa nghiệp vụ và unique index (DonHangId, Khoa), IOrderPostingLock và transaction. Không chỉ khóa nút phía client. Đơn/voucher/tồn kho/ví/audit cần cùng commit hoặc rollback theo nghiệp vụ hiện tại.

## Đơn cũ và phạm vi mô phỏng

Không tự chuyển mọi đơn ChuyenKhoan thành đã thanh toán. Buyer xác nhận VietQR cho đơn mình còn hợp lệ. Đơn hủy loại khỏi vận chuyển. Import CSV dùng mã để đọc lại dữ liệu gốc, không tin số COD trong file. Sổ mới không chứng minh tiền trước thời điểm áp dụng, cần đối chiếu khoản mở đầu và tránh ghi hai lần.

Dự án hiện mô phỏng VietQR và ghi nhận thanh toán, không phải kết nối ngân hàng thật. Bảng cước hiện dùng vùng/cân nặng/kích thước, không khẳng định đã có định tuyến km. Các bảng/tiện ích ca còn trong code là di sản, luồng vận hành không bắt buộc chia ca. Các đơn đã quyết toán cũ dùng quy tắc tương thích CarrierCleared.

## Hướng dẫn cho AI ở dự án Java

1. Đọc README, 22 spec.md và khối cập nhật CURRENT-BASELINE ở cuối mỗi RM. Khi tài liệu cũ khác bản cập nhật, dùng bản cập nhật và đối chiếu code.
2. Giữ Angular hoặc sao chép đầy đủ template, SCSS, assets và luồng nếu dựng UI khác.
3. Lập mapping entity/DTO/API, quyền, trạng thái, lỗi nghiệp vụ và transaction trước khi viết Java. ExtraProperties Kde* chứa dữ liệu thật, cần chuyển có chủ đích sang cột hoặc JSON.
4. Làm lần lượt auth, shop/catalog, checkout/voucher, đơn/hoàn, ví, logistics/COD, đối soát và audit.
5. Chuyển tình huống kiểm thử cốt lõi về phân quyền, tồn kho đồng thời, trả trước, freeship, bàn giao hai phía, COD từng phần, đối soát/hoàn tiền chống trùng. Chỉ kiểm tra phần thay đổi theo yêu cầu người dùng.
6. Dùng database riêng trong quá trình dựng. Migration dữ liệu cũ phải giữ UUID, liên kết, số dư, lịch sử và chứng từ.

README này là bản đồ chuyển giao. Muốn tái tạo sát toàn bộ giao diện, API và trường dữ liệu phải chuyển cả mã nguồn và 22 RM đi cùng, không dùng README làm nguồn duy nhất.

## Chạy và kiểm tra

Angular dùng lệnh trong angular/package.json. Backend chạy từ aspnet-core/src/testtttt88.HttpApi.Host bằng dotnet run, migration qua DbMigrator. Cổng API cục bộ hiện tại là 44351, frontend 4200. Chỉ chạy một backend trên cùng cổng. Java dùng cấu hình môi trường riêng, không ghi bí mật vào repository.

Lần cập nhật tài liệu này kiểm tra đủ 22 khối cập nhật và liên kết RM nội bộ. Không chạy lại build/test ứng dụng vì chỉ thay Markdown.
