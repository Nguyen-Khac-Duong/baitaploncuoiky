# RM-021 — Quỹ COD và công nợ nhân viên

[Đặc tả](spec.md) · [Phân tích](analysis.md) · [Nghiên cứu](research.md) · [Mô hình](data-model.md) · [Kế hoạch](plan.md) · [Công việc](tasks.md) · [Chạy thử](quickstart.md)

## Quyết định nghiệp vụ

Tiền thực nhận có thể ít hơn số khai nộp. Lập phiếu không được giảm công nợ. Ghi tăng quỹ và giảm nợ cùng số tiền trong giao dịch nhận. Hoàn sau giao không xóa nghĩa vụ nộp tiền.

## Phụ thuộc và nguồn kiểm chứng

RM-017 → RM-021 → RM-022 và RM-009

Đối chiếu `KdExpressManager.Submit và Receive` trong Domain/DonHangs với `DonHangAppService.cs` trong Application/DonHangs. Hợp đồng qua IDonHangAppService và du-lieu.service.ts dùng các đường dẫn dưới /api/app/don-hang/.

- POST nop-tien-cod, POST dieu-phoi, GET so-van-chuyen

## Rủi ro và cách phân biệt khi kiểm tra

Khóa theo số lũy kế chặn một số trường hợp ghi trùng nhưng hai lần nhận cùng số tiền có thể hợp lệ. Cần mã lần kiểm đếm ổn định để phân biệt gửi lại sau mất kết nối với lần thu mới.

## Giới hạn hiện tại

Khóa lần nhận một phần, treo tiền thừa, đối chiếu từng đơn và xử lý chênh lệch cần kiểm chứng hoặc triển khai tiếp. Dùng [kịch bản](quickstart.md) để ghi bằng chứng trước khi đóng mục 09.

## Nhận lại yêu cầu đã xử lý

API đối chiếu đơn, bưu cục, người nhận, phiếu, số dư trước lần nhận và số tiền với bút toán đã ghi. Yêu cầu trùng trả 0, không thêm dòng quỹ hoặc nhật ký. Hai lần nộp cùng số tiền có số dư trước khác nhau vẫn hợp lệ. Khóa hiện tại dựa trên tổng lũy kế và giả định tiền nhận chỉ tăng. Nếu bổ sung đảo thu cần tách mã thao tác độc lập trước khi cho phép giảm lũy kế.
