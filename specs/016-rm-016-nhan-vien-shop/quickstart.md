# Quickstart & Verification: RM-016 — Phân Quyền Nhân Viên Shop (Owner & Staff)

## 1. Kịch bản Kiểm thử (Sau khi triển khai)
1. **Thêm nhân viên**: Đăng nhập Chủ shop -> Vào `/seller/nhan-vien` -> Tạo nhân viên `nv1@gmail.com`.
2. **Kiểm tra quyền Staff**: Đăng nhập `nv1@gmail.com` -> Vào `/seller/don-hang` duyệt đơn bình thường; kiểm tra Sidebar **không có** `Ví Tiền`, `Cài Đặt`, `Nhân Viên`; gõ thẳng `/seller/vi-tien` bị `ownerGuard` chặn.
3. **Thu hồi quyền**: Chủ shop bấm Khóa `nv1@gmail.com` -> Nhân viên bị chặn truy cập Kênh Người Bán ngay lập tức.
