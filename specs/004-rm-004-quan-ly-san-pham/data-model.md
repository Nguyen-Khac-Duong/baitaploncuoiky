# Data Model: RM-004 — Quản lý Sản phẩm Admin

## 1. Entities & Data Contracts

### 1.1 Entity `SanPham` (Domain)
*`aspnet-core/src/testtttt88.Domain/SanPhams/SanPham.cs`*
- Kế thừa `FullAuditedAggregateRoot<Guid>` (tự động có `CreationTime`, `CreatorId`, `IsDeleted`).
- Thuộc tính: `Ten`, `MoTa`, `Gia` (`decimal`), `SoLuongTon` (`int`), `HinhAnh`, `DanhMucId` (`Guid`), `CuaHangId` (`Guid`).

### 1.2 DTOs (`Application.Contracts`)
```csharp
public class CreateUpdateSanPhamDto
{
    public string Ten { get; set; }
    public string? MoTa { get; set; }
    public decimal Gia { get; set; }
    public int SoLuongTon { get; set; }
    public string? HinhAnh { get; set; }
    public Guid DanhMucId { get; set; }
    public Guid CuaHangId { get; set; }
}
```

## 2. Database Schema
- Bảng `AppSanPhams` cấu hình trong `testtttt88DbContext` với khóa ngoại tới `AppDanhMucs` và `AppCuaHangs`, lọc mềm `IsDeleted = 0`.
