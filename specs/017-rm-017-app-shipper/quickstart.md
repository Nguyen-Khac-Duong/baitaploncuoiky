# Quickstart Test Guide: RM-017 — KDExpress Portal & App Shipper Mobile

## 1. Đăng ký Trưởng Bưu Cục (`CarrierLead`)
1. Mở `http://localhost:4200/van-chuyen` (hoặc bấm **🚚 Cổng KDExpress ĐVVC** ở chân trang `/dang-nhap`).
2. Chọn tab **Đăng Ký Bưu Cục Mới**, nhập Họ tên, chọn ĐVVC (`J&T Express`), Email riêng (VD: `lead_jnt@kdexpress.vn`) và Mật khẩu -> hệ thống tự đăng nhập vào Cổng Bưu Cục.

## 2. Tạo Shipper & Điều phối đơn từ CSV
1. Chuyển sang tab **👥 Shipper Bưu Cục** -> bấm **Thêm Shipper Mới** (VD: `shipper01@kdexpress.vn`).
2. Ở Kênh Người Bán (`/seller/don-hang`), tích chọn đơn `Chờ xác nhận` -> bấm **📥 Xuất File CSV Gửi ĐVVC**.
3. Quay lại `/van-chuyen` (tab **📋 Vận Đơn**) -> chọn file CSV vừa tải -> bấm **🚀 Tạo Đơn & Cấp Mã** -> chọn Shipper ở cột **Điều Phối Shipper**, sau đó bấm **🏷️ Xem tem** để xem/tải tem `CODE128`.

## 3. Quét mã, Giao hàng (POD) & Nộp COD trên App Shipper (`/shipper`)
1. Mở `http://localhost:4200/shipper` (trên tab mới hoặc điện thoại) -> đăng nhập bằng tài khoản Shipper vừa tạo.
2. **Tab 📦 Lấy hàng:** Xem đơn gom theo Shop -> bấm **📷 Quét lấy hàng**.
3. **Tab 📷 Quét mã:** Dùng camera quét mã vạch `CODE128` (hoặc bấm **🖼️ Quét ảnh tem** / nhập tay `JT...`) -> nghe tiếng Bíp, đơn chuyển sang `Đang giao`.
4. **Tab 🚚 Giao hàng:** Bấm **🧾 Xem Bill** để xem phiếu chi tiết, hoặc bấm **✅ Giao Thành Công** (upload ảnh POD + xác nhận COD) -> tiền Escrow tự quyết toán về Ví Shop.
5. **Tab 💰 Thu hộ COD:** Bấm **💵 Nộp Tiền COD Về Bưu Cục** để đối soát về `0 ₫`.
