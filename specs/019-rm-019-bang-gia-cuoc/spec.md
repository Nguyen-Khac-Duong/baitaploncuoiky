# RM-019 — Bảng giá và báo giá vận chuyển

**Đặc tả mới · Chưa nghiệm thu**

[Đặc tả](spec.md) · [Phân tích](analysis.md) · [Nghiên cứu](research.md) · [Mô hình](data-model.md) · [Kế hoạch](plan.md) · [Công việc](tasks.md) · [Chạy thử](quickstart.md)

## Người dùng và quyền thao tác

Bưu cục cấu hình giá. Người mua chọn dịch vụ và xem tổng tiền trước khi đặt. Shop khai báo kích thước kiện.

## Ranh giới nghiệp vụ

Lead quản lý giá. Shop cung cấp dữ liệu kiện. Checkout nhận báo giá, không sửa đơn giá. RM-005 quản lý giỏ và xác nhận đặt hàng.

Phối hợp với [RM-004](../004-rm-004-quan-ly-san-pham/spec.md) · [RM-005](../005-rm-005-gio-hang/spec.md) · [RM-008](../008-rm-008-kenh-nguoi-ban/spec.md).

## Luồng xử lý

Nháp → đã duyệt → có hiệu lực → hết hiệu lực. Khi đặt đơn, tính lại giá từ dữ liệu server. Giữ giá của đơn đã xác nhận.

## Yêu cầu

- 03.01 — Shop khai địa chỉ lấy và trả, khối lượng gram, kích thước cm. Chuẩn hóa vùng đi và vùng đến. Chặn dữ liệu thiếu hoặc báo rõ phương án dự phòng.
- 03.02 — Lead tạo bảng giá tiêu chuẩn, nhanh, nội thành, nội tỉnh, liên tỉnh, vùng xa. Kiểm tra thời gian chồng lấn, cước âm, trọng lượng quy đổi và làm tròn bước.
- 03.03 — Một bộ tính cước Domain dùng cho cả báo giá và tạo đơn. Phân từng shop, phân kiện nếu cần. Không tin phí từ client.
- 03.04 — Checkout đổi địa chỉ, số lượng, voucher hoặc dịch vụ phải báo giá lại. Hiện phí từng kiện và tổng tiền trước thanh toán, đồng bộ QR, KDpay và số thu COD.
- 03.05 — Lưu ảnh chụp giá, phí hoàn và bên chịu phí. Giá thay đổi phải yêu cầu khách xác nhận lại trước khi trừ ví.

## Hợp đồng nghiệp vụ dự kiến

Báo giá nhận shop, điểm nhận, dòng sản phẩm và dịch vụ. Trả cước từng kiện, khoản phụ thu, phiên bản và tổng cước. Giá hết hạn yêu cầu xác nhận lại.

## Tiêu chí nghiệm thu

- 03.AC1 — Ba shop cước 15.000, 20.000, 30.000 phải cộng 65.000 đúng một lần.
- 03.AC2 — Kiện sát ngưỡng và vượt ngưỡng 1g tính đúng. Sửa bảng giá không làm đổi đơn đã đặt.
- 03.AC3 — Đơn trả trước đủ tiền gồm cước có số cần thu khi giao bằng 0.

[Checklist chính](../../docs/kdexpress-checklist.md#k03) lưu trạng thái thực hiện. Các con số ví dụ là dữ liệu kiểm thử.

<!-- CURRENT-BASELINE-2026-12-31 -->
## Bản cập nhật đối chiếu mã nguồn ngày 31/12/2026

**RM-019 — Bảng cước**

Bưu cục công bố giá theo vùng, trọng lượng, kích thước và dịch vụ hiện có trong BangCuoc. Chụp phiên bản báo giá khi checkout. Chưa có căn cứ khẳng định tính km bản đồ trực tiếp. Freeship shop/sàn vẫn trả đủ cước hãng.

Nguồn đối chiếu trong aspnet-core/src/testtttt88 hoặc Angular
Domain/DonHangs/CuocVanChuyen.cs; Application/DonHangs/DonHangAppService.Cuoc.cs

Phần cập nhật này thay thế nội dung cũ mâu thuẫn về nghiệp vụ. Các kịch bản còn phù hợp phía trên được giữ lại. Trạng thái thực hiện cần đối chiếu code và kiểm thử, không suy ra nghiệm thu toàn hệ thống từ nhãn Completed hoặc Chưa nghiệm thu cũ. Quy tắc xuyên phân hệ và hướng chuyển Java nằm tại [README](../../README.md).
