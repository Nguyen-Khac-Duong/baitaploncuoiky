# Implementation Plan: RM-014 — Cổng Ví Điện Tử KDpay & Rút Tiền 3 Tầng

**Branch**: `014-rm-014-vi-kdpay` | **Date**: 2026-11-26 | **Spec**: [spec.md](spec.md)  
**Input**: Feature specification from `specs/014-rm-014-vi-kdpay/spec.md`

---

## Summary
Xây dựng Cổng Ví Điện Tử KDpay độc lập (`/vi-kdpay`) hợp nhất dòng tiền Buyer & Seller, kích hoạt tường minh kèm Mã PIN 6 số, gửi Email OTP thật qua Gmail SMTP và triển khai **Cơ chế A phân tầng rút tiền 3 cấp** trên giao diện Modal Stepper 3 bước cùng lịch sử phân trang 6 dòng/trang.

## Technical Context
**Language/Version**: C# .NET 10 / TypeScript 5.4+  
**Primary Dependencies**: ABP Framework, `IMemoryCache`, `System.Net.Mail.SmtpClient`, Angular 18 Signals, Reactive Forms  
**Constraints**: Không trùng lặp modal rút tiền với `/seller/vi-tien`; chống chia nhỏ lệnh lách hạn mức `10tr` / `50tr` bằng cộng dồn các lệnh tự động trong ngày.

## Constitution Check
| Nguyên tắc | Đánh giá | Ghi chú tuân thủ |
|---|---|---|
| **I. Backend 4 tầng DDD** | ĐẠT | `ViKDpay` kế thừa `FullAuditedAggregateRoot<Guid>`, hash/verify PIN và xử lý số dư trong `ViKDpayManager`. |
| **II. Frontend Standalone & Signals** | ĐẠT | `ViKdpayComponent` là Standalone Component độc lập, dùng Signals & Reactive Forms cho kích hoạt và quản lý PIN. |

## Project Structure
```text
aspnet-core/src/
├── testtttt88.Domain/ViKDpays/{ViKDpay.cs, GiaoDichKDpay.cs, ViKDpayManager.cs}
├── testtttt88.Application.Contracts/ViKDpays/{IViKDpayAppService.cs, ViKDpayDto.cs}
├── testtttt88.Application/ViKDpays/ViKDpayAppService.cs
└── testtttt88.HttpApi.Host/appsettings.json (SmtpSettings)
angular/src/app/client/vi-kdpay/{vi-kdpay.component.ts, .html, .scss}
```
