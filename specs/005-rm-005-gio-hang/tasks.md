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


## KDExpress · Phạm vi bổ sung

- [ ] Checkout gọi RM-019 theo từng shop. Tách giảm giá hàng và Freeship. Lưu phần tài trợ từng bên, phân bổ xuống kiện, giữ và hoàn ngân sách đúng phần. Tổng đơn con khớp đơn tổng, QR, KDpay và COD.
- [ ] Kiểm tra các ca nghiệm thu liên quan và cập nhật checklist chung. [Mục 03](../../docs/kdexpress-checklist.md#k03) · [Mục 04](../../docs/kdexpress-checklist.md#k04)
