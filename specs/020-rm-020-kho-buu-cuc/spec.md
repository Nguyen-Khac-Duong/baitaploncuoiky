# RM-020 — Kho bưu cục và bàn giao kiện

**Đặc tả mới · Chưa nghiệm thu**

[Đặc tả](spec.md) · [Phân tích](analysis.md) · [Nghiên cứu](research.md) · [Mô hình](data-model.md) · [Kế hoạch](plan.md) · [Công việc](tasks.md) · [Chạy thử](quickstart.md)

## Người dùng và quyền thao tác

Shipper lấy giao kiện vào kho. Trưởng bưu cục nhận, phân công. Shipper giao hoặc người trả shop nhận kiện từ kho.

## Ranh giới nghiệp vụ

Bưu cục kiểm nhận. Nhân viên lấy, giao hoặc trả shop ký nhận kiện được giao. RM-015 quản lý mã vận đơn, RM-017 quản lý nhiệm vụ.

Phối hợp với [RM-006](../006-rm-006-quan-ly-don-hang/spec.md) · [RM-015](../015-rm-015-van-don-hang-loat/spec.md) · [RM-017](../017-rm-017-app-shipper/spec.md).

## Luồng xử lý

Đã lấy → nhập kho → xuất giao → giao xong hoặc nhập lại để giao tiếp. Nhánh hoàn qua kho hoàn → xuất trả → shop xác nhận. Kiện lỗi vào khu chờ xử lý.

## Yêu cầu

- 06.01 — Quét nhập kho từ COD lấy hoặc COD giao khi bàn giao. Tách kho giao mới, giao lại, kho hoàn và khu vực ngoại lệ.
- 06.02 — Phân loại, lọc theo shop, tuổi tồn và trạng thái. Ghi đủ hai bên bàn giao, không chuyển người giữ chỉ từ thao tác phân công.
- 06.03 — Xuất theo danh sách và quét nhận. Phân biệt giao cho khách và trả về shop. Bảo vệ thao tác đồng thời.
- 06.04 — Đối chiếu tồn đầu, nhập, xuất và tồn cuối liên tục. Ghi kiện thiếu, thừa, sai mã, hư hỏng, thất lạc.
- 06.05 — Lập biên bản và luồng bồi thường, tạm dừng đối soát kiện tranh chấp đến khi xử lý.

## Hợp đồng nghiệp vụ dự kiến

Quét nhận, nhập, xuất và kiểm kê theo mã kiện, phiên bản, ca và người nhận. Trả người giữ, thời gian và mã phiếu. Từ chối quét sai chặng.

## Tiêu chí nghiệm thu

- 06.AC1 — Một kiện chỉ có một người hoặc kho chịu trách nhiệm tại mỗi thời điểm.
- 06.AC2 — Nhập hai lần hay xuất khi chưa nhận đều bị chặn. Kiểm kê khớp phương trình tồn.
- 06.AC3 — Mất hàng cho phép truy ngược lần quét cuối, người giữ và lịch sử xử lý.

[Checklist chính](../../docs/kdexpress-checklist.md#k06) lưu trạng thái thực hiện. Các con số ví dụ là dữ liệu kiểm thử.

## Thất lạc trong thời gian KDExpress giữ kiện

Chỉ trưởng bưu cục phụ trách được xác nhận sau khi có biên bản đang mở và lý do tối thiểu 5 ký tự. Chặn kiện chưa lấy, đã bàn giao, đã bồi thường, chưa hủy phiên đối soát đang mở hoặc thiếu giá trị hàng chụp lúc đặt. Khi mất tại kho, chứng từ LOSS_STOCK giảm tồn một lần. Mất trên đường ghi LOSS. Không tăng tồn bán của shop.

Mức mô phỏng bằng giá trị hàng sau phần giảm do shop tài trợ. Không trừ hoa hồng hay phí giao. Đơn mất trước giao và chưa thu COD không hoàn tiền khách. KDpay hoàn vào ví, chuyển khoản chờ xác nhận ngân hàng. Với hàng trả sau giao, phải đảo quyết toán nếu đã chi rồi mới ghi bồi thường. Chưa hỗ trợ bồi thường từng phần.

## Bàn giao và trách nhiệm theo từng kiện

1. `codlay` nhận từ shop rồi bấm bàn giao (HAND_IN). Đến khi `buucuc` xác nhận IN, trách nhiệm vẫn thuộc COD lấy.
2. Bưu cục chọn bàn giao (DISPATCH). Kiện vẫn ở kho trong OUT_WAIT. Chỉ `codgiao` được nhận OUT. Khi đó đơn COD 5 triệu hiển thị −5 triệu.
3. Giao thành công chuyển nghĩa vụ giữ kiện sang giữ tiền. Lập phiếu chưa giảm nợ. Bưu cục nhận 3 triệu thì còn −2 triệu, nhận nốt thì về 0. Đối soát shop là bước riêng sau khi đủ điều kiện.
4. Giao lại qua HAND_IN → IN. Chuyển hoàn qua HAND_IN → RETURN_IN → DISPATCH_RETURN → RETURN_OUT → RETURN_HANDOFF. Shop xác nhận hoặc kiểm định để kết thúc. Kiện trả trước hoặc thu hồi sau giao chỉ theo dõi giá trị hàng khi giữ, không thu khách lần nữa.
5. Mất kiện cần biên bản và xác nhận của bưu cục. Kho chịu trách nhiệm trước khi nhân viên nhận. Nếu nhân viên đang giữ, KdeLossDebt ghi số COD dương của chiều đi hoặc giá trị hàng với đơn khác. LOSS_RECEIVE ghi nhận đủ bồi thường một lần, tách khỏi quỹ COD và khoản trả shop.

<!-- CURRENT-BASELINE-2026-12-31 -->
## Bản cập nhật đối chiếu mã nguồn ngày 31/12/2026

**RM-020 — Kho và trách nhiệm kiện**

READY → PICKED → IN_WAIT → WAREHOUSE → OUT_WAIT → OUT. COD lấy giữ đến khi bưu cục IN. OUT_WAIT vẫn thuộc kho, COD giao OUT mới nhận trách nhiệm. Trả hàng qua RETURN_IN_WAIT → RETURN_STOCK → RETURN_OUT_WAIT → RETURN_OUT → RETURN_WAIT → RETURNED. Shop xác nhận mới giải phóng trách nhiệm người trả.

Nguồn đối chiếu trong aspnet-core/src/testtttt88 hoặc Angular
Domain/DonHangs/KdExpressManager.cs

Phần cập nhật này thay thế nội dung cũ mâu thuẫn về nghiệp vụ. Các kịch bản còn phù hợp phía trên được giữ lại. Trạng thái thực hiện cần đối chiếu code và kiểm thử, không suy ra nghiệm thu toàn hệ thống từ nhãn Completed hoặc Chưa nghiệm thu cũ. Quy tắc xuyên phân hệ và hướng chuyển Java nằm tại [README](../../README.md).
