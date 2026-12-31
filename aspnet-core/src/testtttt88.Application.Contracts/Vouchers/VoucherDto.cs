using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace testtttt88.Vouchers;

public class VoucherDto : FullAuditedEntityDto<Guid>
{
    public string MaVoucher { get; set; } = string.Empty;
    public string TieuDe { get; set; } = string.Empty;
    public string? MoTa { get; set; }
    public string LoaiGiamGia { get; set; } = string.Empty;
    public decimal GiaTriGiam { get; set; }
    public decimal GiaTriDonToiThieu { get; set; }
    public decimal? GiamToiDa { get; set; }
    public int SoLuong { get; set; }
    public decimal NganSach { get; set; }
    public decimal DaGiu { get; set; }
    public decimal DaChi { get; set; }
    public int TyLeExpress { get; set; }
    public int SoLuongDaDung { get; set; }
    public int SoLuongConLai => Math.Max(0, SoLuong - SoLuongDaDung);
    public DateTime NgayBatDau { get; set; }
    public DateTime NgayKetThuc { get; set; }
    public Guid? CuaHangId { get; set; }
    public string? TenCuaHang { get; set; }
    public bool LaVoucherSan => !CuaHangId.HasValue;
    public bool KichHoat { get; set; }
}

public class KiemTraVoucherInputDto
{
    public string MaVoucher { get; set; } = string.Empty;
    public decimal TongTienHang { get; set; }
    public Guid? CuaHangId { get; set; }
}

public class KetQuaKiemTraVoucherDto
{
    public bool HopLe { get; set; }
    public decimal SoTienGiam { get; set; }
    public decimal TongTienSauGiam { get; set; }
    public string ThongBao { get; set; } = string.Empty;
    public bool LaVoucherSan { get; set; }
    public Guid? CuaHangId { get; set; }
    public VoucherDto? Voucher { get; set; }
}

public class TaoCapNhatVoucherDto : IValidatableObject
{
    public decimal NganSach { get; set; }
    public int TyLeExpress { get; set; }
    [Required]
    [MaxLength(64)]
    public string MaVoucher { get; set; } = string.Empty;

    [Required]
    [MaxLength(256)]
    public string TieuDe { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? MoTa { get; set; }

    [Required]
    [MaxLength(32)]
    public string LoaiGiamGia { get; set; } = "SoTien";

    [Range(1, 1000000000)]
    public decimal GiaTriGiam { get; set; }

    [Range(0, 1000000000)]
    public decimal GiaTriDonToiThieu { get; set; }

    [Range(0, 1000000000)]
    public decimal? GiamToiDa { get; set; }

    [Range(1, 1000000)]
    public int SoLuong { get; set; } = 100;

    public DateTime NgayBatDau { get; set; }
    public DateTime NgayKetThuc { get; set; }
    public Guid? CuaHangId { get; set; }
    public bool KichHoat { get; set; } = true;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (NgayKetThuc <= NgayBatDau)
        {
            yield return new ValidationResult("Ngày kết thúc phải lớn hơn ngày bắt đầu!", new[] { nameof(NgayKetThuc) });
        }
        if (LoaiGiamGia == "PhanTram" && GiaTriGiam > 100)
        {
            yield return new ValidationResult("Phần trăm giảm giá không được vượt quá 100%!", new[] { nameof(GiaTriGiam) });
        }
    }
}
