# KDExpress — đọc trước khi tiếp tục

Mốc 30/12/2026 · **Đã kiểm thử trên Chrome từ khách đặt đơn COD đến bưu cục chi vào ví shop. Xem [kết quả đối chiếu](kdexpress-checklist.md#chrome-cod).**

[Checklist chi tiết](kdexpress-checklist.md) · [Roadmap gốc](roadmap.md)

Giữ mã RM-001 đến RM-018, cập nhật 15 RM liên quan và bổ sung RM-019 đến RM-022. Các số 01–13 dưới đây chỉ là thứ tự nhóm việc trong checklist, không phải mã RM. Một mục có một RM chủ trì và có thể cần phối hợp nhiều RM khác. Trạng thái “xong” trong roadmap cũ chỉ áp dụng cho phạm vi trước đợt nâng cấp.


## Ba tài khoản trên máy phát triển

- `buucuc` vào `/van-chuyen`, xác nhận nhập kho, nhận tiền, lập bảng kê và đối chiếu từng đơn.
- `codlay` vào `/shipper`, lấy hàng của shop, thu hồi từ khách và nhận kiện hoàn ở kho để trả shop.
- `codgiao` vào `/shipper`, nhận kiện từ kho giao, giao khách, thu COD và lập phiếu nộp.

Khi tạo vận đơn, hệ thống giao cho COD lấy. Sau IN hoặc RETURN_IN, bưu cục phải xác nhận bàn giao cho đúng nhân viên. Mỗi người vẫn phải xác nhận nhận kiện. Khi thu hồi hàng đã giao mà COD chưa nộp đủ, COD giao giữ nghĩa vụ nộp tới khi bưu cục xác nhận đủ.

Khi chạy Development với SQL Express local, đổi mật khẩu bằng cách sửa phần sau dấu bằng ở dòng tương ứng trong `kdexpress.local.txt` tại gốc dự án. Giữ nguyên ba tên, lưu file và chờ vài giây. File bị loại khỏi Git. Giữ từng phiên đăng nhập ở hồ sơ trình duyệt riêng nếu thử đồng thời.

## Danh mục

| Mục | Nghiệp vụ | RM chủ trì | Tình trạng |
|---|---|---|---|
| [01](kdexpress-checklist.md#k01) | Rà soát dữ liệu, trạng thái và các đường ghi tiền | [RM-006](../specs/006-rm-006-quan-ly-don-hang/spec.md) | Đang nghiệm thu |
| [02](kdexpress-checklist.md#k02) | Nhật ký, timeline và thông báo theo vai trò | [RM-006](../specs/006-rm-006-quan-ly-don-hang/spec.md) | Đang nghiệm thu |
| [03](kdexpress-checklist.md#k03) | Bảng giá, kiện hàng và báo giá tại Checkout | [RM-019](../specs/019-rm-019-bang-gia-cuoc/spec.md) | Đang nghiệm thu |
| [04](kdexpress-checklist.md#k04) | Voucher hàng hóa, Freeship và ngân sách | [RM-005](../specs/005-rm-005-gio-hang/spec.md) | Đang nghiệm thu |
| [05](kdexpress-checklist.md#k05) | Điều phối COD lấy và bàn giao từ shop | [RM-015](../specs/015-rm-015-van-don-hang-loat/spec.md) | Đang nghiệm thu |
| [06](kdexpress-checklist.md#k06) | Kho bưu cục, bàn giao và kiểm kê | [RM-020](../specs/020-rm-020-kho-buu-cuc/spec.md) | Đang nghiệm thu |
| [07](kdexpress-checklist.md#k07) | COD giao, POD, giao lại và đối chiếu từng đơn | [RM-017](../specs/017-rm-017-app-shipper/spec.md) | Đang nghiệm thu |
| [08](kdexpress-checklist.md#k08) | Chuyển hoàn, trả hàng sau giao và hoàn tiền | [RM-010](../specs/010-rm-010-tra-hang-hoan-tien/spec.md) | Đang nghiệm thu |
| [09](kdexpress-checklist.md#k09) | Phiếu thu, quỹ COD và công nợ nhân viên | [RM-021](../specs/021-rm-021-quy-cod/spec.md) | Đang nghiệm thu |
| [10](kdexpress-checklist.md#k10) | Đối soát shop, sàn và KDExpress | [RM-022](../specs/022-rm-022-doi-soat-ba-ben/spec.md) | Đang nghiệm thu |
| [11](kdexpress-checklist.md#k11) | Sổ tài chính và báo cáo ba bên | [RM-013](../specs/013-rm-013-quan-tri-san-admin/spec.md) | Chưa đủ |
| [12](kdexpress-checklist.md#k12) | Cổng nghiệp vụ và phân quyền xuyên suốt | [RM-018](../specs/018-rm-018-phan-quyen-giam-sat-san/spec.md) | Đang nghiệm thu |
| [13](kdexpress-checklist.md#k13) | Kiểm thử tích hợp, chuyển đổi và nghiệm thu | Toàn bộ RM liên quan | Chưa nghiệm thu |

65 việc và 39 tiêu chí nghiệm thu. Các ô chỉ được đánh dấu sau khi có bằng chứng. Khi tiếp tục, cập nhật bảng này và nhật ký cuối checklist.

## Trạng thái triển khai local

Đã thử SQL có rollback và áp dụng 20261230072821_KdExpressLedger và 20261230080238_KdExpressShift. SQL Server local có AppButToanVanChuyen, AppPhienDoiSoat và AppCaBuuCuc. Không tự chuyển số dư lịch sử.

- 01–04. SignalR thông báo tải lại theo tài khoản. API ẩn dữ liệu quỹ và thu nhập shop khỏi khách. Báo giá theo shop và kích thước, ETA giả lập 1–4 ngày, voucher có ngân sách giữ và chi, cấu hình tỷ lệ KDExpress đồng tài trợ freeship. Khi hủy, hoàn lượt sàn sau đơn con cuối cùng. Cần thử cạnh tranh lượt cuối.
- 05–08. Luồng lấy, nhập, xuất, giao lại, trả shop và thu hồi từ khách. Giới hạn giao cấu hình 1–10, mặc định 3. Shop kiểm định trước khi hoàn, hàng hỏng không nhập tồn bán. Biên bản ngoại lệ chặn vận chuyển và đối soát, vẫn cho nộp COD. Phí hoàn theo giá lúc tạo đơn, trưởng bưu cục chọn shop, sàn hoặc KDExpress và ghi lý do. Khoản shop thiếu được trừ vào doanh thu tiếp theo. Sau khi lập biên bản, trưởng bưu cục có thể xác nhận thất lạc và ghi có giá trị hàng sau giảm của shop. Cước và hoa hồng không nằm trong khoản bồi thường. Đã thử mất tại kho và mất trên đường trả sau khi chi bằng SQLite. Trường hợp thứ hai đảo 950.000đ tiền shop trước khi ghi có 1.000.000đ bồi thường. Quỹ COD, cước và hoa hồng ròng về 0. Chưa thử camera trên điện thoại thật.
- 09. Nộp từng đơn, nhận từng phần, in biên nhận, tách thừa và trả lại người nộp. OPENING_COD dành cho nợ cũ chưa có dòng giao.
- 10–11. Lập bảng kê riêng từng shop thủ công. Shop duyệt, khiếu nại, bưu cục hủy có lý do hoặc chi. Xuất CSV và Excel. KDpay tách khỏi ví shop. Khi trả sau chi, ghi dòng đảo thay vì sửa giao dịch gốc. KDpay hoàn về ví, COD và ngân hàng chờ xác nhận chi mô phỏng. Chưa tích hợp chuyển tiền thật.
- 12–13. Ca tích hợp CodReceiptToApprovedPayoutAndShift chạy bằng SQLite với tài khoản giả lập, bắt đầu từ đơn đã giao. Nhận COD 1.030.000đ hai lần nộp, kiểm tra gửi lại, chặn trả thiếu, shop duyệt, đọc Excel, chi một lần 950.000đ, thu hồi, kiểm định và xác nhận hoàn. Sau đảo, tiền shop, quỹ và tổng phân bổ ròng bằng 0. Test module bỏ qua kiểm tra quyền ABP và tắt transaction, không chứng minh rollback hoặc RBAC thật.

## Kết quả mới nhất

123 test Angular, 25 Domain và 14 EF Core đạt. Chạy thêm `aspnet-core/test/kdexpress-sql.ps1` với SQL Server local. Bảng tạm chặn lần chi trùng giữa hai kết nối và khôi phục số dư khi lỗi giữa giao dịch hoàn. Đã bổ sung kiểm tra HTTP ngày 31/12 trên bản SQL riêng.

## Bàn giao 31/12/2026

[Bằng chứng kiểm thử và giới hạn](kdexpress-checklist.md#kd3112). Hai phiên HTTP đã đăng nhập và nhận tiền đồng thời trên SQL Express. Tiếp tục kiểm tra thao tác quét và xem ảnh trên thiết bị thật, thử voucher nhiều shop khi ngân sách vừa cạn và kiểm tra phục hồi bản sao gồm cả ảnh. Chưa tự ghi lại số dư lịch sử.

## Dữ liệu tham chiếu đã quan sát trước thay đổi

SQL local có 37 đơn chưa xóa, cả 37 phí vận chuyển bằng 0. Trong 12 đơn COD hoàn thành, 5 đã nộp và 7 chưa nộp nhưng cả 12 đã ghi ví. Một đơn chuyển khoản bị đánh dấu đã nộp COD. Đây là số liệu lúc kiểm tra, cần đọc lại tại thời điểm chuyển đổi. Đơn DH2612291606242B3634 đã ghi ví 23.750.000đ trước khi nộp COD. Không dùng nó làm đơn mới để thử ghi có.

## Thứ tự làm tiếp

1. Nền tảng, trạng thái và lịch sử — mục 01, 02.
2. Giá và tài trợ — mục 03, 04.
3. Lấy, kho, giao và hoàn — mục 05–08.
4. Quỹ và công nợ — mục 09.
5. Đối soát và tài chính — mục 10, 11.
6. Giao diện, quyền và kiểm thử — mục 12, 13 chạy xuyên suốt.

## Lệnh kiểm tra từ thư mục gốc bằng PowerShell

```powershell
git status --short -- angular aspnet-core docs specs
git diff --check -- angular aspnet-core docs specs
dotnet build aspnet-core/src/testtttt88.Application --no-restore
dotnet build aspnet-core/src/testtttt88.HttpApi.Host --no-restore
dotnet test aspnet-core/test/testtttt88.Domain.Tests
dotnet test aspnet-core/test/testtttt88.Application.Tests
dotnet test aspnet-core/test/testtttt88.EntityFrameworkCore.Tests
Push-Location angular
node node_modules/@angular/cli/bin/ng.js build --configuration development --progress=false
node node_modules/@angular/cli/bin/ng.js test --watch=false
Pop-Location
```

## Câu lệnh tiếp tục

> Đọc docs/kdexpress-handoff.md và docs/kdexpress-checklist.md, đối chiếu cả RM cũ đã sửa và RM-019 đến RM-022. Dùng Graphify, kiểm tra diff và file chưa track. Tiếp tục từ lỗi chặn đầu tiên, triển khai theo phụ thuộc, test và cập nhật checklist sau mỗi phần. Giữ dữ liệu cũ và không ghi có lần hai.

## Bàn giao và trách nhiệm theo từng kiện

1. `codlay` nhận từ shop rồi bấm bàn giao (HAND_IN). Đến khi `buucuc` xác nhận IN, trách nhiệm vẫn thuộc COD lấy.
2. Bưu cục chọn bàn giao (DISPATCH). Kiện vẫn ở kho trong OUT_WAIT. Chỉ `codgiao` được nhận OUT. Khi đó đơn COD 5 triệu hiển thị −5 triệu.
3. Giao thành công chuyển nghĩa vụ giữ kiện sang giữ tiền. Lập phiếu chưa giảm nợ. Bưu cục nhận 3 triệu thì còn −2 triệu, nhận nốt thì về 0. Đối soát shop là bước riêng sau khi đủ điều kiện.
4. Giao lại qua HAND_IN → IN. Chuyển hoàn qua HAND_IN → RETURN_IN → DISPATCH_RETURN → RETURN_OUT → RETURN_HANDOFF. Shop xác nhận hoặc kiểm định để kết thúc. Kiện trả trước hoặc thu hồi sau giao chỉ theo dõi giá trị hàng khi giữ, không thu khách lần nữa.
5. Mất kiện cần biên bản và xác nhận của bưu cục. Kho chịu trách nhiệm trước khi nhân viên nhận. Nếu nhân viên đang giữ, KdeLossDebt ghi số COD dương của chiều đi hoặc giá trị hàng với đơn khác. LOSS_RECEIVE ghi nhận đủ bồi thường một lần, tách khỏi quỹ COD và khoản trả shop.
