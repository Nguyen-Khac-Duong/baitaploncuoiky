# Quickstart & Verification: RM-015 — Vận Đơn J&T Express & Xử Lý Đơn Hàng Hàng Loạt

## 1. Kịch bản Kiểm thử (Sau khi triển khai)
1. **Duyệt hàng loạt**: Vào `/seller/don-hang`, tick 3 đơn `cho_xu_ly` -> Chọn `J&T Express` -> Bấm "Tạo vận đơn hàng loạt" -> Cả 3 đơn có `MaVanDon` (`JT...`) và chuyển tab `Chờ lấy hàng`.
2. **In phiếu hàng loạt**: Tick 3 đơn `cho_lay_hang` -> Bấm "In phiếu hàng loạt" -> Kiểm tra tem in hiển thị mã vận đơn và số tiền COD.
3. **Webhook J&T**: Dùng bộ mô phỏng Webhook gửi `PICKED_UP` rồi `DELIVERED` cho `MaVanDon` -> Đơn tự động chuyển `dang_giao` -> `hoan_thanh` và quyết toán tiền vào Ví Shop.
