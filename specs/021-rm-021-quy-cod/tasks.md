# RM-021 — Quỹ COD và công nợ nhân viên

[Đặc tả](spec.md) · [Theo dõi và đánh dấu tại checklist chung](../../docs/kdexpress-checklist.md#k09)

- 09.01 — Phát sinh nợ theo số COD thực thu. Tách nợ chưa lập phiếu, chờ duyệt, đã nộp một phần, đủ tiền, thừa hoặc tranh chấp.
- 09.02 — Shipper lập phiếu từ đúng đơn được giao. Phiếu không làm giảm nợ. Cho xem lịch sử và in biên nhận.
- 09.03 — Người kiểm đếm độc lập xác nhận từng khoản. Thiếu giữ nợ, thừa lập khoản treo xử lý, không tự bù chéo đơn.
- 09.04 — Ghi sổ thu chi bất biến, đối chiếu tiền mặt, lập biên bản lệch. Điều chỉnh bằng chứng từ liên kết.
- 09.05 — Tách số dư quỹ, khoản phải trả shop, phải trả sàn và doanh thu cước. Sổ quỹ không suy ra chỉ từ đơn còn hoàn thành.

Kiểm thử đủ ba ca AC trong đặc tả và ghi kết quả vào nhật ký chung.

## Kiểm tra từng tiêu chí

- [x] [Ca 1](quickstart.md#ca-1) — 09.AC1 — Thu 1.030.000, nộp 1.000.000 còn nợ 30.000 và chưa được chốt. Nộp nốt thì dư nợ bằng 0.
- [x] [Ca 2](quickstart.md#ca-2) — 09.AC2 — Gửi lại phiếu hoặc hai người duyệt đồng thời chỉ ghi tiền một lần. Nhân viên tự duyệt bị chặn.
- [x] [Ca 3](quickstart.md#ca-3) — 09.AC3 — Số dư hiện tại bằng số dư ban đầu cộng thực thu trừ thực chi. Tiền đã nhận không biến mất khi có yêu cầu trả hàng.

[Phạm vi kiểm thử và bằng chứng 31/12/2026](../../docs/kdexpress-checklist.md#kd3112).
