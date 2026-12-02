# Implementation Plan: RM-008 — Kênh Người Bán & Quản lý Gian hàng

**Branch**: `008-rm-008-kenh-nguoi-ban` | **Date**: 2026-11-26 | **Spec**: [spec.md](spec.md)  
**Input**: Feature specification from `specs/008-rm-008-kenh-nguoi-ban/spec.md`

---

## Summary
Xây dựng toàn bộ phân hệ Kênh Người Bán (`/seller/*`): đăng ký mở shop (tự động tạo `ViCuaHang` và kích hoạt liên kết `ViKDpay`), quản lý kho sản phẩm shop, khuyến mãi Voucher shop và cài đặt thông tin gian hàng.

## Technical Context
**Language/Version**: C# .NET 10 / TypeScript 5.4+  
**Primary Dependencies**: ABP Framework, Angular 18 Signals, `sellerGuard`, `SellerStateService`  
**Constraints**: Mọi API shop bắt buộc kiểm tra `ChuSoHuuId == CurrentUser.GetId()`.

## Constitution Check
| Nguyên tắc | Đánh giá | Ghi chú tuân thủ |
|---|---|---|
| **I. Backend 4 tầng DDD** | ĐẠT | `CuaHang` kế thừa `FullAuditedAggregateRoot<Guid>`, `CuaHangAppService` kiểm tra quyền sở hữu. |
| **II. Frontend Standalone & Signals** | ĐẠT | `KhungSellerComponent` và các page `/seller/*` dùng Standalone + `SellerStateService` Signals. |

## Project Structure
```text
angular/src/app/seller/
├── layout/khung-seller.component.ts
├── services/seller-state.service.ts
├── dang-ky/seller-dang-ky.component.ts
├── tong-quan/seller-tong-quan.component.ts
├── san-pham/seller-san-pham.component.ts
├── voucher/seller-voucher.component.ts
└── cai-dat/seller-cai-dat.component.ts
```
