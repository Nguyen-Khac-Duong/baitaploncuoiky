# RM-020 — Kho bưu cục và bàn giao kiện

[Đặc tả](spec.md) · [Phân tích](analysis.md) · [Nghiên cứu](research.md) · [Mô hình](data-model.md) · [Kế hoạch](plan.md) · [Công việc](tasks.md) · [Chạy thử](quickstart.md)

## Chuẩn bị

Dùng cơ sở dữ liệu thử nghiệm đã áp dụng KdExpressLedger, API local cổng 44351 và Angular cổng 4200. Chuẩn bị shop, người mua, trưởng bưu cục và hai shipper riêng. Ghi số dư ban đầu và dùng mã đơn mới cho từng lượt.

Từ thư mục gốc, chạy ca tự động liên quan.

```powershell
dotnet test aspnet-core/test/testtttt88.Domain.Tests --no-restore --filter FullyQualifiedName~EnforcesCustodyAndReturnAfterThreeAttempts
```

## Ca 1

Tạo đơn có vận đơn, phân shipper lấy và xác nhận lấy. Bưu cục thực hiện IN. Kiểm tra mã kiện ở kho, người lấy cũ không còn được giao đơn.

## Ca 2

Thử IN lần hai và OUT trên kiện khác chưa nhập. Cả hai phải bị chặn. Phân người giao, thực hiện OUT đúng một lần. Tồn kho một kiện về 0.

## Ca 3

Mô phỏng ba lần giao thất bại. Nhập hoàn RETURN_IN, giao cho người trả bằng RETURN_OUT rồi RETURN_HANDOFF. Chỉ khi shop xác nhận mới khôi phục tồn bán. Đối chiếu người giữ từng bước.

## Ghi kết quả

Lưu mã đơn, vai trò, thao tác, giá trị trước và sau, mã chứng từ nếu có. Che thông tin cá nhân. Nếu chức năng chưa xuất hiện, ghi rõ bước bị chặn ở [checklist](../../docs/kdexpress-checklist.md#k06). Không đánh dấu đạt chỉ vì test Domain chạy xanh.

## Ca bổ sung kiểm tra sổ liên tục

Tạo biên bản ngoại lệ trên kiện đang ở kho. Thử xuất và xác nhận bị chặn. Xử lý biên bản có lý do, thử lại. Khi kiểm kê đối chiếu mã đơn. Thử nhập trùng, bỏ thiếu một kiện và ghi biên bản chênh lệch.

## Thử mất kiện tại kho

1. Dùng đơn thử có tiền hàng 1.000.000đ và cước 30.000đ. Sau khi nhập kho, lập biên bản, nhập lý do thiếu kiện và kiểm tra thao tác xuất bị chặn.
2. Mở Xử lý ngoại lệ, ghi kết luận rồi xác nhận Thất lạc. Kiểm tra số dư khả dụng shop tăng 1.000.000đ, không tính phí giao, không thu COD và không tăng tồn bán.
3. Kiểm tra ca có một lần nhập và một lần xuất vì thất lạc. Thử lại trên đơn đó phải bị từ chối. Xem lịch sử biên bản và mã bồi thường ở sổ bưu cục.
