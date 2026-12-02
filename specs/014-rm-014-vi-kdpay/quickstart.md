# Quickstart & Verification: RM-014 — Cổng Ví Điện Tử KDpay & Rút Tiền 3 Tầng

## 1. Cấu hình SMTP
Điền Gmail và App Password 16 ký tự vào `SmtpSettings` trong `aspnet-core/src/testtttt88.HttpApi.Host/appsettings.json` rồi khởi động Backend (`https://localhost:44351`).

## 2. Kịch bản Kiểm thử
1. **Rút `< 10tr/ngày`**: Mở `/vi-kdpay` -> Rút `5.000.000 đ` -> Bước 1 (Thông tin) -> Bước 2 (PIN 6 số) -> Giải ngân tức thì.
2. **Rút `10tr - < 50tr/ngày`**: Rút `20.000.000 đ` -> Bước 1 -> Bước 2 (PIN) -> Bước 3 (Tự động gửi Gmail OTP, nhập 6 số OTP) -> Giải ngân tức thì.
3. **Rút `>= 50tr` hoặc vượt hạn mức tự động ngày**: Rút `50.000.000 đ` (hoặc 6 lần `9.999.999 đ`) -> Tiền đóng băng, hiển thị `⏳ Đang chờ Admin duyệt rút` và badge `Chờ Admin duyệt` -> Admin duyệt tại `/admin/rut-tien`.
4. **Phân trang lịch sử**: Kiểm tra hiển thị 6 giao dịch/trang và nút `← Trước` / `Sau →`.
