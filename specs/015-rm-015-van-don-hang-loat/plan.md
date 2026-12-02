# Implementation Plan: RM-015 — Vận Đơn J&T Express & Xử Lý Đơn Hàng Hàng Loạt

**Branch**: `015-rm-015-van-don-hang-loat` | **Date**: 2026-11-27 | **Spec**: [spec.md](spec.md)  
**Input**: Feature specification from `specs/015-rm-015-van-don-hang-loat/spec.md`

---

## Summary
Nâng cấp quy trình xử lý đơn hàng quy mô lớn cho Seller: hỗ trợ duyệt & tạo mã vận đơn J&T/GHN hàng loạt, trạng thái trung gian `Chờ lấy hàng`, in phiếu giao hàng hàng loạt và Webhook đồng bộ trạng thái tự động từ ĐVVC.

## Technical Context
**Language/Version**: C# .NET 10 / TypeScript 5.4+  
**Primary Dependencies**: ABP Framework, EF Core Migration, Angular 18 Signals  
**Constraints**: Duyệt hàng loạt trong cùng 1 transaction/UnitOfWork, kiểm tra quyền sở hữu shop (`Owner` hoặc `Staff` hợp lệ).

## Project Structure
```text
aspnet-core/src/testtttt88.Domain/DonHangs/DonHang.cs
aspnet-core/src/testtttt88.Application/DonHangs/DonHangAppService.cs
angular/src/app/seller/don-hang/seller-don-hang.component.ts
angular/src/app/client/don-hang-cua-toi/don-hang-cua-toi.component.html
```
