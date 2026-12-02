using System;
using System.Collections.Generic;
using Volo.Abp.Application.Dtos;

namespace testtttt88.ViKDpays;

public class ViKDpayDto : FullAuditedEntityDto<Guid>
{
    public Guid NguoiDungId { get; set; }
    public string MaVi { get; set; } = string.Empty;
    public decimal SoDuKhaDung { get; set; }
    public decimal SoDuDongBang { get; set; }
    public decimal TienDangChoDuyetRut { get; set; }
    public decimal TongDaRutTrongNgay { get; set; }
    public decimal TongTienDaNap { get; set; }
    public decimal TongTienDaRut { get; set; }
    public decimal TongTienDaChi { get; set; }
    public decimal TongTienDaNhan { get; set; }
    public string? SoTaiKhoanNganHang { get; set; }
    public string? TenNganHang { get; set; }
    public string? TenChuTaiKhoan { get; set; }
    public bool DaKichHoat { get; set; }
    public bool DaCoPin { get; set; }
    public string? EmailLienKet { get; set; }
    public string? SoDienThoaiLienKet { get; set; }
    public DateTime? NgayKichHoat { get; set; }
    public bool CoShopLienKet { get; set; }
    public string? TenShopLienKet { get; set; }
    public List<GiaoDichKDpayDto> GiaoDichGanNhat { get; set; } = new();
}

public class KichHoatViKDpayInputDto
{
    public string SoDienThoai { get; set; } = string.Empty;
    public string MaPin { get; set; } = string.Empty;
    public string? SoTaiKhoanNganHang { get; set; }
    public string? TenNganHang { get; set; }
    public string? TenChuTaiKhoan { get; set; }
}

public class GiaoDichKDpayDto : EntityDto<Guid>
{
    public Guid ViKDpayId { get; set; }
    public Guid NguoiDungId { get; set; }
    public string MaGiaoDich { get; set; } = string.Empty;
    public string LoaiGiaoDich { get; set; } = string.Empty;
    public decimal SoTien { get; set; }
    public decimal SoDuSauGiaoDich { get; set; }
    public string MoTa { get; set; } = string.Empty;
    public string? MaDonHangLienQuan { get; set; }
    public string TrangThai { get; set; } = "ThanhCong";
    public DateTime CreationTime { get; set; }
}

public class NapTienKDpayInputDto
{
    public decimal SoTien { get; set; }
    public string? MoTa { get; set; }
}

public class RutTienKDpayInputDto
{
    public decimal SoTien { get; set; }
    public string SoTaiKhoan { get; set; } = string.Empty;
    public string TenNganHang { get; set; } = string.Empty;
    public string TenChuTaiKhoan { get; set; } = string.Empty;
    public string MaPin { get; set; } = string.Empty;
    public string? MaOtp { get; set; }
}

public class ThietLapPinKDpayInputDto
{
    public string MaPin { get; set; } = string.Empty;
}

public class DoiPinKDpayInputDto
{
    public string MaPinCu { get; set; } = string.Empty;
    public string MaPinMoi { get; set; } = string.Empty;
}

public class DatLaiPinBangMatKhauInputDto
{
    public string MatKhauDangNhap { get; set; } = string.Empty;
    public string MaPinMoi { get; set; } = string.Empty;
}

public class KetQuaGuiOtpDto
{
    public bool ThanhCong { get; set; }
    public string ThongBao { get; set; } = string.Empty;
    public string? EmailNhan { get; set; }
    public int HetHanSauGiay { get; set; }
}

public class ThanhToanDonHangKDpayInputDto
{
    public Guid DonHangTongId { get; set; }
}
