# Tasks: RM-005 — Giỏ hàng, Voucher & Đặt hàng Split Order

**Input**: `/specs/005-rm-005-gio-hang/` | **Status**: Completed | **Branch**: `005-rm-005-gio-hang`

---

## Phase 1: Backend Split Order & Fraud Prevention
- [x] T001 Cài đặt `TaoDonHangTongAsync` chặn Admin và chặn Self-Purchase (`ChuSoHuuId == CurrentUser.Id`).
- [x] T002 Hỗ trợ Voucher 2 tầng (`MaVoucherShop` + `MaVoucherSan`) và trừ tồn kho từng sản phẩm.
- [x] T003 Tích hợp thanh toán KDpay (`ViKDpayManager.ThanhToanDonHangAsync`), VietQR (`XacNhanThanhToanVietQrAsync`) và COD.
- [x] T004 Tự động ghi nhận quỹ tạm giữ Escrow cho từng Shop (`ViCuaHangManager.GhiNhanDonHangMoiAsync`).

## Phase 2: Frontend Cart & Checkout
- [x] T005 Hoàn thiện `GioHangComponent` nhóm sản phẩm theo gian hàng.
- [x] T006 Hoàn thiện `ThanhToanComponent` với Reactive Form địa chỉ, chọn Voucher 2 tầng và 3 phương thức thanh toán.
