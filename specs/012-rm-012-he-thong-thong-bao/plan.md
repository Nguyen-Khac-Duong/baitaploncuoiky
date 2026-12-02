# Implementation Plan: RM-012 — Hệ Thống Thông Báo Đa Kênh Buyer & Seller

**Branch**: `012-rm-012-he-thong-thong-bao` | **Date**: 2026-11-26 | **Spec**: [spec.md](spec.md)  
**Input**: Feature specification from `specs/012-rm-012-he-thong-thong-bao/spec.md`

---

## Summary
Triển khai hệ thống thông báo phân lập hoàn toàn theo kênh `DoiTuong` (`buyer` và `seller`), tích hợp tự động vào các sự kiện đặt hàng, giao hàng, quyết toán ví, trả hàng và đánh giá.

## Technical Context
**Language/Version**: C# .NET 10 / TypeScript 5.4+  
**Primary Dependencies**: ABP Framework, Angular 18 Signals  
**Constraints**: Không trộn lẫn thông báo Buyer và Seller trên cùng một tài khoản vừa mua vừa bán.

## Constitution Check
| Nguyên tắc | Đánh giá | Ghi chú tuân thủ |
|---|---|---|
| **I. Backend 4 tầng DDD** | ĐẠT | `ThongBao` kế thừa `FullAuditedAggregateRoot<Guid>`, lọc chặt theo `DoiTuong`. |
| **II. Frontend Standalone & Signals** | ĐẠT | Dropdown chuông trên `KhungKhachHangComponent` và `KhungSellerComponent` dùng Signals. |

## Project Structure
```text
aspnet-core/src/testtttt88.Domain/ThongBaos/ThongBao.cs
aspnet-core/src/testtttt88.Application/ThongBaos/ThongBaoAppService.cs
angular/src/app/{client/layout, seller/layout}/
```
