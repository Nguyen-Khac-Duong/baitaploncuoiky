# Technical Research: RM-018 — Separation of Duties & Full RBAC Testing

## 1. Tách Quyền Giám Sát vs Vận Hành Thực Tế
- Trong mô hình Marketplace chuẩn, **Platform Admin** giám sát tuân thủ, thu hoa hồng, khóa/mở tài khoản vi phạm và duyệt rút tiền cấp cao (`>= 50M`), nhưng **không can thiệp trực tiếp** vào chỉnh sửa giá/mô tả hàng hóa của Gian hàng hoặc tự bấm giao hàng thay ĐVVC.
- Giải pháp kết hợp kiểm tra role ở Backend (`CurrentUser.IsInRole("admin")`, `GetOwnerShopAsync()`, `GetAuthorizedShopAsync()`, `NhanVienVanChuyen`) với 5 Route Guards ở Frontend (`adminGuard`, `sellerGuard`, `ownerGuard`, `khachHangGuard`, `buyerPortalGuard`).

## 2. Chiến Lược Kiểm Thử Toàn Bộ Vai Trò Bằng Vitest
- Sử dụng `TestBed.runInInjectionContext(...)` để test trực tiếp 5 functional guards với toàn bộ 7 trạng thái role (`guest`, `admin`, `buyer`, `owner`, `staff`, `carrierLead`, `carrierShipper`).
- Dùng `provideHttpClient()` + `provideHttpClientTesting()` (`HttpTestingController`) để xác minh token attachment trong `xacThucInterceptor` và các API `/api/account/*` trong `XacThucService`.
- Dùng `TestBed.flushEffects()` để kiểm chứng `effect()` tự động xóa cache shop/ví trong `SellerStateService` khi chuyển đổi người dùng.
