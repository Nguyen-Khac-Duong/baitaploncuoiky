# Implementation Plan: RM-010 — Yêu Cầu Trả Hàng & Hoàn Tiền

**Branch**: `010-rm-010-tra-hang-hoan-tien` | **Date**: 2026-11-26 | **Spec**: [spec.md](spec.md)  
**Input**: Feature specification from `specs/010-rm-010-tra-hang-hoan-tien/spec.md`

---

## Summary
Triển khai luồng khiếu nại trả hàng/hoàn tiền 2 chiều giữa Buyer (`/don-hang-cua-toi`) và Seller/Admin (`/seller/don-hang`, `/admin/don-hang`), giới hạn thời hạn 7 ngày sau khi giao thành công, tự động hoàn kho và hoàn tiền 100% về Ví KDpay khi được duyệt.

## Technical Context
**Language/Version**: C# .NET 10 / TypeScript 5.4+  
**Primary Dependencies**: ABP Framework, Angular 18 Signals  
**Constraints**: Kiểm tra đúng chủ đơn hàng (`NguoiDungId`) và thời hạn 7 ngày tại `DonHangAppService.YeuCauTraHangAsync`.

## Constitution Check
| Nguyên tắc | Đánh giá | Ghi chú tuân thủ |
|---|---|---|
| **I. Backend 4 tầng DDD** | ĐẠT | `DonHang.GuiYeuCauTraHang`, `DonHang.XuLyTraHang`, hoàn tiền qua `ViKDpayManager`. |
| **II. Frontend Standalone & Signals** | ĐẠT | Modal trả hàng tại `DonHangCuaToiComponent` và xử lý tại `SellerDonHangComponent`. |

## Project Structure
```text
aspnet-core/src/testtttt88.Application/DonHangs/DonHangAppService.cs
angular/src/app/client/don-hang-cua-toi/don-hang-cua-toi.component.ts
angular/src/app/seller/don-hang/seller-don-hang.component.ts
```
