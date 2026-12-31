# RM-020 — Kho bưu cục và bàn giao kiện

[Đặc tả](spec.md) · [Phân tích](analysis.md) · [Nghiên cứu](research.md) · [Mô hình](data-model.md) · [Kế hoạch](plan.md) · [Công việc](tasks.md) · [Chạy thử](quickstart.md)

## Quyết định nghiệp vụ

Tách chặng vận chuyển khỏi trạng thái mua hàng giúp truy người giữ kiện dù khách chỉ thấy đang giao. Khi kho nhận, phải bỏ phân công cũ để shipper lấy không tiếp tục xuất kiện theo quyền cũ.

## Phụ thuộc và nguồn kiểm chứng

RM-015 → RM-017 → RM-006, RM-010 và RM-012

Đối chiếu `KdExpressManager.Move` trong Domain/DonHangs với `DonHangAppService.cs` trong Application/DonHangs. Hợp đồng qua IDonHangAppService và du-lieu.service.ts dùng các đường dẫn dưới /api/app/don-hang/.

- POST dieu-phoi

## Rủi ro và cách phân biệt khi kiểm tra

Bàn giao một lô có thể thiếu một kiện. Cần lưu kết quả từng mã và cô lập kiện sai tuyến. Kiểm kê dùng tồn đầu cộng nhập trừ xuất, so từng mã với thực tế trước khi chốt lệch.

## Giới hạn hiện tại

Kiểm kê thực tế, mất kiện, xử lý lô nhận thiếu và tra cứu lần quét cuối cần kiểm chứng hoặc triển khai tiếp. Dùng [kịch bản](quickstart.md) để ghi bằng chứng trước khi đóng mục 06.
