# Data Model: RM-007 — Tổng quan Báo cáo & Trợ lý ảo AI

## 1. Entities & Data Contracts
- `ThongKeDashboardDto`: `TongDoanhThu`, `TongDonHang`, `DonHangHoanThanh`, `TongSanPham`, `SanPhamSapHet`, `TongCuaHang`.
- `GeminiChatMessage`: `{ role: 'user' | 'model'; text: string; timestamp: Date }`.

## 2. API Endpoints
- `GET /api/app/don-hang/thong-ke-dashboard`
- `GET /api/app/don-hang/thong-ke-my-store`
- Google Gemini API qua `GeminiService` (`angular/src/app/services/gemini.service.ts`).
