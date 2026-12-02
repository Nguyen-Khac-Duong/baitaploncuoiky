# Implementation Plan: RM-006 — Quản lý Đơn hàng & Đơn hàng của tôi

**Branch**: `006-rm-006-quan-ly-don-hang` | **Date**: 2026-11-26 | **Spec**: [spec.md](spec.md)  
**Input**: Feature specification from `specs/006-rm-006-quan-ly-don-hang/spec.md`

---

## Summary
Quản lý toàn bộ vòng đời đơn hàng ở cả 3 cổng: Buyer (`/don-hang-cua-toi`), Seller (`/seller/don-hang`) và Admin (`/admin/don-hang`), đảm bảo quy tắc hủy đơn an toàn, hoàn tiền Ví KDpay khi hủy và quyết toán Escrow chính xác 1 lần (`DaQuyetToan`).

## Technical Context
**Language/Version**: C# .NET 10 / TypeScript 5.4+  
**Primary Dependencies**: ABP Framework, Angular 18 Signals, `khachHangGuard`, `sellerGuard`, `adminGuard`  
**Constraints**: Chặn Buyer tự hủy khi đơn ở trạng thái `dang_giao`, chỉ quyết toán Escrow tối đa 1 lần.

## Constitution Check
| Nguyên tắc | Đánh giá | Ghi chú tuân thủ |
|---|---|---|
| **I. Backend 4 tầng DDD** | ĐẠT | Chuyển trạng thái qua `DonHang.ChuyenTrangThai`, kiểm tra quyền sở hữu ở `DonHangAppService`. |
| **II. Frontend Standalone & Signals** | ĐẠT | 3 màn hình đều là Standalone Component dùng Signals. |

## Project Structure
```text
aspnet-core/src/testtttt88.Application/DonHangs/DonHangAppService.cs
angular/src/app/{client/don-hang-cua-toi, seller/don-hang, admin/don-hang}/
```
