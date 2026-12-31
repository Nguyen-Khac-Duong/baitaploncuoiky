# RM-021 — Quỹ COD và công nợ nhân viên

[Đặc tả](spec.md) · [Phân tích](analysis.md) · [Nghiên cứu](research.md) · [Mô hình](data-model.md) · [Kế hoạch](plan.md) · [Công việc](tasks.md) · [Chạy thử](quickstart.md)

## Tác nhân và quyền

Shipper lập phiếu cho đơn của mình. Trưởng bưu cục kiểm đếm độc lập. Sàn giám sát quỹ. Shop chỉ cần biết trạng thái đủ điều kiện đối soát.

## Ma trận truy vết

| Yêu cầu | Bước chạy thử | Đối chiếu |
|---|---|---|
| 09.AC1 — Thu 1.030.000, nộp 1.000.000 còn nợ 30.000 và chưa được chốt. Nộp nốt thì dư nợ bằng 0. | 1 | [Dữ liệu](data-model.md) và [ca 1](quickstart.md#ca-1) |
| 09.AC2 — Gửi lại phiếu hoặc hai người duyệt đồng thời chỉ ghi tiền một lần. Nhân viên tự duyệt bị chặn. | 2 | [Dữ liệu](data-model.md) và [ca 2](quickstart.md#ca-2) |
| 09.AC3 — Số dư hiện tại bằng số dư ban đầu cộng thực thu trừ thực chi. Tiền đã nhận không biến mất khi có yêu cầu trả hàng. | 3 | [Dữ liệu](data-model.md) và [ca 3](quickstart.md#ca-3) |

## Đánh giá mức sẵn sàng

Test `PendingReturnKeepsCashDebtButBlocksPayout` kiểm tra một phần quy tắc Domain. Kết quả test này chưa bao phủ toàn bộ ba tiêu chí trên.

Khóa theo số lũy kế chặn một số trường hợp ghi trùng nhưng hai lần nhận cùng số tiền có thể hợp lệ. Cần mã lần kiểm đếm ổn định để phân biệt gửi lại sau mất kết nối với lần thu mới.

**Còn mở** — Khóa lần nhận một phần, treo tiền thừa, đối chiếu từng đơn và xử lý chênh lệch. Ghi bằng chứng tại [nhóm 09](../../docs/kdexpress-checklist.md#k09).

## Nhận lại yêu cầu đã xử lý

API đối chiếu đơn, bưu cục, người nhận, phiếu, số dư trước lần nhận và số tiền với bút toán đã ghi. Yêu cầu trùng trả 0, không thêm dòng quỹ hoặc nhật ký. Hai lần nộp cùng số tiền có số dư trước khác nhau vẫn hợp lệ. Khóa hiện tại dựa trên tổng lũy kế và giả định tiền nhận chỉ tăng. Nếu bổ sung đảo thu cần tách mã thao tác độc lập trước khi cho phép giảm lũy kế.
