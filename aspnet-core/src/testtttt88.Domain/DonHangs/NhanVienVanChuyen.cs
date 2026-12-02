using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace testtttt88.DonHangs;

/// <summary>
/// Tài khoản nhân sự Bưu Cục Vận Chuyển (CarrierLead / CarrierShipper)
/// </summary>
public class NhanVienVanChuyen : FullAuditedAggregateRoot<Guid>
{
    public const string RoleLead = "CarrierLead";
    public const string RoleShipper = "CarrierShipper";

    public Guid NguoiDungId { get; set; }
    public Guid? LeadId { get; set; }
    public string HoTen { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string DonViVanChuyen { get; set; } = "J&T Express";
    public string VaiTro { get; set; } = RoleShipper;
    public bool DangHoatDong { get; set; } = true;
    public string? MatKhauMaHoa { get; set; }

    public NhanVienVanChuyen()
    {
    }

    public NhanVienVanChuyen(
        Guid id,
        Guid nguoiDungId,
        string hoTen,
        string email,
        string donViVanChuyen,
        string vaiTro,
        Guid? leadId = null,
        bool dangHoatDong = true)
        : base(id)
    {
        NguoiDungId = nguoiDungId;
        LeadId = leadId;
        HoTen = Check.NotNullOrWhiteSpace(hoTen, nameof(hoTen), maxLength: 128);
        Email = Check.NotNullOrWhiteSpace(email, nameof(email), maxLength: 128).ToLowerInvariant();
        DonViVanChuyen = string.IsNullOrWhiteSpace(donViVanChuyen) ? "J&T Express" : donViVanChuyen.Trim();
        VaiTro = string.IsNullOrWhiteSpace(vaiTro) ? RoleShipper : vaiTro;
        DangHoatDong = dangHoatDong;
    }
}
