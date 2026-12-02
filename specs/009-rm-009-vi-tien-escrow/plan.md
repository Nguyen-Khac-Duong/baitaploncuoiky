# Implementation Plan: RM-009 — Ví Doanh Thu & Đối Soát Escrow Shop

**Branch**: `009-rm-009-vi-tien-escrow` | **Date**: 2026-11-26 | **Spec**: [spec.md](spec.md)  
**Input**: Feature specification from `specs/009-rm-009-vi-tien-escrow/spec.md`

---

## Summary
Xây dựng màn hình đối soát dòng tiền doanh thu & Escrow cho Chủ shop (`/seller/vi-tien`), đồng bộ số dư khả dụng 2 chiều với Cổng Ví KDpay và điều hướng thao tác rút tiền sang `/vi-kdpay?returnUrl=/seller/vi-tien` để thống nhất một luồng rút tiền duy nhất.

## Technical Context
**Language/Version**: C# .NET 10 / TypeScript 5.4+  
**Primary Dependencies**: ABP Framework, Angular 18 Signals, Reactive Forms  
**Constraints**: Tuyệt đối tách `SoDuTamGiu` (Escrow) khỏi `SoDuDongBang` (rút tiền KDpay); không dùng `nz-statistic` làm tròn số tiền.

## Constitution Check
| Nguyên tắc | Đánh giá | Ghi chú tuân thủ |
|---|---|---|
| **I. Backend 4 tầng DDD** | ĐẠT | Toàn bộ logic Escrow, quyết toán và phê duyệt rút tiền đặt trong `ViCuaHangManager`. |
| **II. Frontend Standalone & Signals** | ĐẠT | `SellerViTienComponent` dùng `SellerStateService` Signals và Reactive Forms cập nhật ngân hàng. |

## Project Structure
```text
aspnet-core/src/testtttt88.Domain/ViCuaHangs/{ViCuaHang.cs, GiaoDichVi.cs, YeuCauRutTien.cs, ViCuaHangManager.cs}
aspnet-core/src/testtttt88.Application/ViCuaHangs/ViCuaHangAppService.cs
angular/src/app/seller/vi-tien/seller-vi-tien.component.ts
```
