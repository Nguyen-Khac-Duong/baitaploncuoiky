# KDExpress — checklist phối hợp RM hiện có và RM mới

[Điểm tiếp tục và danh mục](kdexpress-handoff.md) · [Roadmap](roadmap.md)

## Quy tắc áp dụng chung

- Mô phỏng một bưu cục trung tâm KDExpress phục vụ tất cả shop. Bưu cục điều phối trực tiếp, sàn giám sát. Chưa yêu cầu tích hợp hãng ngoài. COD lấy phụ trách lấy và trả shop, COD giao phụ trách giao và thu tiền.
- Quy tắc mới thay thế hai hành vi cũ ở RM-017 trong phạm vi nâng cấp. Giao thành công chỉ xác lập nghĩa vụ thanh toán. Giao thất bại phải theo nhánh giao lại hoặc chuyển hoàn, không lập tức hủy và cộng tồn. RM-009 chỉ ghi khả dụng khi đủ điều kiện thanh toán đối soát. Tách hoàn sau giao ở RM-010.
- Mỗi kiện chỉ có một người giữ. Mỗi khoản tiền có nguồn, người giữ và bên hưởng. Bưu cục kiểm đếm độc lập. Mọi thay đổi tiền trong cùng DB có transaction, khóa chống lặp và kiểm tra đồng thời. Giao dịch đã chốt cần điều chỉnh bằng bút toán mới.
- Khách trả bằng hàng và cước sau các khoản giảm. Shop hưởng giá trị hàng trừ phần shop tài trợ, hoa hồng và phí shop chịu. Sàn hưởng hoa hồng trừ tài trợ của sàn. KDExpress hưởng cước, phụ phí trừ phần tự tài trợ. Không trừ hai lần khoản đã phản ánh trong giá hàng. Xác định rõ nguồn tiền khi phải bù từ ngân sách.
- Hoa hồng 5% mặc định, có cấu hình, loại cước khỏi cơ sở tính. Trước khi triển khai chốt cơ sở sau giảm theo nguồn tài trợ, quy tắc làm tròn, thu khi giao thất bại và ngày hiệu lực. Không tự tạo ví cá nhân Admin.
- Mức cước 15/20/30/40 nghìn, bước 0,5 kg, phí hoàn 15 nghìn, ba lần giao, giờ chốt cuối ngày là ví dụ hoặc đề xuất. Chưa chốt hệ số khối lượng quy đổi, chính sách miễn phí, trách nhiệm bồi thường và phân bổ khi trả một phần.
- Dùng kiến trúc trong AGENTS.md. Domain Manager giữ bất biến, Contracts chứa DTO và interface, AppService phân quyền và điều phối bằng ObjectMapper, EF cấu hình quan hệ và chỉ mục. Angular dùng standalone, Signals, RxJS, Reactive Forms, guard và kiểu rõ ràng. Kiểm tra cả API.
- RM-001, 003, 011 giữ nguyên phạm vi. Kiểm thử hồi quy đăng nhập, hiển thị sản phẩm và quyền đánh giá sau giao. Không tạo RM riêng cho test, tài liệu hay một màn hình.

## Các ca cân tiền bắt buộc

| Ca mô phỏng | Khách trả | Shop | Sàn sau tài trợ | KDExpress |
|---|---:|---:|---:|---:|
| Hàng 1 triệu, cước 30.000 | 1.030.000 | 950.000 | 50.000 | 30.000 |
| Cùng đơn, sàn tài trợ 20.000 | 1.010.000 | 950.000 | 30.000 | 30.000 |
| Hàng 100.000, sàn chịu toàn bộ cước 30.000 | 100.000 | 95.000 | -25.000 | 30.000 |
| Ba shop tổng hàng 1 triệu, cước 15.000 + 20.000 + 30.000 | 1.065.000 | 950.000 | 50.000 | 65.000 |

<a id="k01"></a>

## 01. Rà soát dữ liệu, trạng thái và các đường ghi tiền

**Phụ trách** [RM-006](../specs/006-rm-006-quan-ly-don-hang/spec.md) · Phối hợp [RM-009](../specs/009-rm-009-vi-tien-escrow/spec.md), [RM-014](../specs/014-rm-014-vi-kdpay/spec.md), [RM-018](../specs/018-rm-018-phan-quyen-giam-sat-san/spec.md)

**Trạng thái** Dở dang. Bắt đầu tại đây.

Đơn con thuộc đúng một shop. Đơn tổng giữ phương thức thanh toán. Mỗi kiện có người giữ, chặng, phiên bản và cờ dữ liệu cũ.

Phạm vi kiểm tra gồm DonHang, DonHangTong, NhanVienVanChuyen, ViCuaHang, ViKDpay, DonHangAppService, NhanVienVanChuyenAppService, DuLieuService.

### Công việc

- [ ] 01.01 — Kiểm kê các API tạo vận đơn, xác nhận QR, hủy, nhận hàng, hoàn tiền, webhook, ghi ví và tác vụ nền. Chỉ rõ ai được gọi mỗi đường.
- [ ] 01.02 — Tách trạng thái đơn, vận chuyển, thanh toán, COD, đối soát và trả hàng. Định nghĩa bảng chuyển trạng thái và xử lý cạnh tranh trong Domain.
- [ ] 01.03 — Kiểm tra chủ đơn, shop, nhân viên, bưu cục và nhiệm vụ ở server. Bỏ mặc định COD khi thiếu đơn tổng. Không tin cờ thanh toán từ trình duyệt.
- [ ] 01.04 — Đối chiếu đơn lịch sử, số dư và giao dịch trước nâng cấp. Lập script kiểm tra chỉ đọc, migration có thể phục hồi và kế hoạch chạy thử trên bản sao.
- [ ] 01.05 — Tách sai lệch cũ ra danh sách xử lý. Chặn ghi có lần hai qua mọi đường và chặn đơn chuyển khoản bị nộp COD.

### Nghiệm thu

