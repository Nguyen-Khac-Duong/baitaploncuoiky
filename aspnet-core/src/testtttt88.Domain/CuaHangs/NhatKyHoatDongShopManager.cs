using System;
using System.Threading.Tasks;
using testtttt88.DonHangs;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;
using Volo.Abp.Users;

namespace testtttt88.CuaHangs;

/// <summary>
/// Domain Service dùng chung để ghi nhận nhật ký hoạt động cho Shop và Đơn hàng (Audit Trail).
/// </summary>
public class NhatKyHoatDongShopManager : DomainService
{
    private readonly IRepository<NhatKyHoatDongShop, Guid> _nhatKyRepo;
    private readonly IRepository<CuaHang, Guid> _cuaHangRepo;
    private readonly IRepository<NhanVienCuaHang, Guid> _nhanVienRepo;
    private readonly IRepository<NhanVienVanChuyen, Guid> _carrierRepo;
    private readonly ICurrentUser _currentUser;

    public NhatKyHoatDongShopManager(
        IRepository<NhatKyHoatDongShop, Guid> nhatKyRepo,
        IRepository<CuaHang, Guid> cuaHangRepo,
        IRepository<NhanVienCuaHang, Guid> nhanVienRepo,
        IRepository<NhanVienVanChuyen, Guid> carrierRepo,
        ICurrentUser currentUser)
    {
        _nhatKyRepo = nhatKyRepo;
        _cuaHangRepo = cuaHangRepo;
        _nhanVienRepo = nhanVienRepo;
        _carrierRepo = carrierRepo;
        _currentUser = currentUser;
    }

    public async Task<(Guid? UserId, string DisplayName, string Role)> ResolveCurrentActorAsync(
        Guid? cuaHangId = null,
        string? roleOverride = null,
        string? nameOverride = null)
    {
        var userId = _currentUser.Id;
        var baseName = !string.IsNullOrWhiteSpace(nameOverride)
            ? nameOverride.Trim()
            : (!string.IsNullOrWhiteSpace(_currentUser.Name) && !string.IsNullOrWhiteSpace(_currentUser.UserName) && !string.Equals(_currentUser.Name, _currentUser.UserName, StringComparison.OrdinalIgnoreCase)
                ? $"{_currentUser.Name} ({_currentUser.UserName})"
                : (_currentUser.Name ?? _currentUser.UserName ?? _currentUser.Email ?? "Hệ thống"));

        if (!string.IsNullOrWhiteSpace(roleOverride))
        {
            return (userId, baseName, roleOverride);
        }

        if (!userId.HasValue)
        {
            return (null, baseName, NhatKyHoatDongShop.VaiTroHeThong);
        }

        if (_currentUser.IsInRole("admin"))
        {
            return (userId, baseName, NhatKyHoatDongShop.VaiTroAdmin);
        }

        if (cuaHangId.HasValue && cuaHangId.Value != Guid.Empty)
        {
            var shop = await _cuaHangRepo.FindAsync(cuaHangId.Value);
            if (shop != null && shop.ChuSoHuuId == userId.Value)
            {
                return (userId, $"{baseName} [Chủ Shop]", NhatKyHoatDongShop.VaiTroChuShop);
            }

            var staff = await _nhanVienRepo.FirstOrDefaultAsync(x =>
                x.CuaHangId == cuaHangId.Value && x.NguoiDungId == userId.Value);
            if (staff != null)
            {
                return (userId, $"{staff.HoTen} ({staff.Email})", NhatKyHoatDongShop.VaiTroNhanVien);
            }
        }
        else
        {
            var anyStaff = await _nhanVienRepo.FirstOrDefaultAsync(x => x.NguoiDungId == userId.Value && x.DangHoatDong);
            if (anyStaff != null)
            {
                return (userId, $"{anyStaff.HoTen} ({anyStaff.Email})", NhatKyHoatDongShop.VaiTroNhanVien);
            }
        }

        var carrier = await _carrierRepo.FirstOrDefaultAsync(x => x.NguoiDungId == userId.Value);
        if (carrier != null)
        {
            var role = carrier.VaiTro == NhanVienVanChuyen.RoleShipper
                ? NhatKyHoatDongShop.VaiTroShipper
                : NhatKyHoatDongShop.VaiTroDvvc;
            return (userId, $"{carrier.HoTen} ({carrier.DonViVanChuyen})", role);
        }

        return (userId, baseName, NhatKyHoatDongShop.VaiTroKhachHang);
    }

    public async Task GhiNhanAsync(
        Guid cuaHangId,
        string loaiDoiTuong,
        string hanhDong,
        string tieuDe,
        string moTa,
        Guid? donHangId = null,
        string? maDoiTuong = null,
        string? roleOverride = null,
        string? nameOverride = null)
    {
        if (cuaHangId == Guid.Empty && !donHangId.HasValue)
        {
            return;
        }

        try
        {
            var (actorId, actorName, actorRole) = await ResolveCurrentActorAsync(cuaHangId, roleOverride, nameOverride);
            var log = new NhatKyHoatDongShop(
                GuidGenerator.Create(),
                cuaHangId,
                loaiDoiTuong,
                hanhDong,
                tieuDe,
                moTa,
                actorName,
                actorRole,
                actorId,
                donHangId,
                maDoiTuong
            );
            await _nhatKyRepo.InsertAsync(log);
        }
        catch
        {
            // Không để việc ghi nhật ký làm gián đoạn giao dịch nghiệp vụ chính
        }
    }
}
