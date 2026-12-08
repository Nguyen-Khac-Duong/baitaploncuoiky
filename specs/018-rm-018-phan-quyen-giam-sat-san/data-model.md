# Data Model: RM-018 — Audit Log, Moderation & Multi-Role RBAC

## 1. Bảng Audit Trail (`NhatKyHoatDongShop` — `testtttt88.Domain/CuaHangs/NhatKyHoatDongShop.cs`)

| Thuộc tính | Kiểu dữ liệu | Mô tả |
|---|---|---|
| `Id` | `Guid` | Khóa chính (`FullAuditedAggregateRoot<Guid>`) |
| `CuaHangId` | `Guid` | Gian hàng liên quan |
| `DonHangId` | `Guid?` | Đơn hàng con liên quan |
| `MaDon` | `string?` | Mã đơn hiển thị nhanh trên Timeline |
| `NguoiThucHien` | `string` | Tên/Email người thao tác (Owner, ShopStaff, Carrier, Admin) |
| `VaiTroThucHien` | `string` | Vai trò tại thời điểm thực hiện (`Owner`, `Staff`, `CarrierLead`, `CarrierShipper`, `Admin`) |
| `HanhDong` | `string` | Mã hành động nghiệp vụ |
| `MoTa` | `string` | Mô tả chi tiết sự kiện hiển thị trên Timeline giám sát |

## 2. Cấu Hình Hoa Hồng & Trạng Thái Kiểm Duyệt
- `CuaHang.PhanTramHoaHong`: Cho phép Platform Admin cập nhật từng gian hàng (`UpdateCommissionAsync`) để hạch toán chính xác trong `GetAdminFinancialSummaryAsync`.
- `SanPham.IsDeleted`: Dùng để gỡ/ẩn sản phẩm vi phạm và khôi phục an toàn thông qua bộ lọc Soft Delete của ABP (`IDataFilter.Disable<ISoftDelete>()`).
