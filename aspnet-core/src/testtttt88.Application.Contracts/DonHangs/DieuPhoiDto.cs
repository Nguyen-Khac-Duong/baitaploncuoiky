using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace testtttt88.DonHangs;

public class DieuPhoiDto
{
    [MinLength(1), MaxLength(200)]
    public List<Guid> DonHangIds { get; set; } = new();
    [Required]
    public string ThaoTac { get; set; } = "";
    public decimal SoTien { get; set; }
    public string? PhieuCod { get; set; }
    [MaxLength(500)]
    public string? LyDo { get; set; }
    public string? Phien { get; set; }
    public decimal DaNhan { get; set; }
}

public class ButToanDto
{
    public Guid Id { get; set; }
    public DateTime CreationTime { get; set; }
    public Guid DonHangId { get; set; }
    public Guid? ShipperId { get; set; }
    public string MaDon { get; set; } = "";
    public string Loai { get; set; } = "";
    public string ChungTu { get; set; } = "";
    public Guid CuaHangId { get; set; }
    public string? TenShop { get; set; }
    public decimal ThuBoiThuong { get; set; }
    public decimal NoShipper { get; set; }
    public decimal ChuyenSan { get; set; }
    public decimal QuyCod { get; set; }
    public decimal TraTruoc { get; set; }
    public decimal TienShop { get; set; }
    public decimal HoaHong { get; set; }
    public decimal TaiTro { get; set; }
    public decimal Cuoc { get; set; }
}

