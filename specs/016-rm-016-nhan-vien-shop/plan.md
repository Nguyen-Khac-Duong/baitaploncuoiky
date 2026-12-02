# Implementation Plan: RM-016 — Phân Quyền Nhân Viên Shop (Owner & Staff)

**Branch**: `016-rm-016-nhan-vien-shop` | **Date**: 2026-11-27 | **Spec**: [spec.md](spec.md)  
**Input**: Feature specification from `specs/016-rm-016-nhan-vien-shop/spec.md`

---

## Summary
Xây dựng cơ chế phân quyền 2 cấp tinh gọn (`Owner` và `Staff`) cho Kênh Người Bán: Chủ shop quản lý nhân viên tại `/seller/nhan-vien`, nhân viên xử lý đơn hàng/kho/đánh giá bằng tài khoản riêng và bị chặn tuyệt đối ở cả UI lẫn Backend API đối với Ví tiền, Rút tiền, Cài đặt ngân hàng và Xóa sản phẩm.

## Technical Context
**Language/Version**: C# .NET 10 / TypeScript 5.4+  
**Primary Dependencies**: ABP Identity (`IdentityUserManager`), EF Core Migration, Angular 18 Signals (`ownerGuard`)  
**Constraints**: Không dùng `any`; nhân viên không bao giờ thấy số dư Ví Shop hoặc gọi được API rút tiền/đổi ngân hàng.

## Project Structure
```text
aspnet-core/src/
├── testtttt88.Domain/CuaHangs/NhanVienCuaHang.cs
├── testtttt88.Application.Contracts/CuaHangs/{INhanVienCuaHangAppService.cs, NhanVienCuaHangDto.cs}
└── testtttt88.Application/CuaHangs/NhanVienCuaHangAppService.cs
angular/src/app/seller/nhan-vien/seller-nhan-vien.component.ts
```
