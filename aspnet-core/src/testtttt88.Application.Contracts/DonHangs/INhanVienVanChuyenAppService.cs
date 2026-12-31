using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace testtttt88.DonHangs;

public class NhanVienVanChuyenDto : FullAuditedEntityDto<Guid>
{
    public Guid NguoiDungId { get; set; }
    public Guid? LeadId { get; set; }
    public string HoTen { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string DonViVanChuyen { get; set; } = string.Empty;
    public string? NhiemVu { get; set; }
    public string VaiTro { get; set; } = string.Empty;
    public bool DangHoatDong { get; set; }
    public string? MatKhau { get; set; }
}

public class DangKyLeadVanChuyenDto
{
    [Required(ErrorMessage = "Vui lòng nhập họ tên Trưởng Bưu Cục.")]
    [MaxLength(128)]
    public string HoTen { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập email đăng nhập.")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
    [MaxLength(128)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu (tối thiểu 6 ký tự).")]
    [MinLength(6)]
    public string MatKhau { get; set; } = string.Empty;

    [Required]
    [MaxLength(64)]
    public string DonViVanChuyen { get; set; } = "J&T Express";
}

public class TaoShipperDto
{
    [Required(ErrorMessage = "Vui lòng nhập họ tên Shipper.")]
    [MaxLength(128)]
    public string HoTen { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập email đăng nhập.")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
    [MaxLength(128)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu (tối thiểu 6 ký tự).")]
    [MinLength(6)]
    public string MatKhau { get; set; } = string.Empty;
}

public class ResetMatKhauShipperDto
{
    [Required]
    [MinLength(6)]
    public string MatKhauMoi { get; set; } = string.Empty;
}

public class GanShipperDonHangDto
{
    [Required]
    public Guid DonHangId { get; set; }

    public Guid? ShipperNhanVienId { get; set; }
}

public interface INhanVienVanChuyenAppService : IApplicationService
{
    Task<NhanVienVanChuyenDto> DangKyLeadAsync(DangKyLeadVanChuyenDto input);
    Task<NhanVienVanChuyenDto?> GetMyProfileAsync();
    Task<List<NhanVienVanChuyenDto>> GetMyShippersAsync();
    Task<NhanVienVanChuyenDto> CreateShipperAsync(TaoShipperDto input);
    Task<NhanVienVanChuyenDto> ToggleShipperStatusAsync(Guid id);
    Task ResetShipperPasswordAsync(Guid id, ResetMatKhauShipperDto input);
    Task DeleteShipperAsync(Guid id);
    Task<DonHangDto> GanShipperChoDonAsync(GanShipperDonHangDto input);
    Task<List<NhanVienVanChuyenDto>> GetAllCarriersForAdminAsync();
    Task<NhanVienVanChuyenDto> AdminToggleStatusAsync(Guid id);
}
