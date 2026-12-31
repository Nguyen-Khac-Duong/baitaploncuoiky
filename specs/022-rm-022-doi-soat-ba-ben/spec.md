# RM-022 — Phiên đối soát KDExpress, Shop và sàn

**Đặc tả mới · Chưa nghiệm thu**

[Đặc tả](spec.md) · [Phân tích](analysis.md) · [Nghiên cứu](research.md) · [Mô hình](data-model.md) · [Kế hoạch](plan.md) · [Công việc](tasks.md) · [Chạy thử](quickstart.md)

## Người dùng và quyền thao tác

Bưu cục lập bảng kê riêng cho từng shop. Chủ shop duyệt hoặc khiếu nại. Bưu cục chi sau duyệt. Sàn theo dõi hoa hồng và tài trợ.

## Ranh giới nghiệp vụ

Bưu cục lập phiên, Shop đối chiếu, sàn giám sát và xác nhận phần liên quan. RM-009 quản lý ví Shop, RM-014 xử lý chuyển tiền. Không cần tạo ví Admin.

Phối hợp với [RM-005](../005-rm-005-gio-hang/spec.md) · [RM-009](../009-rm-009-vi-tien-escrow/spec.md) · [RM-010](../010-rm-010-tra-hang-hoan-tien/spec.md) · [RM-013](../013-rm-013-quan-tri-san-admin/spec.md) · [RM-014](../014-rm-014-vi-kdpay/spec.md) · [RM-019](../019-rm-019-bang-gia-cuoc/spec.md) · [RM-021](../021-rm-021-quy-cod/spec.md).

## Luồng xử lý

Nháp → chờ xác nhận → đã chốt → đang thanh toán → đã thanh toán. Khiếu nại giữ dòng tranh chấp. Lỗi thanh toán thử lại cùng mã. Điều chỉnh bằng phiên sau.

## Yêu cầu

- 10.01 — Chọn đơn đủ điều kiện. COD đã nộp đủ, trả trước có chứng từ, không còn tranh chấp hoặc đã chốt. Tách nguồn đang giữ tiền.
- 10.02 — Lập bản nháp thủ công và định kỳ cuối ngày. Bảng kê theo shop cho xem, xác nhận, khiếu nại, chốt và xuất Excel.
- 10.03 — Tách chốt, đang thanh toán, đã thanh toán và lỗi. Ghi có ví duy nhất khi xác nhận trả thành công. Thử lại dùng cùng mã giao dịch.
- 10.04 — Đối soát hoa hồng trừ tài trợ và khoản phải trả KDExpress. Hỗ trợ số âm chuyển kỳ sau và thanh toán hai chiều.
- 10.05 — Giữ nguyên lịch sử khi cần sửa sai. Gắn bút toán điều chỉnh vào kỳ tiếp theo. Ngăn xử lý song song và rollback khi bất kỳ sổ nào lỗi.

## Hợp đồng nghiệp vụ dự kiến

Lọc theo đối tác và kỳ, tạo bảng kê, chốt phiên, ghi nhận thanh toán và xuất Excel. Kiểm tra nguồn trả trước hoặc chứng từ nhận đủ COD. Ghi hai vế và tham chiếu ví trong cùng giao dịch khi cùng DB.

## Tiêu chí nghiệm thu

- 10.AC1 — COD và KDpay cho cùng giá trị hàng có cùng phần shop, không cộng tổng tiền hai lần.
- 10.AC2 — Một đơn không thể nằm trong hai phiên thanh toán thành công cùng loại. Hỏng giữa chừng không làm lệch số dư.
- 10.AC3 — Phiên âm không ghi có âm tùy tiện. Excel và màn hình khớp từng dòng cả khi lọc nhiều shop.

[Checklist chính](../../docs/kdexpress-checklist.md#k10) lưu trạng thái thực hiện. Các con số ví dụ là dữ liệu kiểm thử.

<!-- CURRENT-BASELINE-2026-12-31 -->
## Bản cập nhật đối chiếu mã nguồn ngày 31/12/2026

**RM-022 — Đối soát vận chuyển và doanh thu**

Hai luồng độc lập. KDExpress CARRIER_CLEAR với sàn ghi cước và trừ COD một lần, chưa ghi ví shop. Owner DRAFT/APPROVE với sàn mới PAY ví shop. Số chuyển sàn = COD - cước hãng, âm là sàn trả hãng. Không lộ hoa hồng, voucher sàn và tiền shop cho carrier. FEE_PLATFORM/FEE_EXPRESS ở bưu cục; FEE_SHOP do sàn thu lại từ shop sau xác minh, không trả hãng lần hai.

Nguồn đối chiếu trong aspnet-core/src/testtttt88 hoặc Angular
Application/DonHangs/DonHangAppService.cs; Domain/DonHangs/ButToanVanChuyen.cs

Phần cập nhật này thay thế nội dung cũ mâu thuẫn về nghiệp vụ. Các kịch bản còn phù hợp phía trên được giữ lại. Trạng thái thực hiện cần đối chiếu code và kiểm thử, không suy ra nghiệm thu toàn hệ thống từ nhãn Completed hoặc Chưa nghiệm thu cũ. Quy tắc xuyên phân hệ và hướng chuyển Java nằm tại [README](../../README.md).