- [ ] 01.AC1 — Đơn đã quyết toán chưa nộp COD chỉ được thu nợ, không tăng ví lần nữa.
- [ ] 01.AC2 — Đổi ID đơn, giả cờ trả trước hay dùng tài khoản đã khóa phải bị từ chối, không đổi tồn kho, ví hoặc nhật ký nghiệp vụ thành công.
- [ ] 01.AC3 — Chạy chuyển đổi lần hai không tăng số giao dịch. Đối chiếu tổng trước và sau theo từng shop.

<a id="k02"></a>

## 02. Nhật ký, timeline và thông báo theo vai trò

**Phụ trách** [RM-006](../specs/006-rm-006-quan-ly-don-hang/spec.md) · Phối hợp [RM-012](../specs/012-rm-012-he-thong-thong-bao/spec.md), [RM-015](../specs/015-rm-015-van-don-hang-loat/spec.md), [RM-018](../specs/018-rm-018-phan-quyen-giam-sat-san/spec.md)

**Trạng thái** Dở dang. Phụ thuộc các mục 01.

Sự kiện có ID, vận đơn, đơn con, loại, trước và sau, thời điểm server, tác nhân, vai trò, nơi, lý do, tham chiếu chứng cứ và phạm vi hiển thị.

Phạm vi kiểm tra gồm NhatKyHoatDongShop, GetNhatKyDonHangAsync, ThongBao, don-hang-cua-toi, seller/don-hang, admin/don-hang, van-chuyen.

### Công việc

- [ ] 02.01 — Tái dùng nhật ký hoạt động. Thiết kế lịch sử vận đơn và bàn giao bất biến, liên kết sự kiện tài chính bằng ID, ghi cùng giao dịch nghiệp vụ.
- [ ] 02.02 — Khách thấy tiến trình đặt, chuẩn bị, lấy, giao, nhận và nhánh hoàn. Hiện ba mốc gần nhất, xem toàn bộ, ETA, mã vận đơn, phí, số cần thu và liên hệ đúng lúc.
- [ ] 02.03 — Shop có tab Hành trình, Tài chính, Hoạt động. Shipper xem việc mình. Bưu cục xem chuỗi bàn giao. Admin tra cứu mọi bước theo quyền.
- [ ] 02.04 — Tạo DTO công khai theo danh sách cho phép ngay tại API. Ẩn ghi chú nội bộ, tiền nộp, thông tin người khác và ảnh chưa được phép.
- [ ] 02.05 — SignalR sau commit theo nhóm được cấp quyền, chống trùng, tải bù khi kết nối lại. Gửi thông báo lấy, giao lại, giao xong, hoàn, trả tiền và ngoại lệ.

### Nghiệm thu

- [ ] 02.AC1 — Giao thất bại hai lần rồi thành công phải hiển thị đủ ba lần đúng giờ và thứ tự.
- [ ] 02.AC2 — Khách gọi API trực tiếp không đọc được phiếu COD hoặc đơn người khác. Nhật ký cũ thiếu mốc phải ghi rõ thiếu dữ liệu.
- [ ] 02.AC3 — Không phát thông báo khi rollback. Mở lại trang sau mất mạng cho cùng kết quả như tải mới.

<a id="k03"></a>

## 03. Bảng giá, kiện hàng và báo giá tại Checkout

**Phụ trách** [RM-019](../specs/019-rm-019-bang-gia-cuoc/spec.md) · [RM-017](../specs/017-rm-017-app-shipper/spec.md) · Phối hợp [RM-004](../specs/004-rm-004-quan-ly-san-pham/spec.md), [RM-005](../specs/005-rm-005-gio-hang/spec.md), [RM-008](../specs/008-rm-008-kenh-nguoi-ban/spec.md)

**Trạng thái** Đã triển khai một phần, chưa nghiệm thu. Phụ thuộc các mục 01.

Bảng giá phiên bản theo dịch vụ, vùng, hiệu lực, khối lượng cơ bản, bước tăng, phụ phí, phí hoàn. Lưu báo giá chốt từng kiện và bên chịu phí.

Phạm vi kiểm tra gồm SanPham, CuaHang, DonHang, TaoDonHangTongAsync, thanh-toan, van-chuyen-portal, du-lieu.service.

### Công việc

- [ ] 03.01 — Shop khai địa chỉ lấy và trả, khối lượng gram, kích thước cm. Chuẩn hóa vùng đi và vùng đến. Chặn dữ liệu thiếu hoặc báo rõ phương án dự phòng.
- [ ] 03.02 — Lead tạo bảng giá tiêu chuẩn, nhanh, nội thành, nội tỉnh, liên tỉnh, vùng xa. Kiểm tra thời gian chồng lấn, cước âm, trọng lượng quy đổi và làm tròn bước.
- [ ] 03.03 — Một bộ tính cước Domain dùng cho cả báo giá và tạo đơn. Phân từng shop, phân kiện nếu cần. Không tin phí từ client.
- [ ] 03.04 — Checkout đổi địa chỉ, số lượng, voucher hoặc dịch vụ phải báo giá lại. Hiện phí từng kiện và tổng tiền trước thanh toán, đồng bộ QR, KDpay và số thu COD.
- [ ] 03.05 — Lưu ảnh chụp giá, phí hoàn và bên chịu phí. Giá thay đổi phải yêu cầu khách xác nhận lại trước khi trừ ví.

### Nghiệm thu

- [x] 03.AC1 — Ba shop cước 15.000, 20.000, 30.000 phải cộng 65.000 đúng một lần.
- [x] 03.AC2 — Kiện sát ngưỡng và vượt ngưỡng 1g tính đúng. Sửa bảng giá không làm đổi đơn đã đặt.
- [x] 03.AC3 — Đơn trả trước đủ tiền gồm cước có số cần thu khi giao bằng 0.

<a id="k04"></a>

## 04. Voucher hàng hóa, Freeship và ngân sách

**Phụ trách** [RM-005](../specs/005-rm-005-gio-hang/spec.md) · Phối hợp [RM-008](../specs/008-rm-008-kenh-nguoi-ban/spec.md), [RM-013](../specs/013-rm-013-quan-tri-san-admin/spec.md), [RM-017](../specs/017-rm-017-app-shipper/spec.md)

**Trạng thái** Đã triển khai một phần, chưa nghiệm thu. Phụ thuộc các mục 03.

