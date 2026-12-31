# RM-019 — Bảng giá và báo giá vận chuyển

[Đặc tả](spec.md) · [Theo dõi và đánh dấu tại checklist chung](../../docs/kdexpress-checklist.md#k03)

- 03.01 — Shop khai địa chỉ lấy và trả, khối lượng gram, kích thước cm. Chuẩn hóa vùng đi và vùng đến. Chặn dữ liệu thiếu hoặc báo rõ phương án dự phòng.
- 03.02 — Lead tạo bảng giá tiêu chuẩn, nhanh, nội thành, nội tỉnh, liên tỉnh, vùng xa. Kiểm tra thời gian chồng lấn, cước âm, trọng lượng quy đổi và làm tròn bước.
- 03.03 — Một bộ tính cước Domain dùng cho cả báo giá và tạo đơn. Phân từng shop, phân kiện nếu cần. Không tin phí từ client.
- 03.04 — Checkout đổi địa chỉ, số lượng, voucher hoặc dịch vụ phải báo giá lại. Hiện phí từng kiện và tổng tiền trước thanh toán, đồng bộ QR, KDpay và số thu COD.
- 03.05 — Lưu ảnh chụp giá, phí hoàn và bên chịu phí. Giá thay đổi phải yêu cầu khách xác nhận lại trước khi trừ ví.

Kiểm thử đủ ba ca AC trong đặc tả và ghi kết quả vào nhật ký chung.

## Kiểm tra từng tiêu chí

- [x] [Ca 1](quickstart.md#ca-1) — 03.AC1 — Ba shop cước 15.000, 20.000, 30.000 phải cộng 65.000 đúng một lần.
- [x] [Ca 2](quickstart.md#ca-2) — 03.AC2 — Kiện sát ngưỡng và vượt ngưỡng 1g tính đúng. Sửa bảng giá không làm đổi đơn đã đặt.
- [x] [Ca 3](quickstart.md#ca-3) — 03.AC3 — Đơn trả trước đủ tiền gồm cước có số cần thu khi giao bằng 0.

[Phạm vi kiểm thử và bằng chứng 31/12/2026](../../docs/kdexpress-checklist.md#kd3112).
