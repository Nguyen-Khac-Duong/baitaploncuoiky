# Implementation Plan: RM-017 — KDExpress Portal & App Shipper Mobile

## 1. Mục tiêu kiến trúc
Xây dựng phân hệ vận chuyển **KDExpress** độc lập hoàn toàn với Kênh Người Bán (`/seller`) và Cổng Khách hàng (`/cua-hang`), áp dụng phân quyền 2 tầng **Trưởng Bưu Cục (`CarrierLead`)** và **Tài xế (`CarrierShipper`)** dùng tài khoản `IdentityUser` thật.

## 2. Thiết kế Backend (ASP.NET Core ABP DDD)
- **Domain:** Thêm `NhanVienVanChuyen` và mở rộng `DonHang` (`GhiChuVanChuyen`, `AnhPOD`, `DaNopCod`, `ThoiGianNopCod`, `ShipperId`, `TenShipper`).
- **Migrations:** `Added_ShippingNote_Shipper`, `Added_ShipperPOD_And_CODSettlement`, `Added_CarrierStaff_And_Lead`.
- **Application Services:**
  - `NhanVienVanChuyenAppService`: Đăng ký Lead (`DangKyLeadAsync`), quản lý Shipper (`CreateShipperAsync`, `ToggleShipperStatusAsync`, `ResetShipperPasswordAsync`, `DeleteShipperAsync`), điều phối gán Shipper cho đơn (`GanShipperChoDonAsync`).
  - `DonHangAppService`: Bảo vệ toàn bộ API ĐVVC (`TaoVanDonTuMaDonAsync`, `GetShipperOrdersAsync`, `QuetLayHangAsync`, `NopTienCodAsync`, `XuLyWebhookVanChuyenAsync`) bằng `[Authorize]` + kiểm tra `NhanVienVanChuyen`.

## 3. Thiết kế Frontend (Angular 18+ Standalone + Signals)
- **Auth & Guards:** Cập nhật `XacThucService` (`isCarrierLead`, `isCarrierShipper`, `isCarrier`), `xac-thuc.guard.ts` (chặn tài khoản ĐVVC truy cập `/cua-hang`, `/seller`, `/vi-kdpay`), và `dang-nhap.component.ts` (tự điều hướng theo Role).
- **Web Bưu Cục (`/van-chuyen`):** `van-chuyen-portal.component.{ts,html,scss}` — Đăng nhập/Đăng ký Lead, Upload CSV, Điều phối Shipper, Quản lý Shipper (mật khẩu ẩn/hiện), In Tem/Bill chuẩn `CODE128` (`jsbarcode`).
- **App Shipper (`/shipper`):** `shipper-app.component.{ts,html,scss}` — Mobile Shell 430px, 4 tab (`Lấy hàng`, `Quét mã`, `Giao hàng`, `Thu hộ COD`), Camera Scanner `html5-qrcode` + Web Audio API + Debounce 2s + Quét ảnh tem, Bottom Sheet Giao thành công (ảnh POD + xác nhận COD), Giao thất bại (`RETRY_DELIVERY` / `DELIVERY_FAILED`), Xem Bill chi tiết, và Nộp COD cuối ngày.
