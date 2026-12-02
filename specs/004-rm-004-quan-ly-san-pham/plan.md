# Implementation Plan: RM-004 — Quản lý Sản phẩm Admin

**Branch**: `004-rm-004-quan-ly-san-pham` | **Date**: 2026-11-26 | **Spec**: [spec.md](spec.md)  
**Input**: Feature specification from `specs/004-rm-004-quan-ly-san-pham/spec.md`

---

## Summary
Xây dựng màn hình `/admin/san-pham` cho Platform Admin quản trị toàn bộ danh mục sản phẩm sàn theo chuẩn DDD 4 tầng (Backend) và Reactive Forms + Standalone Components (Frontend).

## Technical Context
**Language/Version**: C# .NET 10 / TypeScript 5.4+  
**Primary Dependencies**: ABP Framework, EF Core, Angular 18, NG-ZORRO Table & Modal  
**Constraints**: Bảo vệ bởi `adminGuard` và `testtttt88Permissions.SanPhams`.

## Constitution Check
| Nguyên tắc | Đánh giá | Ghi chú tuân thủ |
|---|---|---|
| **I. Backend 4 tầng DDD** | ĐẠT | `SanPham` kế thừa `FullAuditedAggregateRoot<Guid>`, logic tồn kho nằm trong `SanPhamManager`. |
| **II. Frontend Standalone & Reactive Forms** | ĐẠT | `AdminSanPhamComponent` dùng `FormGroup` + `Validators` và `adminGuard`. |

## Project Structure
```text
aspnet-core/src/
├── testtttt88.Domain/SanPhams/{SanPham.cs, SanPhamManager.cs}
├── testtttt88.Application.Contracts/SanPhams/{ISanPhamAppService.cs, SanPhamDto.cs}
└── testtttt88.Application/SanPhams/SanPhamAppService.cs
angular/src/app/admin/san-pham/san-pham.component.ts
```