Chiến dịch có loại, bên phát hành, nguồn tài trợ, tỷ lệ, ngân sách, số lượt, giới hạn khách, thời gian và chính sách hoàn. Phân bổ lưu theo đơn con.

Phạm vi kiểm tra gồm Voucher, VoucherAppService, DonHangTong, DonHang, admin/voucher, seller, thanh-toan.

### Công việc

- [ ] 04.01 — Tách mã giảm tiền hàng khỏi giảm phí vận chuyển. Cho phép shop, sàn, KDExpress và đồng tài trợ theo thỏa thuận. Công bố quy tắc cộng dồn.
- [ ] 04.02 — Kiểm tra giá tối thiểu, trần, phạm vi, thời gian, số lượt, ngân sách còn lại và chống dùng đồng thời vượt ngân sách.
- [ ] 04.03 — Phân bổ giảm giá và tài trợ xuống kiện đủ điều kiện. Phần lẻ theo thứ tự cố định. Tổng tiền phải thu từng kiện khớp đơn tổng.
- [ ] 04.04 — Giữ ngân sách khi tạo đơn, ghi chi khi đủ điều kiện, hoàn đúng phần khi hủy toàn bộ hoặc một shop. Lưu biến động để kiểm toán.
- [ ] 04.05 — Hiện mức giảm, bên tài trợ và số thực trả tại Checkout. Admin quản lý ngân sách và chi thực tế.

### Nghiệm thu

- [ ] 04.AC1 — Cước 30.000, sàn tài trợ 20.000 thì khách trả 10.000 tiền cước và KDExpress được hưởng đủ 30.000.
- [ ] 04.AC2 — Hai khách tranh lượt cuối chỉ một người được giảm. Mã hết ngân sách hoặc áp sai shop bị từ chối.
- [ ] 04.AC3 — Hủy một đơn con không hoàn lượt hai lần. Sàn tài trợ vượt hoa hồng phải phát sinh khoản phải trả.

<a id="k05"></a>

## 05. Điều phối COD lấy và bàn giao từ shop

**Phụ trách** [RM-015](../specs/015-rm-015-van-don-hang-loat/spec.md) · Phối hợp [RM-008](../specs/008-rm-008-kenh-nguoi-ban/spec.md), [RM-017](../specs/017-rm-017-app-shipper/spec.md)

**Trạng thái** Dở dang. Phụ thuộc các mục 01 02.

Nhiệm vụ lấy hàng gắn kiện, shop, nhân viên, người giao, thời gian, vị trí, bằng chứng và lần lấy.

Phạm vi kiểm tra gồm TaoVanDonHangLoatAsync, GanShipperChoDonAsync, QuetLayHangAsync, shipper-app, seller-don-hang.

### Công việc

- [ ] 05.01 — Shop đóng gói, chọn sẵn sàng, sinh mã duy nhất và in tem. Bưu cục tiếp nhận, gom theo shop và phân COD lấy.
- [x] 05.02 — Hiện danh sách điểm lấy, liên hệ, chỉ đường và số kiện. Quét mã hoặc nhập tay, xác minh đơn đúng nhiệm vụ và điều kiện thanh toán.
- [ ] 05.03 — Xác nhận lấy, lưu ảnh và giờ thực tế. Lấy thiếu, sai kiện, shop hẹn hoặc thất bại phải có lý do và phương án hẹn lại.
- [x] 05.04 — COD lấy xem hàng đang giữ, bàn giao về kho. Khóa đổi người giữ ngoài nghiệp vụ bàn giao có xác nhận.
- [x] 05.05 — Cùng nhân viên có thể nhận việc trả hàng về shop khi được phân công riêng.

### Nghiệm thu

- [ ] 05.AC1 — Quét trùng, sai người hoặc sai bưu cục không chuyển quyền giữ hàng.
- [x] 05.AC2 — Gom ba kiện cùng shop, lấy hai kiện thì kiện còn lại vẫn chờ lấy.
- [x] 05.AC3 — Lấy thành công không cho phép giao thẳng trước khi kho nhận và xuất hàng.

<a id="k06"></a>

## 06. Kho bưu cục, bàn giao và kiểm kê

**Phụ trách** [RM-020](../specs/020-rm-020-kho-buu-cuc/spec.md) · [RM-017](../specs/017-rm-017-app-shipper/spec.md) · Phối hợp [RM-015](../specs/015-rm-015-van-don-hang-loat/spec.md), [RM-018](../specs/018-rm-018-phan-quyen-giam-sat-san/spec.md)

**Trạng thái** Dở dang. Phụ thuộc các mục 05.

Phiếu nhập, xuất và kiểm kê có các dòng mã kiện, bên giao, bên nhận, thời điểm, khu vực kho, lý do và biên bản chênh lệch.

Phạm vi kiểm tra gồm KdExpressManager, DieuPhoiAsync, van-chuyen-portal, shipper-app.

### Công việc

- [ ] 06.01 — Quét nhập kho từ COD lấy hoặc COD giao khi bàn giao. Tách kho giao mới, giao lại, kho hoàn và khu vực ngoại lệ.
- [ ] 06.02 — Phân loại, lọc theo shop, tuổi tồn và trạng thái. Ghi đủ hai bên bàn giao, không chuyển người giữ chỉ từ thao tác phân công.
- [ ] 06.03 — Xuất theo danh sách và quét nhận. Phân biệt giao cho khách và trả về shop. Bảo vệ thao tác đồng thời.
- [x] 06.04 — Đối chiếu tồn đầu, nhập, xuất và tồn cuối liên tục. Ghi kiện thiếu, thừa, sai mã, hư hỏng, thất lạc.
- [x] 06.05 — Lập biên bản và luồng bồi thường, tạm dừng đối soát kiện tranh chấp đến khi xử lý.

### Nghiệm thu

- [x] 06.AC1 — Một kiện chỉ có một người hoặc kho chịu trách nhiệm tại mỗi thời điểm.
- [ ] 06.AC2 — Nhập hai lần hay xuất khi chưa nhận đều bị chặn. Kiểm kê khớp phương trình tồn.
- [ ] 06.AC3 — Mất hàng cho phép truy ngược lần quét cuối, người giữ và lịch sử xử lý.

