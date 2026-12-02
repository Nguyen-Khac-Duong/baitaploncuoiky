# Data Model: RM-017 — KDExpress Portal & App Shipper Mobile

## 1. Thực thể mới (`NhanVienVanChuyen` — `testtttt88.Domain/DonHangs/NhanVienVanChuyen.cs`)

| Thuộc tính | Kiểu dữ liệu | Ràng buộc | Mô tả |
|---|---|---|---|
| `Id` | `Guid` | PK (`FullAuditedAggregateRoot<Guid>`) | Khóa chính |
| `NguoiDungId` | `Guid` | Required, Index | FK tới `AbpUsers` |
| `LeadId` | `Guid?` | Index | ID của `NhanVienVanChuyen` (Lead) quản lý (nếu là `CarrierShipper`) |
| `HoTen` | `string` | Max 128 | Tên Trưởng Bưu Cục hoặc Shipper |
| `Email` | `string` | Max 128 | Email đăng nhập nội bộ |
| `DonViVanChuyen` | `string` | Max 64 | `J&T Express`, `Giao Hàng Nhanh (GHN)`, `Viettel Post` |
| `VaiTro` | `string` | Max 32 | `CarrierLead` hoặc `CarrierShipper` |
| `DangHoatDong` | `bool` | Default `true` | Trạng thái hoạt động (khóa đồng bộ `LockoutEnd`) |
| `MatKhauMaHoa` | `string?` | Max 512 | Mật khẩu mã hóa để Lead cấp lại cho Shipper |

## 2. Trường bổ sung trên `DonHang` (`testtttt88.Domain/DonHangs/DonHang.cs`)

| Thuộc tính | Kiểu dữ liệu | Mô tả |
|---|---|---|
| `GhiChuVanChuyen` | `string?` (Max 500) | Ghi chú quét lấy hàng / hẹn giao lại / lý do hoàn hàng |
| `AnhPOD` | `string?` (Max 2048) | Ảnh bằng chứng giao hàng (Proof of Delivery) |
| `DaNopCod` | `bool` | Cờ xác nhận Shipper đã nộp tiền mặt COD về Bưu cục |
| `ThoiGianNopCod` | `DateTime?` | Thời điểm bàn giao tiền COD |
| `ShipperId` | `Guid?` | ID `AbpUsers` của Shipper được Lead phân công |
| `TenShipper` | `string?` (Max 128) | Tên Shipper phụ trách |
