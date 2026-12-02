# Implementation Plan: RM-013 — Quản Trị Hệ Thống Sàn (Admin)

**Branch**: `013-rm-013-quan-tri-san-admin` | **Date**: 2026-11-26 | **Spec**: [spec.md](spec.md)  
**Input**: Feature specification from `specs/013-rm-013-quan-tri-san-admin/spec.md`

---

## Summary
Xây dựng toàn bộ phân hệ quản trị sàn `/admin/*` gồm Quản lý Danh mục, Quản lý Gian hàng, Voucher Sàn, Tài khoản và Duyệt lệnh rút tiền `>= 50tr` cho cả Chủ shop lẫn Buyer thuần kèm đồng bộ trạng thái ngược về Ví KDpay.

## Technical Context
**Language/Version**: C# .NET 10 / TypeScript 5.4+  
**Primary Dependencies**: ABP Framework Permissions, Angular 18 Standalone Components, `adminGuard`  
**Constraints**: Bảo vệ toàn bộ route `/admin/*` bằng `adminGuard` và `[Authorize(testtttt88Permissions...)]`.

## Constitution Check
| Nguyên tắc | Đánh giá | Ghi chú tuân thủ |
|---|---|---|
| **I. Backend 4 tầng DDD** | ĐẠT | Kiểm tra quyền `ApprovePayout` và cập nhật trạng thái trong `ViCuaHangAppService` / `ViCuaHangManager`. |
| **II. Frontend Standalone & Signals** | ĐẠT | Các trang `/admin/*` dùng Standalone Components & `adminGuard`. |

## Project Structure
```text
angular/src/app/admin/
├── danh-muc/danh-muc.component.ts
├── gian-hang/gian-hang.component.ts
├── voucher/admin-voucher.component.ts
├── rut-tien/rut-tien.component.ts
└── tai-khoan/tai-khoan.component.ts
```
