# RM-020 — Kho bưu cục và bàn giao kiện

## Dữ liệu đang sử dụng

KdeOffice xác định bưu cục. KdeStage là chặng hiện hành. ShipperId chỉ người được phân công, cần đọc cùng chặng để xác định đã nhận thực tế hay chưa. AppButToanVanChuyen lưu sự kiện điều phối có mã chứng từ.

Migration `20261230072821_KdExpressLedger` tạo AppButToanVanChuyen và AppPhienDoiSoat. Các thuộc tính mở rộng dùng cột ExtraProperties sẵn có.

## Mô hình mục tiêu

Các tên dưới đây mô tả nghiệp vụ dự kiến. Đối chiếu với phần trên trước khi tạo bảng mới.

PhieuKho, DongPhieuKho, BanGiaoKien, BienBanKiemKe. Mỗi mã kiện chỉ có một nơi giữ hiện hành. Lưu người giao và người nhận độc lập.

Đã lấy → nhập kho → xuất giao → giao xong hoặc nhập lại để giao tiếp. Nhánh hoàn qua kho hoàn → xuất trả → shop xác nhận. Kiện lỗi vào khu chờ xử lý.

Dùng ID ổn định, khóa cạnh tranh và khóa chống xử lý lặp. Lưu thời gian máy chủ, tác nhân và lý do điều chỉnh. Không suy diễn lịch sử từ trạng thái cuối.

## Bổ sung triển khai ngày 30/12/2026

AppCaBuuCuc chỉ lưu lịch sử. Tra cứu nhập xuất theo vận đơn và tính quỹ liên tục từ các dòng QuyCod. EXCESS tăng quỹ, EXCESS_RETURN ghi giảm khi trả tiền thừa.

## Dữ liệu biên bản và bồi thường

KdeIncident giữ lý do đang mở. Khi xử lý, lưu KdeLossStage, KdeLossReason, KdeCompensation và chặng LOST. Bút toán LOSS và LOSS_STOCK dùng chung khóa LOSS theo đơn, có mã BT liên kết khoản ghi có ví shop. KDExpress theo dõi tiền bồi thường riêng với cước và quỹ COD. KdeStockAt lưu lần nhập gần nhất.
