# RM-020 — Kho bưu cục và bàn giao kiện

[Đặc tả](spec.md) · [Phân tích](analysis.md) · [Nghiên cứu](research.md) · [Mô hình](data-model.md) · [Kế hoạch](plan.md) · [Công việc](tasks.md) · [Chạy thử](quickstart.md)

## Tác nhân và quyền

Shipper lấy giao kiện vào kho. Trưởng bưu cục nhận, phân công. Shipper giao hoặc người trả shop nhận kiện từ kho.

## Ma trận truy vết

| Yêu cầu | Bước chạy thử | Đối chiếu |
|---|---|---|
| 06.AC1 — Một kiện chỉ có một người hoặc kho chịu trách nhiệm tại mỗi thời điểm. | 1 | [Dữ liệu](data-model.md) và [ca 1](quickstart.md#ca-1) |
| 06.AC2 — Nhập hai lần hay xuất khi chưa nhận đều bị chặn. Kiểm kê khớp phương trình tồn. | 2 | [Dữ liệu](data-model.md) và [ca 2](quickstart.md#ca-2) |
| 06.AC3 — Mất hàng cho phép truy ngược lần quét cuối, người giữ và lịch sử xử lý. | 3 | [Dữ liệu](data-model.md) và [ca 3](quickstart.md#ca-3) |

## Đánh giá mức sẵn sàng

Test `EnforcesCustodyAndReturnAfterThreeAttempts` kiểm tra một phần quy tắc Domain. Kết quả test này chưa bao phủ toàn bộ ba tiêu chí trên.

Bàn giao một lô có thể thiếu một kiện. Cần lưu kết quả từng mã và cô lập kiện sai tuyến. Kiểm kê dùng tồn đầu cộng nhập trừ xuất, so từng mã với thực tế trước khi chốt lệch.

**Còn mở** — Kiểm kê thực tế, mất kiện, xử lý lô nhận thiếu và tra cứu lần quét cuối. Ghi bằng chứng tại [nhóm 06](../../docs/kdexpress-checklist.md#k06).