<a id="k07"></a>

## 07. COD giao, POD, giao lại và đối chiếu từng đơn

**Phụ trách** [RM-017](../specs/017-rm-017-app-shipper/spec.md) · Phối hợp [RM-006](../specs/006-rm-006-quan-ly-don-hang/spec.md), [RM-015](../specs/015-rm-015-van-don-hang-loat/spec.md)

**Trạng thái** Dở dang. Phụ thuộc các mục 03 06.

Lần giao lưu số lần, thời gian, kết quả, lý do chuẩn hóa, lịch hẹn, số thực thu, cách thu và bằng chứng POD.

Phạm vi kiểm tra gồm XuLyWebhookVanChuyenAsync, DonHang, shipper-app, ThongBao.

### Công việc

- [ ] 07.01 — Chỉ nhân viên được phân công quét nhận và xuất giao. Hiện thông tin liên hệ, chỉ đường, mã, số cần thu đã chốt.
- [ ] 07.02 — Xác thực phương thức từ đơn tổng. COD thu đúng số còn thiếu, đơn đã trả không thu lại. Ghi POD và tạo nợ shipper trong cùng giao dịch.
- [ ] 07.03 — Phân lý do không liên hệ, sai địa chỉ, hẹn lại, từ chối, hư hỏng. Lưu từng lần, cho phép cấu hình giới hạn, đề xuất ba lần.
- [ ] 07.04 — Giao lại qua kho. Từ chối hoặc hết lượt chuyển hoàn. Sau bàn giao, đối chiếu hàng còn giữ, phiếu nộp và nợ.
- [ ] 07.05 — Chặn khách, shop, admin hoặc webhook giả bỏ qua chặng. Xác nhận của khách độc lập với bằng chứng giao và quyết toán.

### Nghiệm thu

- [ ] 07.AC1 — Gửi cùng sự kiện giao thành công hai lần chỉ tạo một khoản nợ, ví shop chưa tăng.
- [x] 07.AC2 — Đơn trả trước chưa được xác nhận không được xuất giao. Đơn đã thanh toán không có mặt trong phiếu COD.
- [ ] 07.AC3 — Lần thất bại thứ ba chuyển hoàn và gửi đúng thông báo, không tiếp tục báo hẹn giao lại.

<a id="k08"></a>

## 08. Chuyển hoàn, trả hàng sau giao và hoàn tiền

**Phụ trách** [RM-010](../specs/010-rm-010-tra-hang-hoan-tien/spec.md) · Phối hợp [RM-006](../specs/006-rm-006-quan-ly-don-hang/spec.md), [RM-009](../specs/009-rm-009-vi-tien-escrow/spec.md), [RM-014](../specs/014-rm-014-vi-kdpay/spec.md), [RM-017](../specs/017-rm-017-app-shipper/spec.md)

**Trạng thái** Dở dang. Phụ thuộc các mục 04 07.

Hồ sơ hoàn liên kết vận đơn gốc, phân loại trước hoặc sau giao, nguyên nhân, bên chịu phí, kiểm định, phiếu nhập và giao dịch đảo.

Phạm vi kiểm tra gồm ThucHienHuyDonVaHoanKhoAsync, YeuCauTraHangAsync, XuLyTraHangAsync, seller, client, van-chuyen.

### Công việc

- [x] 08.01 — Giao không thành công phải về kho hoàn. Bưu cục phân COD lấy, xuất trả, bàn giao và shop xác nhận. Có xử lý shop vắng hoặc từ chối.
- [ ] 08.02 — Sau giao, khách mở yêu cầu có lý do và ảnh, shop phản hồi, admin xử lý tranh chấp. Tính hạn từ mốc giao thực, không lấy lần sửa gần nhất.
- [ ] 08.03 — Tạo nhiệm vụ lấy ngược từ khách, đi qua kho, trả shop, kiểm định tình trạng. Chỉ hàng bán lại được mới cộng tồn đúng một lần.
- [ ] 08.04 — Phân bổ phí giao và hoàn theo nguyên nhân, hỗ trợ miễn hoặc bồi thường khi lỗi vận chuyển. Cấn trừ kỳ sau nếu shop thiếu tiền.
- [ ] 08.05 — Hoàn theo nguồn tiền phù hợp, xử lý COD đã thu, điều chỉnh cả hoa hồng, ngân sách và tiền shop trước hoặc sau chốt. Không tự chuyển mọi khoản thành KDpay.

### Nghiệm thu

- [ ] 08.AC1 — Khách từ chối trước thu không có doanh thu hàng hay hoa hồng. Không cộng tồn ngay khi shipper bấm thất bại.
- [x] 08.AC2 — Trả sau đối soát tạo bút toán đảo có tham chiếu, không xóa giao dịch cũ. Gửi lại yêu cầu không hoàn hai lần.
- [x] 08.AC3 — Mất hàng hoặc shop chưa nhận phải giữ trạng thái ngoại lệ. Giao lại cho shop thất bại có lịch sử riêng.

<a id="k09"></a>

## 09. Phiếu thu, quỹ COD và công nợ nhân viên

**Phụ trách** [RM-021](../specs/021-rm-021-quy-cod/spec.md) · [RM-017](../specs/017-rm-017-app-shipper/spec.md) · Phối hợp [RM-009](../specs/009-rm-009-vi-tien-escrow/spec.md), [RM-018](../specs/018-rm-018-phan-quyen-giam-sat-san/spec.md)

**Trạng thái** Dở dang. Phụ thuộc các mục 07.

Phiếu nộp có mã duy nhất, nhân viên, số khai, dòng đơn và số phải thu. Mỗi lần kiểm đếm có chứng từ thực nhận, người duyệt và khóa chống lặp.

Phạm vi kiểm tra gồm NopTienCodAsync, DieuPhoiAsync, KdExpressManager, shipper-app, van-chuyen-portal.

### Công việc

