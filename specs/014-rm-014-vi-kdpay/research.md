# Phase 0 Research: RM-014 — Cổng Ví Điện Tử KDpay & Rút Tiền 3 Tầng

## 1. Phân tích Nghiệp vụ Tài chính (Cơ chế A)
- **Tách Cổng Ví Độc Lập**: Route `/vi-kdpay` đặt ở cấp root trong `app.routes.ts` giúp cả Buyer và Seller thao tác liền mạch mà không bị dính layout Sàn mua sắm.
- **Phân tầng 3 cấp & Cộng dồn Hạn mức Tự động Ngày**:
  - Chỉ cộng dồn các lệnh giải ngân tự động (`MoTa.Contains("Giải ngân tức thì")`) trong ngày, không cộng các lệnh `>= 50tr` đã qua Admin duyệt.
  - Ngăn chặn đồng thời chiêu chia nhỏ `9.999.999 đ` (lách OTP) và `49.999.999 đ` (lách Admin duyệt).

## 2. Quyết định Kỹ thuật
| Hạng mục | Giải pháp chọn | Lý do |
|---|---|---|
| **Xác thực 2FA rút tiền** | PIN 6 số (SHA256) + Email OTP (`SmtpClient`) | Nhanh gọn cho giao dịch nhỏ `< 10tr`, bảo mật cao qua Gmail thật cho giao dịch `>= 10tr`. |
| **UX Modal Rút tiền** | Stepper 3 bước (Thông tin $\rightarrow$ PIN $\rightarrow$ OTP) | Gọn gàng, đồng bộ theme project, tránh nhồi nhét nhiều ô nhập cùng lúc. |
| **Chống trùng lịch sử** | Kiểm tra `MaDonHangLienQuan != null` | Tránh lỗi ẩn nhầm lệnh rút 50tr khi trùng số tiền với lệnh nạp 50tr (`null == null`). |
