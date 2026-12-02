# Technical Research: RM-017 — Barcode Scanning, Mobile Shell & Carrier RBAC

## 1. Đọc mã vạch CODE128 & QR trên trình duyệt (`html5-qrcode` + `jsbarcode`)
- **Vấn đề:** Webcam laptop thường lấy nét kém với mã vạch 1D (`CODE128`) khi cầm màn hình điện thoại quá gần hoặc thiếu vùng trắng hai bên (quiet zone).
- **Giải pháp:**
  - Sinh tem với `JsBarcode` (`format: 'CODE128'`, `width: 2.2`, `height: 72`, `margin: 14`).
  - Cấu hình `Html5Qrcode` chỉ định rõ `formatsToSupport: [CODE_128, QR_CODE]`, `fps: 15`, `qrbox: { width: 280, height: 150 }`.
  - Bổ sung cơ chế **Debounce 2 giây** theo từng mã, lọc hiển thị lịch sử chỉ giữ kết quả quét thành công (cảnh báo trùng/lỗi hiện banner 1.5s tự tắt), và bổ sung nút **🖼️ Quét ảnh tem** (`scanFile`) + ô nhập tay dự phòng.

## 2. Âm thanh & Rung không phụ thuộc tài nguyên ngoài
- Dùng **Web Audio API (`AudioContext`)** tạo xung âm tần số `1000Hz` (120ms) khi quét thành công và `300Hz` (2 lần) khi lỗi/trùng, kết hợp `navigator.vibrate(...)` cho thiết bị di động.

## 3. Bảo mật tách quyền giữa Sàn TMĐT & Bên Vận Chuyển
- Gỡ toàn bộ nút truy cập ĐVVC khỏi Seller UI.
- Tách Role `CarrierLead` và `CarrierShipper` trong `AbpUsers` + bảng `AppNhanVienVanChuyens`, chặn chéo truy cập tại Guards (`sellerGuard`, `khachHangGuard`, `buyerPortalGuard`) và `[Authorize]` ở Backend.
