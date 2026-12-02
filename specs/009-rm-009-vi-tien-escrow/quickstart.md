# Quickstart & Verification: RM-009 — Ví Doanh Thu & Đối Soát Escrow Shop

## 1. Truy cập
- Ví Shop: `http://localhost:4200/seller/vi-tien`

## 2. Kịch bản Kiểm thử
1. **Escrow đơn mới**: Khách đặt đơn hàng mới cho Shop -> Kiểm tra `Tạm giữ Escrow` trên `/seller/vi-tien` tăng đúng tổng tiền đơn.
2. **Quyết toán đơn hoàn thành**: Khách bấm "Đã nhận được hàng" -> `Tạm giữ Escrow` giảm, `Số dư khả dụng` tăng đúng phần thực nhận (sau hoa hồng) và đồng bộ khớp 100% sang `/vi-kdpay`.
3. **Điều hướng Rút tiền**: Bấm "Rút Tiền Qua Ví KDpay" -> Mở Cổng Ví KDpay kèm nút quay lại `/seller/vi-tien`.
