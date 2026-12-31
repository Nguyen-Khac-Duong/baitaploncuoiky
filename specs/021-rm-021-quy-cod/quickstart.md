# RM-021 — Quỹ COD và công nợ nhân viên

[Đặc tả](spec.md) · [Phân tích](analysis.md) · [Nghiên cứu](research.md) · [Mô hình](data-model.md) · [Kế hoạch](plan.md) · [Công việc](tasks.md) · [Chạy thử](quickstart.md)

## Chuẩn bị

Dùng cơ sở dữ liệu thử nghiệm đã áp dụng KdExpressLedger, API local cổng 44351 và Angular cổng 4200. Chuẩn bị shop, người mua, trưởng bưu cục và hai shipper riêng. Ghi số dư ban đầu và dùng mã đơn mới cho từng lượt.

Từ thư mục gốc, chạy ca tự động liên quan.

```powershell
dotnet test aspnet-core/test/testtttt88.Domain.Tests --no-restore --filter FullyQualifiedName~PendingReturnKeepsCashDebtButBlocksPayout
```

## Ca 1

Giao COD 1.030.000 đồng, lập phiếu. Kiểm tra nợ vẫn là 1.030.000 đồng. Trưởng bưu cục nhận 1.000.000 đồng, còn 30.000 đồng và chưa được lập bảng kê trả shop.

## Ca 2

Thử tự duyệt, nhận vượt 30.000 đồng và gửi đồng thời hai lần phần còn lại. Chỉ một khoản hợp lệ được ghi. Đối chiếu tổng nợ bằng 0, quỹ tăng 1.030.000 đồng trước chi.

## Ca 3

Lặp với đơn khác, yêu cầu trả hàng sau lần nhận đầu. Vẫn nộp được phần còn lại nhưng phải chặn chi. So tồn đầu cộng thu trừ chi với tiền kiểm đếm khi bàn giao.

## Ghi kết quả

Lưu mã đơn, vai trò, thao tác, giá trị trước và sau, mã chứng từ nếu có. Che thông tin cá nhân. Nếu chức năng chưa xuất hiện, ghi rõ bước bị chặn ở [checklist](../../docs/kdexpress-checklist.md#k09). Không đánh dấu đạt chỉ vì test Domain chạy xanh.

## Biên nhận và gửi lại

1. Mở Biên nhận COD trên đơn của shipper ngay khi lập phiếu. Chưa có thực thu thì chưa có nút in.
2. Nhận từng phần. Gửi lại đúng yêu cầu cũ trong môi trường thử, kiểm tra phản hồi 0 và số dòng RECEIVE giữ nguyên. Mở lại biên nhận ở cả hai vai trò, in và so từng mã giao dịch.
3. Gọi GET /api/app/don-hang/bien-nhan-cod/{donHangId} bằng tài khoản shipper khác và trưởng bưu cục khác. Không được trả dòng nào của người nộp. Kiểm tra cùng phiếu nhiều đơn chỉ in dòng thuộc đơn đang chọn.

## Ca bổ sung kiểm tra sổ liên tục

Dùng phiếu 1.030.000đ, nhận 1.100.000đ. Kiểm tra 70.000đ treo riêng rồi trả lại đúng một lần. Đối chiếu sổ COD với tiền thực đếm và thử gửi lại chứng từ.
