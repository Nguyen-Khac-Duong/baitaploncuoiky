# Quickstart & Verification: RM-006 — Quản lý Đơn hàng & Đơn hàng của tôi

## 1. Truy cập
- Buyer: `http://localhost:4200/don-hang-cua-toi`
- Seller: `http://localhost:4200/seller/don-hang`
- Admin: `http://localhost:4200/admin/don-hang`

## 2. Kịch bản Kiểm thử
1. **Hủy đơn khi chờ xác nhận**: Buyer hủy đơn `cho_xu_ly` đã trả qua KDpay -> Hoàn tồn kho, giảm Escrow shop, hoàn 100% tiền về Ví KDpay.
2. **Chặn hủy khi đang giao**: Seller chuyển đơn sang `dang_giao` -> Trên `/don-hang-cua-toi` biến mất nút Hủy Đơn Hàng; gọi trực tiếp API hủy cũng bị chặn.
3. **Xác nhận nhận hàng**: Buyer bấm "Đã nhận được hàng" -> Đơn chuyển `hoan_thanh`, tiền thực nhận chảy từ Escrow sang Số dư khả dụng của Shop.
