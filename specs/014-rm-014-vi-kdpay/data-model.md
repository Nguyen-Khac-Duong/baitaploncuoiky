# Data Model: RM-014 — Cổng Ví Điện Tử KDpay & Rút Tiền 3 Tầng

## 1. Entities & Data Contracts

### 1.1 `ViKDpay` (`AppViKDpays`) & `GiaoDichKDpay` (`AppGiaoDichKDpays`)
- `ViKDpay`: `Id`, `NguoiDungId`, `MaVi` (`KDPAY...`), `SoDuKhaDung`, `SoDuDongBang`, `TongTienDaNap`, `TongTienDaRut`, `TongTienDaChi`, `TongTienDaNhan`, `SoTaiKhoanNganHang`, `TenNganHang`, `TenChuTaiKhoan`, `DaKichHoat`, `SoDienThoaiLienKet`, `MaPinHash`, `NgayKichHoat`.
- `GiaoDichKDpay`: `Id`, `ViKDpayId`, `NguoiDungId`, `MaGiaoDich`, `LoaiGiaoDich` (`NapTien` | `ThanhToanDonHang` | `HoanTienHuyDon` | `NhanTienBanHang` | `RutTien`), `SoTien`, `SoDuSauGiaoDich`, `MoTa`, `MaDonHangLienQuan`, `TrangThai` (`ThanhCong` | `ChoXuLy` | `TuChoi`).

### 1.2 DTOs Mới (PIN, Email OTP & Cơ chế A)
- `ViKDpayDto`: bổ sung `DaCoPin`, `EmailLienKet`, `TienDangChoDuyetRut`, `TongDaRutTrongNgay`.
- `RutTienKDpayInputDto`: `{ soTien, soTaiKhoan, tenNganHang, tenChuTaiKhoan, maPin, maOtp? }`.
- `ThietLapPinKDpayInputDto`, `DoiPinKDpayInputDto`, `DatLaiPinBangMatKhauInputDto`, `KetQuaGuiOtpDto`.

## 2. Cấu hình & Cache
- `appsettings.json` (`SmtpSettings`): `Host`, `Port`, `EnableSsl`, `UserName`, `Password`, `FromName`.
- `IMemoryCache` keys: `KDPAY_PIN_FAIL_{userId}` (lockout 5 lần / 5 phút), `KDPAY_OTP_WITHDRAW_{userId}` (OTP 6 số hết hạn 5 phút, tối đa 5 lần sai).
