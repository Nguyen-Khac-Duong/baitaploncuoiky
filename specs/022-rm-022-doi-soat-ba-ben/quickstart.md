# RM-022 — Phiên đối soát KDExpress, Shop và sàn

[Đặc tả](spec.md) · [Phân tích](analysis.md) · [Nghiên cứu](research.md) · [Mô hình](data-model.md) · [Kế hoạch](plan.md) · [Công việc](tasks.md) · [Chạy thử](quickstart.md)

## Chuẩn bị

Dùng cơ sở dữ liệu thử nghiệm đã áp dụng KdExpressLedger, API local cổng 44351 và Angular cổng 4200. Chuẩn bị shop, người mua, trưởng bưu cục và hai shipper riêng. Ghi số dư ban đầu và dùng mã đơn mới cho từng lượt.

Từ thư mục gốc, chạy ca tự động liên quan.

```powershell
dotnet test aspnet-core/test/testtttt88.Domain.Tests --no-restore --filter FullyQualifiedName~DisputedBatchMustBeVoidedBeforeReissueAndPaymentIsFinal
```

## Ca 1

Tạo hai đơn cùng shop, mỗi đơn hàng 100.000 đồng, cước 20.000 đồng, hoa hồng 5%, không giảm. Một đơn COD đã nộp đủ và một KDpay đã trả. Bảng kê phải ghi shop 190.000, sàn 10.000 và cước 40.000 đồng.

## Ca 2

Thử đưa một đơn vào phiên khác, thử chi trước duyệt. Sau khi bị chặn, shop khiếu nại có lý do. Bưu cục hủy và lập lại. Shop duyệt, chi một lần, thử chi lại và kiểm tra ví chỉ tăng 190.000 đồng.

## Ca 3

So từng dòng CSV với màn hình và sổ. Dùng tài khoản shop khác để kiểm tra cách ly. Thử phiên âm và mô phỏng lỗi giữa ghi sổ với ghi ví trên DB thử nghiệm, kiểm tra rollback.

## Ghi kết quả

Lưu mã đơn, vai trò, thao tác, giá trị trước và sau, mã chứng từ nếu có. Che thông tin cá nhân. Nếu chức năng chưa xuất hiện, ghi rõ bước bị chặn ở [checklist](../../docs/kdexpress-checklist.md#k10). Không đánh dấu đạt chỉ vì test Domain chạy xanh.

## Kiểm tra bổ sung sau khi chi

Mở bảng kê bằng tài khoản chủ shop, xuất CSV và Excel. So mức tài trợ và cước ròng. Trả đơn sau chi, kiểm tra chỉ đảo một lần. Kiểm định hàng hỏng phải giữ nguyên tồn bán. Chọn bên chịu phí hoàn, nhập lý do và thử hạch toán lần hai.
