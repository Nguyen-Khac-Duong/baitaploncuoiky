# Data Model: RM-005 — Giỏ hàng, Voucher & Đặt hàng Split Order

## 1. Entities & Data Contracts

### 1.1 `DonHangTong` & `DonHang` (Backend Entities)
- `DonHangTong` (`AppDonHangTongs`): `Id`, `MaDonTong` (`MALL...`), `TenKhachHang`, `SoDienThoai`, `DiaChi`, `TongTien`, `PhuongThucThanhToan` (`COD` | `ChuyenKhoan` | `KDpay`), `TrangThai`, `NguoiDungId`.
- `DonHang` (`AppDonHangs`): `Id`, `MaDon` (`DH...`), `DonHangTongId`, `CuaHangId`, `TongTien`, `PhiHoaHongSan`, `ThucNhanCuaShop`, `TrangThai`, `DaQuyetToan`.

### 1.2 `CreateDonHangDto` (Input Đặt Hàng)
```csharp
public class CreateDonHangDto
{
    public string TenKhachHang { get; set; }
    public string SoDienThoai { get; set; }
    public string DiaChi { get; set; }
    public string? GhiChu { get; set; }
    public string PhuongThucThanhToan { get; set; } // COD | ChuyenKhoan | KDpay
    public string? MaVoucherShop { get; set; }
    public string? MaVoucherSan { get; set; }
    public string? MaVoucher { get; set; } // Tương thích ngược
    public List<CreateChiTietDonHangDto> ChiTiet { get; set; }
}
```
