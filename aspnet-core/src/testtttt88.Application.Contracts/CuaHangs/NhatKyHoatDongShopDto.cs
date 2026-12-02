using System;
using System.Collections.Generic;
using Volo.Abp.Application.Dtos;

namespace testtttt88.CuaHangs;

public class NhatKyHoatDongShopDto : CreationAuditedEntityDto<Guid>
{
    public Guid CuaHangId { get; set; }
    public Guid? DonHangId { get; set; }
    public string? MaDoiTuong { get; set; }
    public string LoaiDoiTuong { get; set; } = string.Empty;
    public string HanhDong { get; set; } = string.Empty;
    public string TieuDe { get; set; } = string.Empty;
    public string MoTa { get; set; } = string.Empty;
    public Guid? NguoiThucHienId { get; set; }
    public string TenNguoiThucHien { get; set; } = string.Empty;
    public string VaiTroNguoiThucHien { get; set; } = string.Empty;
}

public class GhiNhanXuatCsvDonHangDto
{
    public List<Guid> DonHangIds { get; set; } = new();
    public string? DonViVanChuyen { get; set; }
    public string? TenFile { get; set; }
}

public class LocNhatKyShopInputDto
{
    public Guid? NguoiThucHienId { get; set; }
    public string? LoaiDoiTuong { get; set; }
    public string? TuKhoa { get; set; }
    public int MaxResultCount { get; set; } = 150;
}

public class ThongKeNhanVienDto
{
    public Guid? NguoiThucHienId { get; set; }
    public string TenNguoiThucHien { get; set; } = string.Empty;
    public string VaiTroNguoiThucHien { get; set; } = string.Empty;
    public int SoDonDaXuLy { get; set; }
    public int SoVanDonDaTao { get; set; }
    public int SoLuotXuatCsv { get; set; }
    public int SoThaoTacKhac { get; set; }
    public DateTime? LanHoatDongCuoi { get; set; }
}