- [ ] 09.01 — Phát sinh nợ theo số COD thực thu. Tách nợ chưa lập phiếu, chờ duyệt, đã nộp một phần, đủ tiền, thừa hoặc tranh chấp.
- [ ] 09.02 — Shipper lập phiếu từ đúng đơn được giao. Phiếu không làm giảm nợ. Cho xem lịch sử và in biên nhận.
- [x] 09.03 — Người kiểm đếm độc lập xác nhận từng khoản. Thiếu giữ nợ, thừa lập khoản treo xử lý, không tự bù chéo đơn.
- [ ] 09.04 — Ghi sổ thu chi bất biến, đối chiếu tiền mặt, lập biên bản lệch. Điều chỉnh bằng chứng từ liên kết.
- [ ] 09.05 — Tách số dư quỹ, khoản phải trả shop, phải trả sàn và doanh thu cước. Sổ quỹ không suy ra chỉ từ đơn còn hoàn thành.

### Nghiệm thu

- [x] 09.AC1 — Thu 1.030.000, nộp 1.000.000 còn nợ 30.000 và chưa được chốt. Nộp nốt thì dư nợ bằng 0.
- [x] 09.AC2 — Gửi lại phiếu hoặc hai người duyệt đồng thời chỉ ghi tiền một lần. Nhân viên tự duyệt bị chặn.
- [x] 09.AC3 — Số dư hiện tại bằng số dư ban đầu cộng thực thu trừ thực chi. Tiền đã nhận không biến mất khi có yêu cầu trả hàng.

<a id="k10"></a>

## 10. Đối soát shop, sàn và KDExpress

**Phụ trách** [RM-022](../specs/022-rm-022-doi-soat-ba-ben/spec.md) · [RM-009](../specs/009-rm-009-vi-tien-escrow/spec.md) · Phối hợp [RM-014](../specs/014-rm-014-vi-kdpay/spec.md), [RM-017](../specs/017-rm-017-app-shipper/spec.md)

**Trạng thái** Dở dang. Phụ thuộc các mục 04 08 09.

Phiên theo đối tác và kỳ có dòng theo kiện, khoản gốc, cước, tài trợ, hoa hồng, phí hoàn, số thực nhận, tham chiếu thanh toán và khóa duy nhất.

Phạm vi kiểm tra gồm DieuPhoiAsync, ViCuaHangManager, ViKDpayManager, DonHangAppService, van-chuyen-portal.

### Công việc

- [ ] 10.01 — Chọn đơn đủ điều kiện. COD đã nộp đủ, trả trước có chứng từ, không còn tranh chấp hoặc đã chốt. Tách nguồn đang giữ tiền.
- [ ] 10.02 — Lập bản nháp thủ công và định kỳ cuối ngày. Bảng kê theo shop cho xem, xác nhận, khiếu nại, chốt và xuất Excel.
- [ ] 10.03 — Tách chốt, đang thanh toán, đã thanh toán và lỗi. Ghi có ví duy nhất khi xác nhận trả thành công. Thử lại dùng cùng mã giao dịch.
- [ ] 10.04 — Đối soát hoa hồng trừ tài trợ và khoản phải trả KDExpress. Hỗ trợ số âm chuyển kỳ sau và thanh toán hai chiều.
- [ ] 10.05 — Giữ nguyên lịch sử khi cần sửa sai. Gắn bút toán điều chỉnh vào kỳ tiếp theo. Ngăn xử lý song song và rollback khi bất kỳ sổ nào lỗi.

### Nghiệm thu

- [x] 10.AC1 — COD và KDpay cho cùng giá trị hàng có cùng phần shop, không cộng tổng tiền hai lần.
- [x] 10.AC2 — Một đơn không thể nằm trong hai phiên thanh toán thành công cùng loại. Hỏng giữa chừng không làm lệch số dư.
- [ ] 10.AC3 — Phiên âm không ghi có âm tùy tiện. Excel và màn hình khớp từng dòng cả khi lọc nhiều shop.

<a id="k11"></a>

## 11. Sổ tài chính và báo cáo ba bên

**Phụ trách** [RM-013](../specs/013-rm-013-quan-tri-san-admin/spec.md) · Phối hợp [RM-007](../specs/007-rm-007-tong-quan-ai/spec.md), [RM-009](../specs/009-rm-009-vi-tien-escrow/spec.md), [RM-014](../specs/014-rm-014-vi-kdpay/spec.md), [RM-017](../specs/017-rm-017-app-shipper/spec.md)

**Trạng thái** Chưa đủ. Phụ thuộc các mục 10.

Giao dịch có loại, bên chịu, bên hưởng, số tiền, tài khoản, mã đơn, phiên, thời gian, nguồn và tham chiếu điều chỉnh. Không mặc định tạo ví cá nhân cho Admin.

Phạm vi kiểm tra gồm ViCuaHangManager, ViCuaHangAppService, ViKDpayManager, admin, seller, van-chuyen-portal.

### Công việc

- [ ] 11.01 — Shop xem doanh thu dự kiến, chờ chốt, khả dụng, đã rút, phí, hoa hồng, tài trợ, hoàn và lịch sử.
- [ ] 11.02 — Sàn quản lý tỷ lệ hoa hồng, số chờ thu, đã thu, ngân sách, chi khuyến mãi, công nợ, thu ròng theo kỳ. Phân biệt doanh thu và lợi nhuận.
- [ ] 11.03 — KDExpress xem quỹ thu hộ, cước, phụ phí, phí hoàn, khoản phải thu, phải trả, chi phí, bồi thường và báo cáo ngày, tháng, năm.
- [ ] 11.04 — Rà lại DongBoSangKDpayAsync. Không ghi đè tiền cá nhân bằng số dư shop. Nếu chuyển ví phải ghi hai vế liên kết và chống lặp.
- [ ] 11.05 — Tra từ báo cáo xuống đơn, phiên, chứng từ. Chốt số theo thời điểm giao dịch và hỗ trợ xuất file.

### Nghiệm thu

- [ ] 11.AC1 — Tiền cá nhân có sẵn không bị mất sau đối soát shop. Rút tiền không tạo doanh thu mới.
- [ ] 11.AC2 — Cước không tính vào cơ sở hoa hồng. Sàn tài trợ lớn hơn hoa hồng cho kết quả âm rõ ràng.
- [ ] 11.AC3 — Quỹ COD không cộng vào doanh thu KDExpress. Tổng báo cáo đối chiếu được với sổ chi tiết.

