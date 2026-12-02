# Báo Cáo Phân Tích Chuyên Sâu (Spec-Kit Analysis): RM-005 — Giỏ Hàng, Voucher & Đặt Hàng Split Order

**Ngày thực hiện**: 2026-12-02  
**Phạm vi kiểm tra chéo**: `spec.md` ↔ `plan.md` ↔ `tasks.md` ↔ Mã nguồn thực tế (`gio-hang.component.*`, `thanh-toan.component.*`, `DonHangAppService.cs`, `VoucherAppService.cs`).

---

## 1. Kết Quả Kiểm Tra Tính Nhất Quán (Consistency Matrix)

| Tiêu chí đối chiếu | Spec (`spec.md`) | Kế hoạch (`plan.md`) | Danh sách Task (`tasks.md`) | Hiện trạng Mã nguồn | Đánh giá |
|---|---|---|---|---|---|
| **Giỏ hàng gom nhóm theo Shop** | Nhóm sản phẩm theo từng gian hàng, check tồn kho | Signals + `localStorage` | Phase 1 | `gio-hang.component.*`, `du-lieu.service.ts` | 🟢 **Khớp 100%** |
| **Split Order (`DonHangTong` -> `DonHang`)** | Tự tách 1 đơn tổng thành nhiều đơn con theo Shop | Transaction + Domain `DonHangManager` | Phase 2 | `TaoDonHangTongAsync` trong `DonHangAppService.cs` | 🟢 **Khớp 100%** |
| **Voucher Sàn/Shop & Xung đột tồn kho** | Áp mã giảm giá + xử lý `AbpDbConcurrencyException` | Concurrency check khi trừ tồn kho | Phase 2–3 | `Voucher.cs`, `DonHangManager.cs` | 🟢 **Khớp 100%** |

---

## 2. Đánh Giá Độ Sẵn Sàng & Nghiệm Thu

- **Độ bao phủ yêu cầu**: `100%` — Hỗ trợ thanh toán COD, VietQR, và Ví KDpay kèm xử lý xung đột đặt hàng đồng thời.
- **Trạng thái**: 🟢 **Hoàn thành (Completed)**.
