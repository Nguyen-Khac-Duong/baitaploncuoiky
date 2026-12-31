# Feature Specification: RM-007 — Báo Cáo Thống Kê Sàn & Trợ Lý Ảo Gemini AI

**Feature Branch**: `007-rm-007-tong-quan-ai`  
**Updated**: 2026-11-26  
**Status**: Completed  
**Roadmap ID**: [RM-007](../../docs/roadmap.md#rm-007--tổng-quan-báo-cáo--trợ-lý-ảo-ai-tong-hop-wave-3)  
**Input**: Dashboard tổng quan chỉ số vận hành toàn sàn cho Admin & Seller kết hợp Trợ lý ảo AI Gemini tư vấn mua sắm trực quan.

---

## User Scenarios & Testing

### User Story 1 - Dashboard Chỉ Số Vận Hành Toàn Sàn Dành Cho Admin (Priority: P1)
Admin truy cập `/admin/tong-quan` để theo dõi bức tranh kinh doanh toàn hệ thống: tổng doanh thu, doanh số đơn hàng hoàn thành, tổng số đơn hàng theo trạng thái, số lượng gian hàng hoạt động và cảnh báo sản phẩm sắp hết hàng / hết kho.

**Acceptance Scenarios**:
1. **Given** Admin truy cập `/admin/tong-quan`, **When** hệ thống gọi `DonHangAppService.GetThongKeDashboardAsync`, **Then** hiển thị chính xác các chỉ số tổng hợp và danh sách cảnh báo tồn kho theo thời gian thực.

### User Story 2 - Thống Kê Doanh Thu Riêng Của Từng Gian Hàng (Priority: P1)
Chủ shop truy cập `/seller/tong-quan` để theo dõi doanh thu thực nhận, số đơn chờ xử lý, số đơn hoàn thành và sản phẩm sắp hết kho trong phạm vi gian hàng của mình.

**Acceptance Scenarios**:
1. **Given** Chủ shop truy cập `/seller/tong-quan`, **When** gọi `GetThongKeMyStoreAsync`, **Then** chỉ thống kê dữ liệu thuộc `CuaHangId` của chủ shop hiện tại.

### User Story 3 - Trợ Lý Ảo AI Tư Vấn Bán Hàng Trực Quan (Priority: P1)
Hộp thoại Chatbot AI Gemini nổi ở góc màn hình phục vụ tư vấn trực tiếp cho khách mua hàng: trả lời thông minh về thông số sản phẩm (vợt cầu lông, giày, phụ kiện...) và gợi ý sản phẩm đang có sẵn trong kho hàng của sàn.

**Acceptance Scenarios**:
1. **Given** khách hàng mở hộp thoại Chat AI và nhập nhu cầu tìm sản phẩm, **When** `GeminiService` xử lý câu hỏi kèm ngữ cảnh danh mục sản phẩm, **Then** trả về câu trả lời tự nhiên và gợi ý sản phẩm phù hợp kèm liên kết xem chi tiết.

---

## Requirements & Backend Integration
- **FR-001**: API ABP `DonHangAppService.GetThongKeDashboardAsync` và `GetThongKeMyStoreAsync` tổng hợp chỉ số đơn hàng, doanh thu và cảnh báo tồn kho.
- **FR-002**: Tích hợp Google Gemini AI qua `GeminiService` phía Angular client (`angular/src/app/services/gemini.service.ts`).
- **FR-003**: Component `ChatBotComponent` độc lập, hiển thị mượt mà trên giao diện người mua.

## Mở rộng KDExpress · Chưa nghiệm thu

Báo cáo theo ngày, tháng, năm từ chứng từ đã chốt. Lọc theo đối tác, mở tới dòng đối soát và phân biệt doanh thu với tiền đang giữ hộ.

[Mục 11](../../docs/kdexpress-checklist.md#k11) · [Các việc cần làm](tasks.md)
