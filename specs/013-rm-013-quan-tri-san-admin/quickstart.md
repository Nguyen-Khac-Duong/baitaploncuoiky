# Quickstart & Verification: RM-013 — Quản Trị Hệ Thống Sàn (Admin)

## 1. Truy cập
- Đăng nhập tài khoản Admin -> `http://localhost:4200/admin/rut-tien`

## 2. Kịch bản Kiểm thử
1. **Duyệt lệnh rút >= 50tr**: Từ tài khoản Shop hoặc Buyer thuần tạo lệnh rút `50.000.000 đ` -> Admin vào `/admin/rut-tien` thấy lệnh -> Bấm "Đã chuyển tiền" -> Trên `/vi-kdpay` của người rút, badge `Chờ Admin duyệt` đổi thành `✅ [Admin đã giải ngân]`.
2. **Từ chối lệnh rút**: Admin bấm "Từ chối" kèm lý do -> Tiền được hoàn lại về `SoDuKhaDung` và lịch sử KDpay ghi `❌ [Admin từ chối]`.
