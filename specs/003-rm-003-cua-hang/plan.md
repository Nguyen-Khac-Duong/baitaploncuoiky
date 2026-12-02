# Implementation Plan: RM-003 — Cửa hàng & Danh mục sản phẩm

**Branch**: `003-rm-003-cua-hang` | **Date**: 2026-11-26 | **Spec**: [spec.md](spec.md)  
**Input**: Feature specification from `specs/003-rm-003-cua-hang/spec.md`

---

## Summary
Xây dựng giao diện khám phá sản phẩm toàn sàn (`/cua-hang`), trang Storefront riêng của từng gian hàng (`/shop/:slug`) và trang chi tiết sản phẩm (`/san-pham/:id`) tích hợp đánh giá sao thực tế từ người mua.

## Technical Context
**Language/Version**: TypeScript 5.4+ / C# .NET 10  
**Primary Dependencies**: Angular 18 (Standalone, Signals), NG-ZORRO, ABP Framework  
**Storage**: SQL Server (`AppSanPhams`, `AppCuaHangs`, `AppDanhMucs`, `AppDanhGiaSanPhams`)  
**Constraints**: Không dùng `any`, dùng Angular Signals cho lọc và tìm kiếm sản phẩm.

## Constitution Check
| Nguyên tắc | Đánh giá | Ghi chú tuân thủ |
|---|---|---|
| **I. Backend 4 tầng DDD** | ĐẠT | `SanPham` kế thừa `FullAuditedAggregateRoot<Guid>`, truy vấn qua `ISanPhamAppService`. |
| **II. Frontend Standalone & Signals** | ĐẠT | `CuaHangComponent`, `ChiTietSanPhamComponent`, `ChiTietShopComponent` là Standalone Components. |
| **III. Tối giản** | ĐẠT | Dùng chung `DuLieuService` để tải catalog, shop và đánh giá. |

## Project Structure
```text
angular/src/app/client/
├── cua-hang/cua-hang.component.ts
├── chi-tiet-san-pham/chi-tiet-san-pham.component.ts
└── chi-tiet-shop/chi-tiet-shop.component.ts
```
