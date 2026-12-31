# RM-021 — Quỹ COD và công nợ nhân viên

**Đặc tả mới · Chưa nghiệm thu**

[Đặc tả](spec.md) · [Phân tích](analysis.md) · [Nghiên cứu](research.md) · [Mô hình](data-model.md) · [Kế hoạch](plan.md) · [Công việc](tasks.md) · [Chạy thử](quickstart.md)

## Người dùng và quyền thao tác

Shipper lập phiếu cho đơn của mình. Trưởng bưu cục kiểm đếm độc lập. Sàn giám sát quỹ. Shop chỉ cần biết trạng thái đủ điều kiện đối soát.

## Ranh giới nghiệp vụ

Shipper lập phiếu. Người kiểm đếm độc lập duyệt khoản thực nhận. RM-017 hiển thị phiếu cá nhân. RM-022 đọc số đã thu đủ.

Phối hợp với [RM-006](../006-rm-006-quan-ly-don-hang/spec.md) · [RM-017](../017-rm-017-app-shipper/spec.md).

## Luồng xử lý

Phát sinh nợ → lập phiếu → nhận một phần hoặc đủ → đối chiếu từng đơn. Tiền thừa tách thành khoản treo. Mở điều chỉnh có lý do và tham chiếu phiếu gốc.

## Yêu cầu

- 09.01 — Phát sinh nợ theo số COD thực thu. Tách nợ chưa lập phiếu, chờ duyệt, đã nộp một phần, đủ tiền, thừa hoặc tranh chấp.
- 09.02 — Shipper lập phiếu từ đúng đơn được giao. Phiếu không làm giảm nợ. Cho xem lịch sử và in biên nhận.
- 09.03 — Người kiểm đếm độc lập xác nhận từng khoản. Thiếu giữ nợ, thừa lập khoản treo xử lý, không tự bù chéo đơn.
- 09.04 — Ghi sổ thu chi bất biến, đối chiếu tiền mặt, lập biên bản lệch. Điều chỉnh bằng chứng từ liên kết.
- 09.05 — Tách số dư quỹ, khoản phải trả shop, phải trả sàn và doanh thu cước. Sổ quỹ không suy ra chỉ từ đơn còn hoàn thành.

## Hợp đồng nghiệp vụ dự kiến

Nhận danh sách đơn của shipper, mã phiếu và mã lần kiểm đếm. Trả số còn thiếu từng dòng và trạng thái. Cùng khóa gửi lại không ghi thêm tiền.

## Tiêu chí nghiệm thu

- 09.AC1 — Thu 1.030.000, nộp 1.000.000 còn nợ 30.000 và chưa được chốt. Nộp nốt thì dư nợ bằng 0.
- 09.AC2 — Gửi lại phiếu hoặc hai người duyệt đồng thời chỉ ghi tiền một lần. Nhân viên tự duyệt bị chặn.
- 09.AC3 — Số dư hiện tại bằng số dư ban đầu cộng thực thu trừ thực chi. Tiền đã nhận không biến mất khi có yêu cầu trả hàng.

[Checklist chính](../../docs/kdexpress-checklist.md#k09) lưu trạng thái thực hiện. Các con số ví dụ là dữ liệu kiểm thử.

## Bàn giao và trách nhiệm theo từng kiện

1. `codlay` nhận từ shop rồi bấm bàn giao (HAND_IN). Đến khi `buucuc` xác nhận IN, trách nhiệm vẫn thuộc COD lấy.
2. Bưu cục chọn bàn giao (DISPATCH). Kiện vẫn ở kho trong OUT_WAIT. Chỉ `codgiao` được nhận OUT. Khi đó đơn COD 5 triệu hiển thị −5 triệu.
3. Giao thành công chuyển nghĩa vụ giữ kiện sang giữ tiền. Lập phiếu chưa giảm nợ. Bưu cục nhận 3 triệu thì còn −2 triệu, nhận nốt thì về 0. Đối soát shop là bước riêng sau khi đủ điều kiện.
4. Giao lại qua HAND_IN → IN. Chuyển hoàn qua HAND_IN → RETURN_IN → DISPATCH_RETURN → RETURN_OUT → RETURN_HANDOFF. Shop xác nhận hoặc kiểm định để kết thúc. Kiện trả trước hoặc thu hồi sau giao chỉ theo dõi giá trị hàng khi giữ, không thu khách lần nữa.
5. Mất kiện cần biên bản và xác nhận của bưu cục. Kho chịu trách nhiệm trước khi nhân viên nhận. Nếu nhân viên đang giữ, KdeLossDebt ghi số COD dương của chiều đi hoặc giá trị hàng với đơn khác. LOSS_RECEIVE ghi nhận đủ bồi thường một lần, tách khỏi quỹ COD và khoản trả shop.
