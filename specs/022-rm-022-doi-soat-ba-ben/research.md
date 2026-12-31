# RM-022 — Phiên đối soát KDExpress, Shop và sàn

[Đặc tả](spec.md) · [Phân tích](analysis.md) · [Nghiên cứu](research.md) · [Mô hình](data-model.md) · [Kế hoạch](plan.md) · [Công việc](tasks.md) · [Chạy thử](quickstart.md)

## Quyết định nghiệp vụ

Tách lúc shop duyệt khỏi lúc chi để tranh chấp không ghi tăng ví. Đối soát theo đơn con vì đơn tổng có thể gồm nhiều shop, nhiều cước và thời điểm giao khác nhau.

## Phụ thuộc và nguồn kiểm chứng

RM-021 và RM-006 → RM-009, RM-014, RM-008 và RM-013

Đối chiếu `PhienDoiSoat.Change` trong Domain/DonHangs với `DonHangAppService.cs` trong Application/DonHangs. Hợp đồng qua IDonHangAppService và du-lieu.service.ts dùng các đường dẫn dưới /api/app/don-hang/.

- POST dieu-phoi, GET bang-ke?phien=…, GET so-van-chuyen

## Rủi ro và cách phân biệt khi kiểm tra

Ví và sổ phải thay đổi trong cùng giao dịch. Nếu chi thất bại cần giữ phiên có thể thử lại. Sau khi chi, sửa sai bằng chứng từ điều chỉnh tham chiếu dòng gốc để giữ lịch sử.

## Giới hạn hiện tại

Thanh toán phiên âm, điều chỉnh sau chi, xuất Excel và rollback lỗi giữa giao dịch cần kiểm chứng hoặc triển khai tiếp. Dùng [kịch bản](quickstart.md) để ghi bằng chứng trước khi đóng mục 10.
