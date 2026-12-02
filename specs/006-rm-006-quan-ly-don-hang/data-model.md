# Data Model: RM-006 — Quản lý Đơn hàng & Đơn hàng của tôi

## 1. Entities & State Machine

### 1.1 Trạng thái Đơn hàng (`DonHang.TrangThai`)
- `cho_xu_ly`: Chờ shop xác nhận (Buyer được phép tự hủy).
- `dang_giao`: Đang vận chuyển (Buyer **không** được tự hủy; có thể bấm "Đã nhận được hàng" hoặc "Trả hàng").
- `hoan_thanh`: Giao thành công (đã quyết toán Escrow `DaQuyetToan = true`, mở nút Đánh giá & Trả hàng trong 7 ngày).
- `da_huy`: Đã hủy (hoàn tồn kho, gỡ Escrow, hoàn tiền về Ví KDpay nếu đã thanh toán).
- `yeu_cau_tra_hang` | `tra_hang` | `tu_choi_tra_hang`: Chu trình khiếu nại đổi trả.

## 2. API Endpoints (`IDonHangAppService`)
- `GET /api/app/don-hang/don-hang-tong-by-nguoi-dung`
- `GET /api/app/don-hang/my-store-orders`
- `GET /api/app/don-hang/paged-list`
- `POST /api/app/don-hang/{id}/huy-don-hang`
- `POST /api/app/don-hang/{id}/xac-nhan-da-nhan-hang`
- `POST /api/app/don-hang/{id}/doi-trang-thai`
