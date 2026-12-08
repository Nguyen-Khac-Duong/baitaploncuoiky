# Quickstart Guide: RM-018 — Kiểm Thử Phân Quyền 7 Vai Trò & Giám Sát Sàn

## 1. Kiểm tra tự động toàn bộ Unit Specs Angular
```bash
cd angular
npx ng test --watch=false
npx ng lint
npx ng build --configuration=development
```
- Xác nhận toàn bộ **47 file `.spec.ts`** chạy qua gồm cả ma trận phân quyền tại `xac-thuc.guard.spec.ts` và `xac-thuc.service.spec.ts`.

## 2. Kịch bản kiểm tra thủ công theo từng Role trên trình duyệt
1. **Admin (`/admin/*`):** Kiểm tra `/admin/san-pham` (chỉ có Gỡ/Khôi phục & lọc gian hàng), `/admin/don-hang` (lọc gian hàng & mở modal Timeline Nhật ký), `/admin/van-chuyen` (xem & khóa/mở tài khoản Lead/Shipper).
2. **Shop Owner vs Shop Staff (`/seller/*`):** Vào tài khoản `Owner` thấy đủ `Nhân viên Shop`, `Ví tiền & Rút tiền`, `Cài đặt Gian hàng`; đổi sang tài khoản `ShopStaff` bị `ownerGuard` & `buyerPortalGuard` chặn khỏi ví/sàn mua sắm.
3. **CarrierLead (`/van-chuyen`) & CarrierShipper (`/shipper`):** Đăng nhập riêng ở cổng ĐVVC, gán Shipper, giao hàng + nộp COD; bấm Đăng xuất giữ nguyên tại cổng vận chuyển.
