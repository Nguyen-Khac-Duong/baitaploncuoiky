# Phase 0 Research: RM-013 — Quản Trị Hệ Thống Sàn (Admin)

## 1. Hợp nhất Duyệt Rút Tiền Cho Cả Shop & Buyer Thuần
- Theo Cơ chế A, lệnh rút `>= 50tr` của cả Chủ shop (`YeuCauRutTien`) và Buyer thuần (`GiaoDichKDpay` trạng thái `ChoXuLy`) đều chuyển về `/admin/rut-tien`.
- `GetAdminPayoutRequestsAsync` hợp nhất cả 2 nguồn dữ liệu và `XuLyRutTienAsync` đồng bộ trạng thái (`ThanhCong` / `TuChoi`) ngược về `GiaoDichKDpay` để Buyer thấy cập nhật tức thì.

## 2. Quyết định Kỹ thuật
| Hạng mục | Giải pháp chọn | Lý do |
|---|---|---|
| **Hợp nhất không sửa schema** | Dùng `Id` của `GiaoDichKDpay` khi `CuaHangId == Guid.Empty` | Giữ nguyên cấu trúc bảng DB hiện tại, không cần migration phức tạp. |
| **Đồng bộ badge KDpay** | Cập nhật `GiaoDichKDpay.TrangThai` trong `XuLyRutTienAsync` | Đảm bảo lịch sử trên `/vi-kdpay` hết badge `Chờ Admin duyệt` ngay khi Admin xử lý xong. |
