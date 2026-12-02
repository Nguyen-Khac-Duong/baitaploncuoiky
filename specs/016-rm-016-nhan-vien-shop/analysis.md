# Báo Cáo Phân Tích Chuyên Sâu (Spec-Kit Analysis): RM-016 — Phân Quyền Nhân Viên Shop (Owner & Staff)

**Ngày thực hiện**: 2026-12-02  
**Phạm vi kiểm tra chéo**: `spec.md` ↔ `plan.md` ↔ `tasks.md` ↔ Mã nguồn thực tế (`NhanVienCuaHang.cs`, `NhanVienCuaHangAppService.cs`, `seller-nhan-vien.component.ts`, `khung-seller.component.*`, `xac-thuc.guard.ts`).

---

## 1. Kết Quả Kiểm Tra Tính Nhất Quán (Consistency Matrix)

| Tiêu chí đối chiếu | Spec (`spec.md`) | Kế hoạch (`plan.md`) | Danh sách Task (`tasks.md`) | Hiện trạng Mã nguồn | Đánh giá |
|---|---|---|---|---|---|
| **Sub-account `ShopStaff` chuyên biệt** | Tạo `IdentityUser` gắn Role `ShopStaff`, khóa đăng nhập khi khóa quyền | `NhanVienCuaHangAppService` + Migration | T001–T003 | `NhanVienCuaHang.cs`, `NhanVienCuaHangAppService.cs` | 🟢 **Khớp 100%** |
| **Phân quyền 2 tầng (Owner vs Staff)** | Staff xử lý đơn/SP (không xóa)/đánh giá; chặn Ví Shop, Cài đặt, Nhân sự, Sàn mua sắm | `ownerGuard`, `buyerPortalGuard`, `khachHangGuard` + Backend checks | T004–T006 | `xac-thuc.guard.ts`, `khung-seller.component.*`, `SanPhamAppService.cs` | 🟢 **Khớp 100%** |
| **Quản lý mật khẩu nội bộ đồng bộ** | Cột Mật khẩu ẩn/hiện (`👁️`) cho Chủ Shop, nhân viên tự đổi MK đồng bộ về Shop | `MatKhauMaHoa` (`IStringEncryptionService`) + `ChangeMyPasswordAsync` | T007 + Mở rộng | `seller-nhan-vien.component.ts`, `khung-seller.component.*` | 🟢 **Khớp 100%** |

---

## 2. Đánh Giá Độ Sẵn Sàng & Nghiệm Thu

- **Độ bao phủ yêu cầu**: `100%` — Toàn bộ luồng sub-account `ShopStaff` được cách ly hoàn toàn khỏi Sàn mua sắm và Ví tài chính của Chủ Shop.
- **Trạng thái**: 🟢 **Hoàn thành (Completed)**.
