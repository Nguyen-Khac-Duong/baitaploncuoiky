# Phase 0 Research: RM-016 — Phân Quyền Nhân Viên Shop (Owner & Staff)

## 1. Tại sao chỉ cần 2 cấp (`Owner` và `Staff`)
- Giảm độ phức tạp khi vận hành: 1 vai trò `Staff` duy nhất đủ để 2–3 nhân viên xử lý đồng thời đơn hàng, tồn kho và đánh giá trên nhiều máy.
- Toàn bộ rủi ro tài chính và phá shop (xem/rút Ví tiền, sửa STK ngân hàng, xóa sản phẩm hàng loạt, quản lý nhân viên) đều được khóa chặt chỉ dành cho `Owner`.

## 2. Quyết định Kỹ thuật
| Hạng mục | Giải pháp chọn | Lý do |
|---|---|---|
| **Tạo tài khoản nhân viên** | Tự tạo `IdentityUser` qua `IdentityUserManager` | Chủ shop chỉ cần nhập Họ tên + Email + Mật khẩu trong 5 giây là cấp được ngay cho nhân viên. |
| **Chốt chặn API** | Tách `GetOwnerShopAsync` vs `GetAuthorizedShopAsync` | Chống nhân viên gọi lén API tài chính qua Postman/DevTools. |
