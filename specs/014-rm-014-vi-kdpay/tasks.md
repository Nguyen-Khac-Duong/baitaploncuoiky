# Tasks: RM-014 — Cổng Ví Điện Tử KDpay & Rút Tiền 3 Tầng

**Input**: `/specs/014-rm-014-vi-kdpay/` | **Status**: Completed | **Branch**: `014-rm-014-vi-kdpay`

---

## Phase 1: Backend PIN, Email OTP & Mechanism A
- [x] T001 Cài đặt hash/verify PIN (`SHA256`), khóa tạm 5 phút khi sai 5 lần (`IMemoryCache`), và các API `ThietLapPinAsync`, `DoiPinAsync`, `DatLaiPinBangMatKhauAsync`.
- [x] T002 Cài đặt `GuiOtpRutTienAsync` gửi Email OTP thật qua `SmtpSettings` (`System.Net.Mail.SmtpClient`).
- [x] T003 Cài đặt `RutTienAsync` theo Cơ chế A 3 tầng + cộng dồn hạn mức tự động trong ngày (`GetTongDaRutTrongNgayAsync`).
- [x] T004 Sửa điều kiện chống trùng lịch sử trong `GetLichSuGiaoDichAsync` và bổ sung `TienDangChoDuyetRut`, `TongDaRutTrongNgay` vào `ViKDpayDto`.

## Phase 2: Frontend Standalone Portal, Stepper & Pagination
- [x] T005 Tách route `/vi-kdpay` ra cấp root độc lập trong `app.routes.ts` kèm Topbar riêng và nút quay lại theo `returnUrl`.
- [x] T006 Thiết kế lại Modal Rút tiền thành Stepper 3 bước đồng bộ theme dự án và thêm Modal Quản lý PIN.
- [x] T007 Phân trang Lịch sử biến động 6 giao dịch/trang và hiển thị badge `Chờ Admin duyệt` / `Từ chối`.


## KDExpress · Phạm vi bổ sung

- [ ] Ghi nhận thanh toán có tham chiếu, hoàn theo nguồn đủ điều kiện. Chuyển giữa ví Shop và KDpay bằng giao dịch cân hai vế, không ghi đè số dư cá nhân.
- [ ] Kiểm tra các ca nghiệm thu liên quan và cập nhật checklist chung. [Mục 10](../../docs/kdexpress-checklist.md#k10) · [Mục 11](../../docs/kdexpress-checklist.md#k11)

Đã kiểm tra hủy đơn tổng thanh toán KDpay và VietQR chưa có ví hoạt động. Trường hợp sau chờ admin xác nhận chi hoàn từng kiện. [Bằng chứng ngày 31/12](../../docs/kdexpress-checklist.md#kd3112).
