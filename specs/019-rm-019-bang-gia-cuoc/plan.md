# RM-019 — Bảng giá và báo giá vận chuyển

1. Rà soát phụ thuộc và dữ liệu cũ theo [đặc tả](spec.md). Lead quản lý giá. Shop cung cấp dữ liệu kiện. Checkout nhận báo giá, không sửa đơn giá. RM-005 quản lý giỏ và xác nhận đặt hàng.
2. Viết test Domain cho các bất biến trong [mô hình](data-model.md). Thử migration trên bản sao.
3. Triển khai Contracts, Application và giao diện theo quyền. Báo giá nhận shop, điểm nhận, dòng sản phẩm và dịch vụ. Trả cước từng kiện, khoản phụ thu, phiên bản và tổng cước. Giá hết hạn yêu cầu xác nhận lại.
4. Thử hai yêu cầu đồng thời, rollback, tài khoản sai quyền và các ca AC. Cập nhật [checklist](../../docs/kdexpress-checklist.md#k03).

## Điểm tích hợp

- RM-004 → RM-005 → RM-006, RM-009 và RM-014
- Domain xử lý qua `BangCuoc`. Application điều phối trong `DonHangAppService.Cuoc.cs`.
- Kiểm tra hợp đồng của `IDonHangAppService` và Angular `du-lieu.service.ts` với POST bao-gia, GET bang-cuoc, POST luu-bang-cuoc.
- Đối chiếu [dữ liệu thực tế](data-model.md) trước khi sửa schema.

## Phần cần hoàn thiện

Lịch hiệu lực chồng lấn, tách nhiều kiện cùng shop và thay giá giữa hai lần thanh toán. Chạy [ba ca thủ công](quickstart.md), ghi kết quả từng ca và cập nhật [phân tích](analysis.md).
