# Phase 0 Research: RM-008 — Kênh Người Bán & Quản lý Gian hàng

## 1. Tích hợp Mở Shop & Ví KDpay
- Khi tài khoản khách hàng đăng ký mở shop, `CuaHangAppService` đồng thời tạo `ViCuaHang` và gọi `ViKDpayManager.KichHoatViAsync(..., tuDongTuShop: true)` để đảm bảo dòng tiền Seller và Buyer luôn liên thông từ đầu.

## 2. Quyết định Kỹ thuật
| Hạng mục | Giải pháp chọn | Lý do |
|---|---|---|
| **Quản lý State Seller** | `SellerStateService` dùng Angular Signals | Chia sẻ tức thì thông tin `cuaHang` và `viCuaHang` giữa các màn hình `/seller/*`. |
| **Phân quyền Shop** | `sellerGuard` + kiểm tra `ChuSoHuuId` ở Backend | Đảm bảo không ai thao tác được vào sản phẩm/đơn hàng của shop khác. |
