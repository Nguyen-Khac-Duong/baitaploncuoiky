# Phase 0 Research: RM-009 — Ví Doanh Thu & Đối Soát Escrow Shop

## 1. Phân tích & Khắc phục Xung đột Dòng tiền
- **Tách Escrow và Đóng băng rút tiền**: Trước đây `DongBoSangKDpayAsync` gán `kdpay.SoDuDongBang = viCuaHang.SoDuTamGiu`, gây hiển thị nhầm lẫn. Đã sửa chỉ đồng bộ `SoDuKhaDung` và `TongTienDaRut`.
- **Loại bỏ trùng lặp rút tiền**: Gỡ bỏ modal rút tiền trực tiếp trên `/seller/vi-tien`, thay bằng nút chuyển sang `/vi-kdpay?returnUrl=/seller/vi-tien`.

## 2. Quyết định Kỹ thuật
| Hạng mục | Giải pháp chọn | Lý do |
|---|---|---|
| **Hiển thị tiền tệ VND** | Format `Intl.NumberFormat('vi-VN')` thay `nz-statistic` | Tránh bị làm tròn hoặc mất chữ số lẻ trên giao diện Seller. |
| **Hợp nhất Ledger** | `GetLichSuGiaoDichAsync` gộp `GiaoDichVi` + `GiaoDichKDpay` | Chủ shop đối soát được cả tiền hàng, nạp tiền và rút tiền tại 1 nơi. |
