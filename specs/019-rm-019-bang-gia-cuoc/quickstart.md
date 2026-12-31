# RM-019 — Bảng giá và báo giá vận chuyển

[Đặc tả](spec.md) · [Phân tích](analysis.md) · [Nghiên cứu](research.md) · [Mô hình](data-model.md) · [Kế hoạch](plan.md) · [Công việc](tasks.md) · [Chạy thử](quickstart.md)

## Chuẩn bị

Dùng cơ sở dữ liệu thử nghiệm đã áp dụng KdExpressLedger, API local cổng 44351 và Angular cổng 4200. Chuẩn bị shop, người mua, trưởng bưu cục và hai shipper riêng. Ghi số dư ban đầu và dùng mã đơn mới cho từng lượt.

Từ thư mục gốc, chạy ca tự động liên quan.

```powershell
dotnet test aspnet-core/test/testtttt88.Domain.Tests --no-restore --filter FullyQualifiedName~QuoteUsesHigherWeightAndRoundsUpSteps
```

## Ca 1

Báo giá ba shop có mức 15.000, 20.000 và 30.000 đồng. Chọn thanh toán COD rồi kiểm tra từng dòng và tổng cước 65.000 đồng.

## Ca 2

Dùng kiện không cồng kềnh có trọng lượng quy đổi nhỏ hơn cân thực. Đổi từ 1.000 g lên 1.001 g, mức mặc định tăng 5.000 đồng. Đổi bảng giá ở phiên khác trước khi đặt và kiểm tra yêu cầu xác nhận lại.

## Ca 3

Đặt đơn trả trước, kiểm tra tổng trừ ví có cước và số COD bằng 0. Đổi bảng giá lần nữa và mở lại đơn cũ để xác nhận cước không đổi.

## Ghi kết quả

Lưu mã đơn, vai trò, thao tác, giá trị trước và sau, mã chứng từ nếu có. Che thông tin cá nhân. Nếu chức năng chưa xuất hiện, ghi rõ bước bị chặn ở [checklist](../../docs/kdexpress-checklist.md#k03). Không đánh dấu đạt chỉ vì test Domain chạy xanh.

## Ca bổ sung kiểm tra sổ liên tục

Đặt cước 30.000đ, voucher freeship 20.000đ do KDExpress tài trợ 40%. Khách trả 10.000đ tiền giao, KDExpress tài trợ 8.000đ, sàn chịu 12.000đ. Kiểm tra bảng kê cước ròng 22.000đ và giá trị giữ, chi, giải phóng khi hủy.