<a id="k12"></a>

## 12. Cổng nghiệp vụ và phân quyền xuyên suốt

**Phụ trách** [RM-018](../specs/018-rm-018-phan-quyen-giam-sat-san/spec.md) · Phối hợp [RM-002](../specs/002-rm-002-khung-giao-dien/spec.md), [RM-008](../specs/008-rm-008-kenh-nguoi-ban/spec.md), [RM-016](../specs/016-rm-016-nhan-vien-shop/spec.md), [RM-017](../specs/017-rm-017-app-shipper/spec.md)

**Trạng thái** Dở dang. Phụ thuộc các mục 01–11. Thực hiện song song từng nghiệp vụ, rà lại khi kết thúc.

Phân quyền theo vai trò, đơn vị, nhiệm vụ, shop và người sở hữu. Tách quyền xem, phân công, thu, duyệt, chốt, điều chỉnh và xuất báo cáo.

Phạm vi kiểm tra gồm app.routes.ts, xac-thuc.guard, van-chuyen-portal, shipper-app, seller, admin, client, ABP permissions.

### Công việc

- [ ] 12.01 — Bưu cục quản lý tổng quan, đối tác shop, nhân viên, hiệu suất, điều phối lấy và giao, kho, chuyển hoàn, cước, quỹ, đối soát, khiếu nại và báo cáo.
- [ ] 12.02 — COD lấy và giao có danh sách nhiệm vụ, quét mã, nhập tay, ảnh, thao tác di động, lịch sử, trạng thái mất mạng và chống bấm lặp.
- [ ] 12.03 — Shop xem giao, hoàn, đối soát, khiếu nại. Khách xem Checkout và timeline. Admin giám sát, cấu hình và xử lý ngoại lệ có lý do.
- [ ] 12.04 — Chặn đăng ký công khai giả bưu cục có cùng tên. Ràng buộc ID đơn vị ổn định. Kiểm tra quyền từng API, file ảnh và kênh thời gian thực.
- [ ] 12.05 — Dùng Angular standalone, Signals, RxJS, Reactive Forms, thông báo lỗi từng trường, model có kiểu, guard. Có tìm kiếm, lọc, phân trang, tải lại, rỗng và lỗi.

### Nghiệm thu

- [ ] 12.AC1 — Người ngoài shop không đọc được đơn và ảnh. Shipper không đổi người nhận nhiệm vụ, thu hộ người khác hoặc tự duyệt.
- [ ] 12.AC2 — Đăng nhập từng vai trò kiểm tra đường dẫn trực tiếp và API. Màn hình điện thoại quét và nhập tay hoạt động.
- [ ] 12.AC3 — Vận đơn cũ vẫn hiển thị, chặng hoàn không hiện giao thành công. Sau thao tác giao diện cập nhật đúng dữ liệu server.

<a id="k13"></a>

## 13. Kiểm thử tích hợp, chuyển đổi và nghiệm thu

**Phụ trách** Toàn bộ RM liên quan

**Trạng thái** Chưa nghiệm thu. Phụ thuộc các mục 01–12. Thực hiện song song từng nghiệp vụ, rà lại khi kết thúc.

Bộ dữ liệu giả có đơn trước và sau nâng cấp, lịch sử tiền, người giữ, ảnh và phiên. Nhật ký chạy ghi môi trường, phiên bản, kết quả, lỗi và cách phục hồi.

Phạm vi kiểm tra gồm aspnet-core/test, angular/src/app/**/*.spec.ts, testtttt88.EntityFrameworkCore, docs.

### Công việc

- [ ] 13.01 — Chạy unit Domain cho cước, voucher, chuyển trạng thái và số tiền. Test Application, EF, phân quyền, concurrency và rollback trên DB thử nghiệm.
- [ ] 13.02 — Chạy Angular test và build, quét mã hoặc nhập tay trên di động, QR và KDpay, lỗi API, hai tab cùng duyệt, cập nhật thời gian thực.
- [ ] 13.03 — Chạy xuyên vai trò với một và nhiều shop, COD đủ, thiếu, thừa, giao lại, hoàn trước và sau chốt, rút tiền, voucher hết ngân sách.
- [ ] 13.04 — Lấy số liệu đối chiếu trước và sau migration trên bản sao, thử phục hồi, kiểm tra dữ liệu lịch sử. Không tự chỉnh tiền thật để khớp báo cáo.
- [ ] 13.05 — Ghi bằng chứng từng RM, hướng dẫn vận hành, cấu hình thử nghiệm và các bước demo. Chỉ đóng khi không còn lỗi chặn.

### Nghiệm thu

- [ ] 13.AC1 — Toàn bộ tiêu chí từng RM có bằng chứng chạy. Build không thay thế kiểm thử nghiệp vụ.
- [ ] 13.AC2 — Tổng nguồn tiền bằng tổng phân bổ gồm khoản treo và tài trợ. Không phát sinh tiền mới do chạy lại.
- [ ] 13.AC3 — Phục hồi bản sao rồi chạy lại kịch bản thành công mà không mất lịch sử.

## Nhật ký tiếp tục

