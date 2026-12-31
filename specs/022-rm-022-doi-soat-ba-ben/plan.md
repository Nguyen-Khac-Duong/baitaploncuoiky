# RM-022 — Phiên đối soát KDExpress, Shop và sàn

1. Rà soát phụ thuộc và dữ liệu cũ theo [đặc tả](spec.md). Bưu cục lập phiên, Shop đối chiếu, sàn giám sát và xác nhận phần liên quan. RM-009 quản lý ví Shop, RM-014 xử lý chuyển tiền. Không cần tạo ví Admin.
2. Viết test Domain cho các bất biến trong [mô hình](data-model.md). Thử migration trên bản sao.
3. Triển khai Contracts, Application và giao diện theo quyền. Lọc theo đối tác và kỳ, tạo bảng kê, chốt phiên, ghi nhận thanh toán và xuất Excel. Kiểm tra nguồn trả trước hoặc chứng từ nhận đủ COD. Ghi hai vế và tham chiếu ví trong cùng giao dịch khi cùng DB.
4. Thử hai yêu cầu đồng thời, rollback, tài khoản sai quyền và các ca AC. Cập nhật [checklist](../../docs/kdexpress-checklist.md#k10).

## Điểm tích hợp

- RM-021 và RM-006 → RM-009, RM-014, RM-008 và RM-013
- Domain xử lý qua `PhienDoiSoat.Change`. Application điều phối trong `DonHangAppService.cs`.
- Kiểm tra hợp đồng của `IDonHangAppService` và Angular `du-lieu.service.ts` với POST dieu-phoi, GET bang-ke?phien=…, GET so-van-chuyen.
- Đối chiếu [dữ liệu thực tế](data-model.md) trước khi sửa schema.

## Phần cần hoàn thiện

Thanh toán phiên âm, điều chỉnh sau chi, xuất Excel và rollback lỗi giữa giao dịch. Chạy [ba ca thủ công](quickstart.md), ghi kết quả từng ca và cập nhật [phân tích](analysis.md).
