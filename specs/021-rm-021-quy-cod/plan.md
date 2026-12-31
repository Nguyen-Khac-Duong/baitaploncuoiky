# RM-021 — Quỹ COD và công nợ nhân viên

1. Rà soát phụ thuộc và dữ liệu cũ theo [đặc tả](spec.md). Shipper lập phiếu. Người kiểm đếm độc lập duyệt khoản thực nhận. RM-017 hiển thị phiếu cá nhân. RM-022 đọc số đã thu đủ.
2. Viết test Domain cho các bất biến trong [mô hình](data-model.md). Thử migration trên bản sao.
3. Triển khai Contracts, Application và giao diện theo quyền. Nhận danh sách đơn của shipper, mã phiếu và mã lần kiểm đếm. Trả số còn thiếu từng dòng và trạng thái. Cùng khóa gửi lại không ghi thêm tiền.
4. Thử hai yêu cầu đồng thời, rollback, tài khoản sai quyền và các ca AC. Cập nhật [checklist](../../docs/kdexpress-checklist.md#k09).

## Điểm tích hợp

- RM-017 → RM-021 → RM-022 và RM-009
- Domain xử lý qua `KdExpressManager.Submit và Receive`. Application điều phối trong `DonHangAppService.cs`.
- Kiểm tra hợp đồng của `IDonHangAppService` và Angular `du-lieu.service.ts` với POST nop-tien-cod, POST dieu-phoi, GET so-van-chuyen.
- Đối chiếu [dữ liệu thực tế](data-model.md) trước khi sửa schema.

## Phần cần hoàn thiện

Khóa lần nhận một phần, treo tiền thừa, đối chiếu từng đơn và xử lý chênh lệch. Chạy [ba ca thủ công](quickstart.md), ghi kết quả từng ca và cập nhật [phân tích](analysis.md).
