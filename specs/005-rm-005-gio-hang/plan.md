# Implementation Plan: RM-005 — Giỏ hàng, Voucher & Đặt hàng Split Order

**Branch**: `005-rm-005-gio-hang` | **Date**: 2026-11-26 | **Spec**: [spec.md](spec.md)  
**Input**: Feature specification from `specs/005-rm-005-gio-hang/spec.md`

---

## Summary
Triển khai giỏ hàng đa gian hàng (`/gio-hang`) và quy trình thanh toán (`/thanh-toan`) hỗ trợ Voucher 2 tầng (Shop + Sàn), 3 phương thức thanh toán (COD, VietQR, Ví KDpay), chặn Admin & Self-purchase, tách đơn con theo từng Shop và tạm giữ Escrow.

## Technical Context
**Language/Version**: C# .NET 10 / TypeScript 5.4+  
**Primary Dependencies**: ABP Framework, Angular 18 Signals, Reactive Forms  
**Constraints**: Kiểm tra tồn kho và chặn tự mua tại tầng Application/Domain trước khi tạo đơn.

## Constitution Check
| Nguyên tắc | Đánh giá | Ghi chú tuân thủ |
|---|---|---|
| **I. Backend 4 tầng DDD** | ĐẠT | `DonHangTong`, `DonHang` kế thừa `FullAuditedAggregateRoot<Guid>`, ném `UserFriendlyException` khi vi phạm. |
| **II. Frontend Standalone & Signals** | ĐẠT | `GioHangComponent`, `ThanhToanComponent` dùng Signals & Reactive Forms. |

## Project Structure
```text
aspnet-core/src/testtttt88.Application/DonHangs/DonHangAppService.cs (TaoDonHangTongAsync)
angular/src/app/client/{gio-hang, thanh-toan}/
```
