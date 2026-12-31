# RM-019 — Bảng giá và báo giá vận chuyển

[Đặc tả](spec.md) · [Phân tích](analysis.md) · [Nghiên cứu](research.md) · [Mô hình](data-model.md) · [Kế hoạch](plan.md) · [Công việc](tasks.md) · [Chạy thử](quickstart.md)

## Quyết định nghiệp vụ

Giá gắn với từng shop vì điểm gửi có thể khác nhau. Áp một mức cho cả giỏ làm mất cước khi tách đơn. Tính trên máy chủ cả lúc báo giá và lúc tạo đơn để phát hiện yêu cầu cũ hoặc phí bị sửa.

## Phụ thuộc và nguồn kiểm chứng

RM-004 → RM-005 → RM-006, RM-009 và RM-014

Đối chiếu `BangCuoc` trong Domain/DonHangs với `DonHangAppService.Cuoc.cs` trong Application/DonHangs. Hợp đồng qua IDonHangAppService và du-lieu.service.ts dùng các đường dẫn dưới /api/app/don-hang/.

- POST bao-gia, GET bang-cuoc, POST luu-bang-cuoc

## Rủi ro và cách phân biệt khi kiểm tra

Địa chỉ dạng chuỗi thiếu chuẩn hóa có thể xếp sai vùng. Cần chuẩn hóa địa giới và hiển thị rõ khi dùng cân nặng ước tính. Chưa chốt chính sách ưu tiên khi vùng xa giao với nội tỉnh.

## Giới hạn hiện tại

Lịch hiệu lực chồng lấn, tách nhiều kiện cùng shop và thay giá giữa hai lần thanh toán cần kiểm chứng hoặc triển khai tiếp. Dùng [kịch bản](quickstart.md) để ghi bằng chứng trước khi đóng mục 03.
