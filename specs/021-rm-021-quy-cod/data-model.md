# RM-021 — Quỹ COD và công nợ nhân viên

## Dữ liệu đang sử dụng

KdeReceipt là mã phiếu trên đơn. KdeReceived là tổng đã nhận. DaNopCod chỉ bật khi đủ. AppButToanVanChuyen có NoShipper, QuyCod và khóa duy nhất (DonHangId, Khoa). OPENING_COD ghi nợ đầu kỳ khi lập phiếu cũ thiếu dòng giao.

Migration `20261230072821_KdExpressLedger` tạo AppButToanVanChuyen và AppPhienDoiSoat. Các thuộc tính mở rộng dùng cột ExtraProperties sẵn có.

## Mô hình mục tiêu

Các tên dưới đây mô tả nghiệp vụ dự kiến. Đối chiếu với phần trên trước khi tạo bảng mới.

PhieuNopCod, DongPhieuCod, GiaoDichQuy, CaQuy. Tách số phải thu, thực nhận, đã phân bổ, thiếu, thừa và điều chỉnh. Không cộng quỹ thu hộ vào doanh thu.

Phát sinh nợ → lập phiếu → nhận một phần hoặc đủ → đối chiếu từng đơn. Tiền thừa tách thành khoản treo. Mở điều chỉnh có lý do và tham chiếu phiếu gốc.

Dùng ID ổn định, khóa cạnh tranh và khóa chống xử lý lặp. Lưu thời gian máy chủ, tác nhân và lý do điều chỉnh. Không suy diễn lịch sử từ trạng thái cuối.

## Bổ sung triển khai ngày 30/12/2026

AppCaBuuCuc chỉ lưu lịch sử. Tra cứu nhập xuất theo vận đơn và tính quỹ liên tục từ các dòng QuyCod. EXCESS tăng quỹ, EXCESS_RETURN ghi giảm khi trả tiền thừa.
