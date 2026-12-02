# Data Model: RM-016 — Phân Quyền Nhân Viên Shop (Owner & Staff)

## 1. Entity `NhanVienCuaHang` (`AppNhanVienCuaHangs`)
*`aspnet-core/src/testtttt88.Domain/CuaHangs/NhanVienCuaHang.cs`*
- Kế thừa `FullAuditedAggregateRoot<Guid>`.
- Thuộc tính:
  - `CuaHangId` (`Guid`)
  - `NguoiDungId` (`Guid`)
  - `HoTen` (`string`)
  - `Email` (`string`)
  - `VaiTro` (`string`): `"Staff"` (mặc định)
  - `DangHoatDong` (`bool`)

## 2. Mở rộng `CuaHangDto`
- Thêm `VaiTroTrongShop` (`string?`): `"Owner"` | `"Staff"`.

## 3. DTOs (`NhanVienCuaHangDto.cs`)
```csharp
public class TaoNhanVienCuaHangDto
{
    public string HoTen { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string MatKhau { get; set; } = string.Empty;
}
```
