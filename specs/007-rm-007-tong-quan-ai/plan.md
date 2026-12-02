# Implementation Plan: RM-007 — Tổng quan Báo cáo & Trợ lý ảo AI

**Branch**: `007-rm-007-tong-quan-ai` | **Date**: 2026-11-26 | **Spec**: [spec.md](spec.md)  
**Input**: Feature specification from `specs/007-rm-007-tong-quan-ai/spec.md`

---

## Summary
Cung cấp Dashboard tổng quan số liệu vận hành sàn (Admin) & số liệu riêng gian hàng (Seller), đồng thời tích hợp Trợ lý ảo Gemini AI tư vấn sản phẩm theo ngữ cảnh kho hàng hiện tại.

## Technical Context
**Language/Version**: C# .NET 10 / TypeScript 5.4+  
**Primary Dependencies**: ABP Framework, Angular 18 Signals, Google Gemini REST API  
**Constraints**: Không dùng `any`, hiển thị trạng thái loading và fallback an toàn khi AI mất kết nối.

## Constitution Check
| Nguyên tắc | Đánh giá | Ghi chú tuân thủ |
|---|---|---|
| **I. Backend 4 tầng DDD** | ĐẠT | Thống kê tổng hợp qua `DonHangAppService` không để lộ Entity trực tiếp. |
| **II. Frontend Standalone & Signals** | ĐẠT | `TongQuanComponent`, `ChatBotComponent` là Standalone Components. |

## Project Structure
```text
angular/src/app/admin/tong-quan/tong-quan.component.ts
angular/src/app/seller/tong-quan/seller-tong-quan.component.ts
angular/src/app/components/chat-bot/chat-bot.component.ts
angular/src/app/services/gemini.service.ts
```
