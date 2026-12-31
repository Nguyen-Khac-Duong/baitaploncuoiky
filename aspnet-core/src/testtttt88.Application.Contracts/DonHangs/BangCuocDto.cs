using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace testtttt88.DonHangs;

public class BangCuocDto
{
    public int PhienBan { get; set; } = 1;
    public int NoiThanh { get; set; } = 15000;
    public int NoiTinh { get; set; } = 20000;
    public int LienTinh { get; set; } = 30000;
    public int VungXa { get; set; } = 40000;
    public int Buoc500G { get; set; } = 5000;
    public int GiaoNhanh { get; set; } = 10000;
    public int CongKenh { get; set; } = 15000;
    public int PhiHoan { get; set; } = 15000;
    public int GioiHanGiao { get; set; } = 3;
    public string KhuVucXa { get; set; } = "";
    public DateTime? HieuLuc { get; set; }

}

public class BaoGiaInput
{
    [Required, MaxLength(512)]
    public string DiaChi { get; set; } = "";
    public bool GiaoNhanh { get; set; }
    [MinLength(1)]
    public List<CreateChiTietDonHangDto> ChiTiet { get; set; } = new();
}

public class CuocKienDto
{
    public Guid CuaHangId { get; set; }
    public string TenShop { get; set; } = "";
    public string Vung { get; set; } = "";
    public decimal Gram { get; set; }
    public decimal CoBan { get; set; }
    public decimal VuotCan { get; set; }
    public decimal CongKenh { get; set; }
    public decimal GiaoNhanh { get; set; }
    public bool UocTinh { get; set; }
    public decimal Phi { get; set; }
    public int PhienBan { get; set; }
}
