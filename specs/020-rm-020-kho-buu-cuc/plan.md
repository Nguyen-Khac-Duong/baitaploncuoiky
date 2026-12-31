# RM-020 — Kho bưu cục và bàn giao kiện

1. Rà soát phụ thuộc và dữ liệu cũ theo [đặc tả](spec.md). Bưu cục kiểm nhận. Nhân viên lấy, giao hoặc trả shop ký nhận kiện được giao. RM-015 quản lý mã vận đơn, RM-017 quản lý nhiệm vụ.
2. Viết test Domain cho các bất biến trong [mô hình](data-model.md). Thử migration trên bản sao.
3. Triển khai Contracts, Application và giao diện theo quyền. Quét nhận, nhập, xuất và kiểm kê theo mã kiện, phiên bản, ca và người nhận. Trả người giữ, thời gian và mã phiếu. Từ chối quét sai chặng.
4. Thử hai yêu cầu đồng thời, rollback, tài khoản sai quyền và các ca AC. Cập nhật [checklist](../../docs/kdexpress-checklist.md#k06).

## Điểm tích hợp

- RM-015 → RM-017 → RM-006, RM-010 và RM-012
- Domain xử lý qua `KdExpressManager.Move`. Application điều phối trong `DonHangAppService.cs`.
- Kiểm tra hợp đồng của `IDonHangAppService` và Angular `du-lieu.service.ts` với POST dieu-phoi.
- Đối chiếu [dữ liệu thực tế](data-model.md) trước khi sửa schema.

## Phần cần hoàn thiện

Kiểm kê thực tế, mất kiện, xử lý lô nhận thiếu và tra cứu lần quét cuối. Chạy [ba ca thủ công](quickstart.md), ghi kết quả từng ca và cập nhật [phân tích](analysis.md).
