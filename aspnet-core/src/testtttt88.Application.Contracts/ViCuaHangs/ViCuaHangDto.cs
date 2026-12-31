using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace testtttt88.ViCuaHangs;

public class ChuyenDoanhThuDto
{
    [Required]
    public string PhienBan { get; set; } = "";
    public decimal SoTien { get; set; }
}

public class ViCuaHangDto : FullAuditedEntityDto<Guid>
{
    public string PhienBan { get; set; } = "";
    public decimal CoTheChuyen { get; set; }
    public Guid CuaHangId { get; set; }
    public decimal SoDuKhaDung { get; set; }
    public decimal SoDuTamGiu { get; set; }
    public decimal TongTienDaRut { get; set; }
    public decimal TongTienDangChoDuyet { get; set; }
}

public class GiaoDichViDto : CreationAuditedEntityDto<Guid>
{
    public Guid ViCuaHangId { get; set; }
    public Guid CuaHangId { get; set; }
    public string LoaiGiaoDich { get; set; } = string.Empty;
    public decimal SoTien { get; set; }
    public decimal SoDuSauGiaoDich { get; set; }
    public string MoTa { get; set; } = string.Empty;
    public string? MaDonHangLienQuan { get; set; }
}

public class YeuCauRutTienDto : FullAuditedEntityDto<Guid>
{
    public Guid CuaHangId { get; set; }
    public string? TenCuaHang { get; set; }
    public decimal SoTien { get; set; }
    public string TenNganHang { get; set; } = string.Empty;
    public string SoTaiKhoan { get; set; } = string.Empty;
    public string TenChuTaiKhoan { get; set; } = string.Empty;
    public string TrangThai { get; set; } = string.Empty;
    public string? GhiChu { get; set; }
    public string? LyDoTuChoi { get; set; }
    public DateTime? NgayXuLy { get; set; }
}

public class TaoYeuCauRutTienDto
{
    [Required]
    [Range(50000, 1000000000, ErrorMessage = "Số tiền rút tối thiểu là 50,000 VNĐ")]
    public decimal SoTien { get; set; }

    [MaxLength(256)]
    public string? GhiChu { get; set; }
}

public class XuLyRutTienDto
{
    [Required]
    public bool DongY { get; set; }

    [MaxLength(512)]
    public string? LyDoTuChoi { get; set; }
}

public class AdminFinancialSummaryDto
{
    public decimal TongDoanhThuSan { get; set; }
    public decimal HoaHongChoDoiSoat { get; set; }
    public decimal TaiTroDaGhiSo { get; set; }
    public decimal TongHoaHongSan { get; set; }
    public decimal TongTienEscrowTamGiu { get; set; }
    public decimal TongSoDuKhaDungShop { get; set; }
    public decimal TongTienDaGiaiNgan { get; set; }
    public decimal TongChoDuyetRut { get; set; }
}

