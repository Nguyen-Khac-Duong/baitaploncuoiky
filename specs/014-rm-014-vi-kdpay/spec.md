# Feature Specification: RM-014 — Cổng Ví Điện Tử KDpay & Cơ Chế Rút Tiền 3 Tầng (Unified E-Wallet)

**Feature Branch**: `014-rm-014-vi-kdpay`  
**Updated**: 2026-11-26  
**Status**: Completed  
**Roadmap ID**: [RM-014](../../docs/roadmap.md#rm-014--cổng-ví-điện-tử-kdpay--cơ-chế-rút-tiền-3-tầng-kdpay-wave-2)  
**Input**: Cổng Ví Điện Tử bên thứ 3 độc lập (`/vi-kdpay`), hợp nhất 1 số dư khả dụng chung cho cả Buyer và Chủ shop, bảo mật PIN 6 số + Email OTP thật qua Gmail SMTP và Cơ chế A phân tầng rút tiền 3 cấp.

---

## User Scenarios & Testing

### User Story 1 - Cổng Ví Độc Lập & Kích Hoạt Tường Minh Với Mã PIN 6 Số (Priority: P1)
Người dùng truy cập route độc lập `/vi-kdpay` (tách khỏi layout Sàn mua sắm, có Topbar riêng và nút quay lại theo `returnUrl`). Lần đầu sử dụng, người dùng kích hoạt ví bằng số điện thoại liên kết và tự thiết lập **Mã PIN 6 số** (`MaPinHash`). Nếu user đã mở shop trước đó, số dư khả dụng của Shop được tự động hợp nhất vào Ví KDpay.

**Acceptance Scenarios**:
1. **Given** người dùng chưa kích hoạt Ví KDpay, **When** nhập SĐT hợp lệ và Mã PIN 6 số rồi bấm Kích hoạt (`KichHoatViAsync`), **Then** ví chuyển `DaKichHoat = true`, lưu `MaPinHash` và hợp nhất số dư từ `ViCuaHang` nếu có.
2. **Given** tài khoản ví cũ đã kích hoạt nhưng chưa có `MaPinHash`, **When** bấm Rút tiền hoặc Quản lý PIN, **Then** hệ thống yêu cầu thiết lập Mã PIN 6 số (`ThietLapPinAsync`) trước khi giao dịch.
3. **Given** người dùng muốn đổi hoặc quên Mã PIN, **When** dùng Đổi PIN (`DoiPinAsync`) hoặc Quên PIN xác thực bằng mật khẩu đăng nhập (`DatLaiPinBangMatKhauAsync`), **Then** cập nhật `MaPinHash` mới an toàn; nhập sai PIN quá 5 lần sẽ bị khóa tạm 5 phút qua `IMemoryCache`.

### User Story 2 - Nạp Tiền VietQR & Nhận Hoàn Tiền Tự Động (Priority: P1)
Người dùng có thể nạp tiền vào Ví KDpay bằng mã VietQR (`NapTienAsync`) để cộng ngay vào `SoDuKhaDung`. Mọi khoản hoàn tiền từ hủy đơn trước giao hoặc trả hàng được duyệt đều tự động cộng trực tiếp vào Ví KDpay (`HoanTienHuyDonAsync`).

**Acceptance Scenarios**:
1. **Given** người dùng nạp `500.000 đ` qua VietQR, **When** xác nhận `NapTienAsync`, **Then** `SoDuKhaDung` và `TongTienDaNap` tăng `500.000 đ`, đồng bộ sang `ViCuaHang` nếu có shop, và ghi 1 dòng `GiaoDichKDpay` (`NapTien`).

### User Story 3 - Rút Tiền Cơ Chế A (3 Tầng Bảo Mật) & Stepper 3 Bước (Priority: P1)
Khi rút tiền về tài khoản ngân hàng (tối thiểu `50.000 đ`), giao diện Modal Stepper 3 bước (Thông tin $\rightarrow$ Mã PIN $\rightarrow$ Email OTP) áp dụng **Cơ chế A** kết hợp **cộng dồn hạn mức tự động trong ngày** (chỉ cộng các lệnh giải ngân tức thì `< 50tr` trong ngày, không cộng lệnh `>= 50tr` đã qua Admin duyệt):
- **Tầng 1 (Hạn mức tự động ngày `< 10.000.000 đ`):** Chỉ cần **PIN 6 số** $\rightarrow$ Tự động giải ngân tức thì (`ThanhCong`).
- **Tầng 2 (Hạn mức tự động ngày `10.000.000 đ` đến `< 50.000.000 đ`):** Cần **PIN 6 số + Email OTP 6 số** gửi qua Gmail SMTP (`SmtpSettings`) $\rightarrow$ Tự động giải ngân tức thì (`ThanhCong`).
- **Tầng 3 (Vượt `>= 50.000.000 đ/lệnh` hoặc vượt hạn mức tự động `50.000.000 đ/ngày`):** Cần **PIN 6 số + Email OTP** $\rightarrow$ Đóng băng tiền, tạo yêu cầu `ChoXuLy` đẩy sang `/admin/rut-tien` để Admin duyệt.

**Acceptance Scenarios**:
1. **Given** người dùng rút 6 lần `9.999.999 đ` trong cùng một ngày, **When** thực hiện lần 1, **Then** chỉ cần PIN 6 số; **When** thực hiện lần 2-5, **Then** bắt buộc PIN + Email OTP; **When** thực hiện lần 6 (tổng tự động chạm `59.999.994 đ >= 50tr`), **Then** hệ thống ngừng giải ngân tự động và chuyển lệnh sang chờ Admin duyệt.
2. **Given** tài khoản đã có lệnh `50tr` qua Admin duyệt trong ngày, **When** rút tiếp lệnh `5.000.000 đ`, **Then** vẫn giải ngân tự động bình thường vì lệnh `50tr` của Admin không bị tính vào hạn mức tự động.

### User Story 4 - Lịch Sử Biến Động Phân Trang & Hiển Thị Trạng Thái Chờ Duyệt (Priority: P2)
Tại `/vi-kdpay`, hiển thị rõ số tiền đang chờ Admin duyệt rút ngay trên thẻ Ví (`TienDangChoDuyetRut`), badge `Chờ Admin duyệt` / `Từ chối` trên từng dòng giao dịch, lọc theo 6 loại giao dịch và phân trang **6 giao dịch / trang** (`← Trước` / `Sau →`).

**Acceptance Scenarios**:
1. **Given** người dùng có 24 giao dịch lịch sử, **When** mở `/vi-kdpay`, **Then** hiển thị 6 giao dịch trang 1, tổng 4 trang, và tự động reset về trang 1 khi đổi tab lọc.

---

## Requirements & Backend Integration
- **FR-001**: Thực thể Domain: `ViKDpay` (`DaKichHoat`, `SoDienThoaiLienKet`, `MaPinHash`, `SoDuKhaDung`, `SoDuDongBang`), `GiaoDichKDpay` kế thừa `FullAuditedAggregateRoot<Guid>`.
- **FR-002**: `ViKDpayManager` quản lý hash/verify PIN (`SHA256`), giải ngân tức thì (`RutTienTuDongThanhCongAsync`), đóng băng chờ duyệt (`RutTienAsync`), thanh toán (`ThanhToanDonHangAsync`), hoàn tiền (`HoanTienHuyDonAsync`) và đồng bộ 2 chiều với `ViCuaHang`.
- **FR-003**: `ViKDpayAppService` cài đặt chống brute-force PIN/OTP (sai 5 lần khóa/hủy via `IMemoryCache`), gửi Email OTP thật qua `System.Net.Mail.SmtpClient` (`SmtpSettings` trong `appsettings.json`), và cộng dồn hạn mức tự động trong ngày (`GetTongDaRutTrongNgayAsync`).
- **FR-004**: `ViKdpayComponent` (route độc lập `/vi-kdpay`) sử dụng Angular 18+ Standalone, Signals, Reactive Forms (kích hoạt ví, quản lý PIN) và Modal Stepper 3 bước.

## Mở rộng KDExpress · Chưa nghiệm thu

Ghi nhận thanh toán có tham chiếu, hoàn theo nguồn đủ điều kiện. Chuyển giữa ví Shop và KDpay bằng giao dịch cân hai vế, không ghi đè số dư cá nhân.

[Mục 10](../../docs/kdexpress-checklist.md#k10) · [Mục 11](../../docs/kdexpress-checklist.md#k11) · [Các việc cần làm](tasks.md)

<!-- CURRENT-BASELINE-2026-12-31 -->
## Bản cập nhật đối chiếu mã nguồn ngày 31/12/2026

**RM-014 — Ví KDpay**

Kích hoạt ví, PIN, nạp mô phỏng VietQR, thanh toán, hoàn và rút. Giữ khóa PIN, OTP và duyệt rút theo ngưỡng trong ViKDpayManager; không suy diễn ngưỡng từ giao diện.

Nguồn đối chiếu trong aspnet-core/src/testtttt88 hoặc Angular
Domain/ViKDpays; Application/ViKDpays

Phần cập nhật này thay thế nội dung cũ mâu thuẫn về nghiệp vụ. Các kịch bản còn phù hợp phía trên được giữ lại. Trạng thái thực hiện cần đối chiếu code và kiểm thử, không suy ra nghiệm thu toàn hệ thống từ nhãn Completed hoặc Chưa nghiệm thu cũ. Quy tắc xuyên phân hệ và hướng chuyển Java nằm tại [README](../../README.md).
