# RM-022 — Phiên đối soát KDExpress, Shop và sàn

## Dữ liệu đang sử dụng

AppPhienDoiSoat lưu BuuCucId, CuaHangId, SoDon, TienShop, TrangThai và LyDo. KdeBatch và KdeStatus nằm trên từng đơn. Bút toán PAY tách TienShop, HoaHong, TaiTro, Cuoc, TraTruoc và QuyCod.

Migration `20261230072821_KdExpressLedger` tạo AppButToanVanChuyen và AppPhienDoiSoat. Các thuộc tính mở rộng dùng cột ExtraProperties sẵn có.

## Mô hình mục tiêu

Các tên dưới đây mô tả nghiệp vụ dự kiến. Đối chiếu với phần trên trước khi tạo bảng mới.

PhienDoiSoat, DongDoiSoat, ChungTuThanhToan, DieuChinh. Mỗi quyền hưởng tiền của một kiện chỉ được ghi có một lần. Tách ngày chốt và ngày thực trả.

Nháp → chờ xác nhận → đã chốt → đang thanh toán → đã thanh toán. Khiếu nại giữ dòng tranh chấp. Lỗi thanh toán thử lại cùng mã. Điều chỉnh bằng phiên sau.

Dùng ID ổn định, khóa cạnh tranh và khóa chống xử lý lặp. Lưu thời gian máy chủ, tác nhân và lý do điều chỉnh. Không suy diễn lịch sử từ trạng thái cuối.

## Bổ sung triển khai ngày 30/12/2026

REFUND đảo tiền shop, hoa hồng, cước và tài trợ sau quyết toán. KdeOriginalBatch liên kết phiên gốc. CASH_PAID chỉ giảm quỹ COD khi chưa chi phiên gốc. BANK_PAID xác nhận chuyển khoản mô phỏng. RETURN_FEE phân bổ theo bên chịu phí đã chọn.
