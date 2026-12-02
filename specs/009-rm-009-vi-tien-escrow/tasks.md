# Tasks: RM-009 — Ví Doanh Thu & Đối Soát Escrow Shop

**Input**: `/specs/009-rm-009-vi-tien-escrow/` | **Status**: Completed | **Branch**: `009-rm-009-vi-tien-escrow`

---

## Phase 1: Backend Escrow & Sync
- [x] T001 Cài đặt `ViCuaHangManager` với `GhiNhanDonHangMoiAsync`, `HuyDonTamGiuAsync`, `QuyetToanDonHangAsync`.
- [x] T002 Tách biệt `SoDuTamGiu` (Escrow) khỏi `ViKDpay.SoDuDongBang` trong `DongBoSangKDpayAsync`.
- [x] T003 Hợp nhất Ledger `GiaoDichVi` và `GiaoDichKDpay` trong `ViCuaHangAppService.GetLichSuGiaoDichAsync`.

## Phase 2: Frontend Seller Wallet UI
- [x] T004 Hiển thị đầy đủ VND (không làm tròn) trên 4 KPI Cards của `SellerViTienComponent`.
- [x] T005 Gỡ bỏ modal rút tiền trùng lặp, thay bằng nút điều hướng `/vi-kdpay?returnUrl=/seller/vi-tien`.
