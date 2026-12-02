# Implementation Plan: RM-011 — Đánh Giá & Nhận Xét Sản Phẩm

**Branch**: `011-rm-011-danh-gia-san-pham` | **Date**: 2026-11-26 | **Spec**: [spec.md](spec.md)  
**Input**: Feature specification from `specs/011-rm-011-danh-gia-san-pham/spec.md`

---

## Summary
Xây dựng hệ thống đánh giá 1-5 sao kèm ảnh thực tế từ đơn mua thành công tại `/don-hang-cua-toi`, hiển thị công khai trên `/san-pham/:id` và kênh phản hồi chính thức của Shop tại `/seller/danh-gia`.

## Technical Context
**Language/Version**: C# .NET 10 / TypeScript 5.4+  
**Primary Dependencies**: ABP Framework, Angular 18 Signals  
**Constraints**: Chỉ người mua sở hữu đơn hàng hợp lệ mới được đánh giá; chủ shop chỉ phản hồi đánh giá thuộc shop mình.

## Constitution Check
| Nguyên tắc | Đánh giá | Ghi chú tuân thủ |
|---|---|---|
| **I. Backend 4 tầng DDD** | ĐẠT | `DanhGiaSanPham` kế thừa `FullAuditedAggregateRoot<Guid>`, logic xác thực đặt trong `DanhGiaManager`. |
| **II. Frontend Standalone & Signals** | ĐẠT | Modal đánh giá và `SellerDanhGiaComponent` là Standalone Components. |

## Project Structure
```text
aspnet-core/src/testtttt88.Domain/DanhGias/{DanhGiaSanPham.cs, DanhGiaManager.cs}
aspnet-core/src/testtttt88.Application/DanhGias/DanhGiaAppService.cs
angular/src/app/seller/danh-gia/seller-danh-gia.component.ts
```
