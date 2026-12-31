# RM-022 — Phiên đối soát KDExpress, Shop và sàn

[Đặc tả](spec.md) · [Phân tích](analysis.md) · [Nghiên cứu](research.md) · [Mô hình](data-model.md) · [Kế hoạch](plan.md) · [Công việc](tasks.md) · [Chạy thử](quickstart.md)

## Tác nhân và quyền

Bưu cục lập bảng kê riêng cho từng shop. Chủ shop duyệt hoặc khiếu nại. Bưu cục chi sau duyệt. Sàn theo dõi hoa hồng và tài trợ.

## Ma trận truy vết

| Yêu cầu | Bước chạy thử | Đối chiếu |
|---|---|---|
| 10.AC1 — COD và KDpay cho cùng giá trị hàng có cùng phần shop, không cộng tổng tiền hai lần. | 1 | [Dữ liệu](data-model.md) và [ca 1](quickstart.md#ca-1) |
| 10.AC2 — Một đơn không thể nằm trong hai phiên thanh toán thành công cùng loại. Hỏng giữa chừng không làm lệch số dư. | 2 | [Dữ liệu](data-model.md) và [ca 2](quickstart.md#ca-2) |
| 10.AC3 — Phiên âm không ghi có âm tùy tiện. Excel và màn hình khớp từng dòng cả khi lọc nhiều shop. | 3 | [Dữ liệu](data-model.md) và [ca 3](quickstart.md#ca-3) |

## Đánh giá mức sẵn sàng

Test `DisputedBatchMustBeVoidedBeforeReissueAndPaymentIsFinal` kiểm tra một phần quy tắc Domain. Kết quả test này chưa bao phủ toàn bộ ba tiêu chí trên.

Ví và sổ phải thay đổi trong cùng giao dịch. Nếu chi thất bại cần giữ phiên có thể thử lại. Sau khi chi, sửa sai bằng chứng từ điều chỉnh tham chiếu dòng gốc để giữ lịch sử.

**Còn mở** — Thanh toán phiên âm, điều chỉnh sau chi, xuất Excel và rollback lỗi giữa giao dịch. Ghi bằng chứng tại [nhóm 10](../../docs/kdexpress-checklist.md#k10).
