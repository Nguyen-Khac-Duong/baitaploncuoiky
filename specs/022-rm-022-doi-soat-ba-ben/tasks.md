# RM-022 — Phiên đối soát KDExpress, Shop và sàn

[Đặc tả](spec.md) · [Theo dõi và đánh dấu tại checklist chung](../../docs/kdexpress-checklist.md#k10)

- 10.01 — Chọn đơn đủ điều kiện. COD đã nộp đủ, trả trước có chứng từ, không còn tranh chấp hoặc đã chốt. Tách nguồn đang giữ tiền.
- 10.02 — Lập bản nháp thủ công và định kỳ cuối ngày. Bảng kê theo shop cho xem, xác nhận, khiếu nại, chốt và xuất Excel.
- 10.03 — Tách chốt, đang thanh toán, đã thanh toán và lỗi. Ghi có ví duy nhất khi xác nhận trả thành công. Thử lại dùng cùng mã giao dịch.
- 10.04 — Đối soát hoa hồng trừ tài trợ và khoản phải trả KDExpress. Hỗ trợ số âm chuyển kỳ sau và thanh toán hai chiều.
- 10.05 — Giữ nguyên lịch sử khi cần sửa sai. Gắn bút toán điều chỉnh vào kỳ tiếp theo. Ngăn xử lý song song và rollback khi bất kỳ sổ nào lỗi.

Kiểm thử đủ ba ca AC trong đặc tả và ghi kết quả vào nhật ký chung.

## Kiểm tra từng tiêu chí

- [x] [Ca 1](quickstart.md#ca-1) — 10.AC1 — COD và KDpay cho cùng giá trị hàng có cùng phần shop, không cộng tổng tiền hai lần.
- [x] [Ca 2](quickstart.md#ca-2) — 10.AC2 — Một đơn không thể nằm trong hai phiên thanh toán thành công cùng loại. Hỏng giữa chừng không làm lệch số dư.
- [ ] [Ca 3](quickstart.md#ca-3) — 10.AC3 — Phiên âm không ghi có âm tùy tiện. Excel và màn hình khớp từng dòng cả khi lọc nhiều shop.

[Phạm vi kiểm thử và bằng chứng 31/12/2026](../../docs/kdexpress-checklist.md#kd3112).
