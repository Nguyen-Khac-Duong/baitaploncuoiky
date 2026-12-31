# RM-019 — Bảng giá và báo giá vận chuyển

## Dữ liệu đang sử dụng

KdeRates lưu JSON bảng hiện hành trên hồ sơ trưởng bưu cục. KdeRates_{PhienBan} lưu phiên bản trước. PhiVanChuyen là cước gốc của đơn con. KdeShopShipping và KdeSubsidy cần đối chiếu riêng theo nguồn tài trợ.

Migration `20261230072821_KdExpressLedger` tạo AppButToanVanChuyen và AppPhienDoiSoat. Các thuộc tính mở rộng dùng cột ExtraProperties sẵn có.

## Mô hình mục tiêu

Các tên dưới đây mô tả nghiệp vụ dự kiến. Đối chiếu với phần trên trước khi tạo bảng mới.

BangGiaCuoc, VungCuoc, BacTrongLuong, BaoGiaKien. Khóa phiên bản giá theo dịch vụ, vùng và thời điểm. Lưu phí gốc trước khi trừ voucher.

Nháp → đã duyệt → có hiệu lực → hết hiệu lực. Khi đặt đơn, tính lại giá từ dữ liệu server. Giữ giá của đơn đã xác nhận.

Dùng ID ổn định, khóa cạnh tranh và khóa chống xử lý lặp. Lưu thời gian máy chủ, tác nhân và lý do điều chỉnh. Không suy diễn lịch sử từ trạng thái cuối.

## Bổ sung triển khai ngày 30/12/2026

GioiHanGiao nhận giá trị 1–10. Đơn lưu KdeLimit, KdeReturnFee và KdeDeliveryDays khi đặt. Voucher dùng KdeBudget (0 là không giới hạn), KdeReserved, KdeSpent và KdeCarrierPercent. KdeExpressFunding là phần KDExpress chịu trên từng đơn. Sổ ghi cước ròng bằng cước gốc trừ phần này.
