using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace testtttt88.CuaHangs;

/// <summary>
/// Tài khoản nhân viên vận hành của Gian Hàng (Sub-account Staff - RM-016)
/// </summary>
public class NhanVienCuaHang : FullAuditedAggregateRoot<Guid>
{
    public const string VaiTroStaff = "Staff";

    public Guid CuaHangId { get; set; }
    public Guid NguoiDungId { get; set; }
    public string HoTen { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string VaiTro { get; set; } = VaiTroStaff;
    public bool DangHoatDong { get; set; } = true;
    public string? MatKhauMaHoa { get; set; }

    public NhanVienCuaHang()
    {
    }

    public NhanVienCuaHang(
        Guid id,
        Guid cuaHangId,
        Guid nguoiDungId,
        string hoTen,
        string email,
        string vaiTro = VaiTroStaff,
        bool dangHoatDong = true)
        : base(id)
    {
        CuaHangId = cuaHangId;
        NguoiDungId = nguoiDungId;
        HoTen = Check.NotNullOrWhiteSpace(hoTen, nameof(hoTen), maxLength: 128);
        Email = Check.NotNullOrWhiteSpace(email, nameof(email), maxLength: 128).ToLowerInvariant();
        VaiTro = string.IsNullOrWhiteSpace(vaiTro) ? VaiTroStaff : vaiTro;
        DangHoatDong = dangHoatDong;
    }
}
