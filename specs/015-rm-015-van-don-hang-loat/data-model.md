# Data Model: RM-015 — Vận Đơn J&T Express & Xử Lý Đơn Hàng Hàng Loạt

## 1. Mở rộng Entity `DonHang` (`AppDonHangs`)
- `DonHang.TrangThaiChoLayHang = "cho_lay_hang"` (nằm giữa `cho_xu_ly` và `dang_giao`).
- Thuộc tính bổ sung trên `DonHang` & `DonHangDto`:
  - `DonViVanChuyen` (`string?`): `"J&T Express"` | `"GHN"` | `"Viettel Post"`
  - `MaVanDon` (`string?`): VD `"JT261127A1B2C3"`
  - `ThoiGianLayHang` (`DateTime?`)
  - `NguoiXuLy` (`string?`): Tên/Email tài khoản (`Owner` hoặc `Staff`) vừa xử lý đơn.

## 2. DTOs (`Application.Contracts/DonHangs`)
```csharp
public class TaoVanDonHangLoatDto
{
    public List<Guid> DonHangIds { get; set; } = new();
    public string DonViVanChuyen { get; set; } = "J&T Express";
}

public class WebhookVanChuyenDto
{
    public string MaVanDon { get; set; } = string.Empty;
    public string SuKien { get; set; } = string.Empty; // PICKED_UP | DELIVERED | DELIVERY_FAILED
    public string? GhiChu { get; set; }
}
```