| Ngày | Mục | Kết quả, bằng chứng | Bước tiếp |
|---|---|---|---|
| 30/12/2026 | 01–13 | Chốt danh sách, đang có bản nháp chưa nghiệm thu | Sửa TS2729 theo tài liệu bàn giao |
| 30/12/2026 | 01–13 | Đã xử lý TS2729, build Host và Angular đạt. 119 test Angular, 12 Domain KDExpress, 11 EF SQLite đạt. Đã áp dụng KdExpressLedger và kiểm tra Swagger local | [Thử đầu cuối theo vai trò và đối chiếu tiền](kdexpress-handoff.md#việc-đầu-tiên-ở-phiên-sau) |
| 30/12/2026 | 09.02, 09.AC2 | Đã thêm lịch sử và in biên nhận, đối chiếu lần gửi lại theo giao dịch gốc. 120 test Angular, 13 Domain KDExpress, 11 EF SQLite đạt | Thử quyền hai bưu cục, in trên trình duyệt và nhận đồng thời trên SQL Server |

| 30/12/2026 | 04–11 | CodReceiptToApprovedPayoutAndShift, ShiftCarriesStockAndMoneyWithoutRecountingClosedRows, ReverseWaitsForCodAndInspectionAndCanRetryAbsentShop, ExcessNeverInflatesCodAndCanOnlyBeReturnedOnce, ReturnFeeHasOnePayer và các test Domain về chuyển chặng, trả trước | Thử quyền, đồng thời và rollback trên SQL Server |

## Kết quả chạy local ngày 30/12/2026

Build Host và Angular thành công. 123 test Angular, 25 Domain và 14 EF Core đạt. Application.Tests không phát hiện ca riêng. EF Core chạy ca dịch vụ qua SQLite. GET giao diện 4200 và Swagger 44351 trả 200. SignalR negotiate không đăng nhập trả 401. Cần chạy thử có đăng nhập theo vai trò, quét thật, đối chiếu lịch sử, cạnh tranh và phục hồi SQL Server. Chưa nghiệm thu toàn bộ.

## Kiểm tra thất lạc, nhập kho và ghi đồng thời

- Bưu cục dùng mã vận đơn khi nhập bằng máy quét hoặc bàn phím. Kiểm kê khi bàn giao dùng mã đơn. Lọc giao mới và giao lại dựa vào số lần IN. Tuổi tồn tính từ mốc nhập kho gần nhất. Kiện ngoại lệ hiển thị riêng.
- Shipper chọn Nhận kiện để quét xuất kho giao, xuất kho hoàn hoặc lấy hàng từ khách. Giao khách chỉ mở màn hình giao thành công khi chặng là OUT.
- LostShipmentCompensatesGoodsOnly và CodReceiptToApprovedPayoutAndShift(true, false) và CodReceiptToApprovedPayoutAndShift(false, true) kiểm tra chứng từ, số dư và tồn kho khi mất kiện. Gọi lại không ghi có thêm. Chưa kiểm thử thực địa hoặc duyệt đồng thời từ hai phiên HTTP.
- Chạy `& .\aspnet-core\test\kdexpress-sql.ps1` tại thư mục gốc với quyền đọc metadata trên SQL Server. Hai kết nối kiểm tra khóa duy nhất, thanh toán trùng và rollback trên bảng tạm. Kết quả một khoản PAY, số dư 950.000đ sau khi lần hoàn giả lập lỗi. Đây là phép thử SQL riêng, cần kiểm tra thêm đường đi qua API và transaction ABP.

## Đối chiếu ngày 30/12/2026

Chrome headless, ba phiên đăng nhập độc lập, Angular tại 4200, API thử tại 44359, SQL Express tách riêng. Tạo sẵn kiện KDPROBE5 chờ lấy, giá trị COD 5.000.000 đ. Quét lấy, bàn giao về kho, xác nhận nhập, bưu cục bàn giao đi, nhận xuất, giao thành công và nộp tiền qua giao diện. Tải lại khi đổi vai trò. Bản thử đã được dọn.

| Dòng trong sổ theo thứ tự | Thay đổi nợ COD | Thay đổi quỹ |
|---|---:|---:|
| HAND_IN, IN, DISPATCH, OUT | 0 | 0 |
| DELIVERED | +5.000.000 | 0 |
| SUBMIT | 0 | 0 |
| RECEIVE lần 1 | −3.000.000 | +3.000.000 |
| RECEIVE lần 2 | −2.000.000 | +2.000.000 |

Kết quả DaNopCod = 1, DaQuyetToan = 0, COD giao hiển thị 0 đ. Phạm vi chạy Chrome kết thúc trước đối soát shop. Không kiểm tra thông báo thời gian thực trong lần chạy này.

### Đơn cũ chưa có chứng từ

[Truy vấn chỉ đọc](../aspnet-core/test/kdexpress-legacy.sql) trên dữ liệu local trả về 10 đơn đã quyết toán, thiếu mã vận đơn, thời điểm nộp và bút toán vận chuyển.

| Trạng thái | Mã đơn | Tổng giá trị (đ) |
|---|---|---:|
| Hoàn thành | DH261111160157706, DH261111170834168, DH261111170834305, DH261119135820570, DH261123150504509, DH261123150707907, DH261123155014426 | 126.500.000 |
| Trả hàng | DH261113103522603, DH261119171344782 | 44.500.000 |
| Từ chối trả | DH261125172007617 | 10.000.000 |

Cần phiếu gốc để xác định khoản đã nộp, người giữ tiền và khoản đã hoàn. Chưa có căn cứ ghi nợ nhân viên hay ghi thu quỹ. Giữ nguyên số dư và tránh chi lại cho shop.

<a id="chrome-cod"></a>

## Nghiệm thu COD từ đặt hàng đến ví shop ngày 30/12/2026

Chrome headless, Angular 4200, API 44359, SQL Express riêng. Dùng khách và chủ shop thử, cùng ba vai trò KDExpress. Mã đơn DH2612302028117BABF2, vận đơn KDE26123006E28C. Đây là lượt thử riêng với đơn khách tạo từ giỏ hàng, không dùng lại kiện KDPROBE5.

1. Khách mua một sản phẩm giá 1.000.000 đ, cước 30.000 đ, không voucher. Shop tạo vận đơn. Ví tạm giữ 1.000.000 đ, khả dụng 0 đ.
2. COD lấy quét mã và bàn giao. Bưu cục nhập kho rồi bàn giao. COD giao nhận kiện, giao thành công và nộp COD. Bưu cục kiểm đếm 1.000.000 đ rồi 30.000 đ. Màn hình nhân viên lần lượt hiện −30.000 đ và 0 đ.
3. Khách xác nhận đã nhận. Bưu cục gửi bảng kê, shop duyệt, bưu cục thanh toán vào ví shop.
4. SQL xác nhận đúng một PAY, đã nộp COD, đã quyết toán, tồn từ 6 còn 5. Ví khả dụng 950.000 đ, tạm giữ 0 đ. Sổ ghi hoa hồng 50.000 đ và cước 30.000 đ. Tổng phân bổ 1.030.000 đ. Nợ COD và biến động quỹ COD ròng đều bằng 0 đ.

Đây là thanh toán nội bộ mô phỏng. Lượt thử này không đánh giá xử lý đồng thời, hoàn hàng hay chuyển tiền ngân hàng.

<a id="kd3112"></a>

## Đối chiếu ngày 31/12/2026

Các dấu hoàn thành dưới đây dựa trên kiểm thử tự động và đợt Chrome 30/12. Không suy rộng kết quả kiểm thử Domain thành nghiệm thu thiết bị thật.

| RM | Phần đã kiểm tra | Bằng chứng |
|---|---|---|
| 007, 013 | Lọc theo ngày, tháng, năm giờ Việt Nam, shop, mã đơn hoặc chứng từ. Phân biệt biến động COD với hoa hồng và cước. | so-doi-soat.component.spec.ts, kiểm tra sau PAY trong EfCoreKdExpressTests |
| 015, 017 | Lấy thất bại phải ghi lý do. Chưa nhận kiện thì chưa phát sinh nợ. Lấy lại thành công xóa cảnh báo và giữ nhật ký. | PickupFailureLeavesParcelWithShopUntilSuccessfulRetry, shipper-app.component.spec.ts |
| 016, 018 | Nhân viên vận hành không có quyền đọc bảng kê, xuất Excel, duyệt hay xem sổ shop. Chủ shop chỉ nhận dòng tài chính thuộc shop mình. | CodReceiptToApprovedPayoutAndShift kiểm tra cả đơn, nhật ký, bảng kê, Excel và sổ sau chi |
| 019 | Ba shop cộng cước 65.000 đ, ngưỡng 1.000 và 1.001 g, từ chối phiên bản cước cũ, COD trả trước bằng 0. | ThreeStoresChargeEachParcelOnceAndKeepQuotedRate, CheckoutThreeShopsKeepsQuoteAndChargesOnce, VerifiedPrepaidNeverCreatesCashDebt |
| 020 | Kiểm kê theo mã vận đơn, gồm kiện chờ xuất, loại kiện chờ nhập. Phát hiện mã thiếu, thừa, trùng. Chênh lệch phải lập biên bản thủ công trên đơn. | van-chuyen-portal.component.spec.ts, FixedCrewRoutesPickupDeliveryAndReturnWithoutManualAssignment |
| 021 | Quỹ liên tục. Nhận một phần giữ nợ còn lại. Yêu cầu trả hàng không xóa số COD đã thu. | CashRequiresIndependentFullReceiptBeforeSingleSettlement, PendingReturnKeepsCashDebtButBlocksPayout, nghiệm thu Chrome |
| 022 | COD và KDpay cho cùng 950.000 đ thực nhận. Dòng ghi có âm bị từ chối. | ShopPayoutUsesOneFundingSource, InvalidMerchantAmountCannotBeBatched |

Sổ KDExpress chỉ tính bút toán đã ghi, không tự nhập giao dịch cũ thiếu chứng từ. Màn hình báo cáo tải khi mở lần đầu, dùng Tải lại để lấy thay đổi. Số biến động trong kỳ không bao gồm số dư đầu kỳ.

### Bổ sung kiểm tra ngày 31/12

- RM-008, 015, 017. Địa chỉ lấy và nhận hoàn được lưu trên đơn lúc đặt. Để trống địa chỉ hoàn thì dùng kho gửi. Nhóm lấy theo ID shop và địa chỉ kho. Kiểm thử chọn 2 trong 3 kiện và tách hai shop trùng tên trong shipper-app.component.spec.ts.
- RM-009, 014. CheckoutThreeShopsKeepsQuoteAndChargesOnce tạo ba shop trên SQLite, kiểm tra COD, KDpay, VietQR mô phỏng, chặn phiên giá cũ, xác nhận QR hai lần, hủy hai lần, hoàn tồn và kiểm tra ví. Hủy đơn tổng đã thanh toán mà ví chưa kích hoạt sẽ tạo khoản chờ sàn hoàn ngân hàng theo từng kiện. Giao diện quản trị xác nhận khoản hoàn mô phỏng. Luồng này không chi từ quỹ của KDExpress.
- RM-018. PickupProofIsPrivateToAssignedCarrierOfficeAndOwner thử lưu và đọc lại ảnh, chặn tài khoản khác. Ảnh mới dùng JPG/PNG tối đa 3 MB, lưu trong App_Data/KDProofs tại thư mục làm việc của API. Khi sao lưu phải giữ cả thư mục này và DB. Không di chuyển ảnh POD cũ đã lưu ở đường dẫn công khai.
- RM-021, 022. StaleReceiptCannotOverwritePaymentAndFailedPostingRollsBack kiểm tra bản ghi cũ không ghi đè được giao dịch mới, thử lỗi khóa duy nhất sau khi ví đã cập nhật trong transaction SQLite, rồi kiểm tra số dư được khôi phục. Đây chưa phải hai trình duyệt đồng thời.

### Kiểm tra hai phiên HTTP trên SQL Express

Hai phiên buucuc cùng đăng nhập vào một tiến trình API Development, dùng hai token độc lập trên bản thử KDProbeHTTP31. Mỗi khoản 3.000.000 đ và 2.000.000 đ được gửi đồng thời hai lần rồi gửi lại một lần. Trước sửa, số tiền đúng nhưng yêu cầu trùng báo 500. Sau sửa, sáu yêu cầu đều trả 200, mỗi khoản có một kết quả 1 và hai kết quả 0. SQL xác nhận đúng hai dòng RECEIVE, tổng quỹ 5.000.000 đ, DaNopCod = 1. Bản thử đã dọn. Đây là kiểm tra API trên một máy chủ, chưa kiểm tra cụm nhiều máy.

Khi dùng SQL Server, IOrderPostingLock lấy khóa cập nhật trước khi đọc số đã nhận trong cùng giao dịch. API đăng nhập dùng các khóa trong tiến trình theo tên đăng nhập. Lần thử dùng phiếu hợp lệ lập sẵn và sổ thu trống, không bao gồm luồng tạo vận đơn.

### Kết quả build

Build API và Angular development đạt. Domain 34 bài, EF Core SQLite 19 bài, Angular 132 bài. Những mục cần phần cứng, ảnh cũ và nguồn chứng từ lịch sử vẫn để mở.
