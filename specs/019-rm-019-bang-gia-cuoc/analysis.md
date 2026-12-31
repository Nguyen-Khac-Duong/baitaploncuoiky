# RM-019 — Bảng giá và báo giá vận chuyển

[Đặc tả](spec.md) · [Phân tích](analysis.md) · [Nghiên cứu](research.md) · [Mô hình](data-model.md) · [Kế hoạch](plan.md) · [Công việc](tasks.md) · [Chạy thử](quickstart.md)

## Tác nhân và quyền

Bưu cục cấu hình giá. Người mua chọn dịch vụ và xem tổng tiền trước khi đặt. Shop khai báo kích thước kiện.

## Ma trận truy vết

| Yêu cầu | Bước chạy thử | Đối chiếu |
|---|---|---|
| 03.AC1 — Ba shop cước 15.000, 20.000, 30.000 phải cộng 65.000 đúng một lần. | 1 | [Dữ liệu](data-model.md) và [ca 1](quickstart.md#ca-1) |
| 03.AC2 — Kiện sát ngưỡng và vượt ngưỡng 1g tính đúng. Sửa bảng giá không làm đổi đơn đã đặt. | 2 | [Dữ liệu](data-model.md) và [ca 2](quickstart.md#ca-2) |
| 03.AC3 — Đơn trả trước đủ tiền gồm cước có số cần thu khi giao bằng 0. | 3 | [Dữ liệu](data-model.md) và [ca 3](quickstart.md#ca-3) |

## Đánh giá mức sẵn sàng

Test `QuoteUsesHigherWeightAndRoundsUpSteps` kiểm tra một phần quy tắc Domain. Kết quả test này chưa bao phủ toàn bộ ba tiêu chí trên.

Địa chỉ dạng chuỗi thiếu chuẩn hóa có thể xếp sai vùng. Cần chuẩn hóa địa giới và hiển thị rõ khi dùng cân nặng ước tính. Chưa chốt chính sách ưu tiên khi vùng xa giao với nội tỉnh.

**Còn mở** — Lịch hiệu lực chồng lấn, tách nhiều kiện cùng shop và thay giá giữa hai lần thanh toán. Ghi bằng chứng tại [nhóm 03](../../docs/kdexpress-checklist.md#k03).
