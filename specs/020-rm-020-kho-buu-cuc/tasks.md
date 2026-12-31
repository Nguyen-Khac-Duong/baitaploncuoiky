# RM-020 — Kho bưu cục và bàn giao kiện

[Đặc tả](spec.md) · [Theo dõi và đánh dấu tại checklist chung](../../docs/kdexpress-checklist.md#k06)

- 06.01 — Quét nhập kho từ COD lấy hoặc COD giao khi bàn giao. Tách kho giao mới, giao lại, kho hoàn và khu vực ngoại lệ.
- 06.02 — Phân loại, lọc theo shop, tuổi tồn và trạng thái. Ghi đủ hai bên bàn giao, không chuyển người giữ chỉ từ thao tác phân công.
- 06.03 — Xuất theo danh sách và quét nhận. Phân biệt giao cho khách và trả về shop. Bảo vệ thao tác đồng thời.
- 06.04 — Đối chiếu tồn đầu, nhập, xuất và tồn cuối liên tục. Ghi kiện thiếu, thừa, sai mã, hư hỏng, thất lạc.
- 06.05 — Lập biên bản và luồng bồi thường, tạm dừng đối soát kiện tranh chấp đến khi xử lý.

Kiểm thử đủ ba ca AC trong đặc tả và ghi kết quả vào nhật ký chung.

## Kiểm tra từng tiêu chí

- [x] [Ca 1](quickstart.md#ca-1) — 06.AC1 — Một kiện chỉ có một người hoặc kho chịu trách nhiệm tại mỗi thời điểm.
- [ ] [Ca 2](quickstart.md#ca-2) — 06.AC2 — Nhập hai lần hay xuất khi chưa nhận đều bị chặn. Kiểm kê khớp phương trình tồn.
- [ ] [Ca 3](quickstart.md#ca-3) — 06.AC3 — Mất hàng cho phép truy ngược lần quét cuối, người giữ và lịch sử xử lý.

## Bằng chứng xử lý ngoại lệ

- [x] Chặn vận chuyển và chi khi có biên bản mở. Test IncidentStopsMovementAndSettlementButAllowsCashCollection.
- [x] Kiểm tra bồi thường khi mất trước giao với ba phương thức thanh toán. Test LostShipmentCompensatesGoodsOnly.
- [x] Kiểm tra tích hợp mất trong kho, không bồi thường hai lần và tồn khi bàn giao bằng 0. Test CodReceiptToApprovedPayoutAndShift(true, false).
- [x] Mất khi trả sau khi chi, đảo tiền và bồi thường một lần. Test CodReceiptToApprovedPayoutAndShift(false, true).
- [ ] Chạy hai phiên HTTP song song, thử phần cứng và kiểm tra mất trên đường hoàn sau quyết toán với nhiều shop.

[Phạm vi kiểm thử và bằng chứng 31/12/2026](../../docs/kdexpress-checklist.md#kd3112).
