# Phase 0 Research: RM-007 — Tổng quan Báo cáo & Trợ lý ảo AI

## 1. Phân tích Nghiệp vụ
- Dashboard Admin tổng hợp toàn bộ chỉ số sàn (`GetThongKeDashboardAsync`), trong khi Dashboard Seller lọc riêng theo `CuaHangId` (`GetThongKeMyStoreAsync`).
- Chatbot AI lấy danh sách sản phẩm hiện có làm ngữ cảnh để tư vấn chính xác sản phẩm đang bán trên sàn.

## 2. Quyết định Kỹ thuật
| Hạng mục | Giải pháp chọn | Lý do |
|---|---|---|
| **AI Tư vấn** | `GeminiService` gọi trực tiếp Gemini API | Phản hồi nhanh, không làm nghẽn Backend API nghiệp vụ. |
| **Chỉ số tồn kho** | Cảnh báo sản phẩm có `SoLuongTon <= 5` | Giúp Admin và Chủ shop nhập hàng kịp thời trước khi hết kho. |
