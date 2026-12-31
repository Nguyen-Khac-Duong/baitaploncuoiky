using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using testtttt88.CuaHangs;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;
using Volo.Abp.Security.Encryption;
using Volo.Abp.Users;

namespace testtttt88.DonHangs;

[Authorize]
public class NhanVienVanChuyenAppService : testtttt88AppService, INhanVienVanChuyenAppService
{
    private readonly IRepository<NhanVienVanChuyen, Guid> _carrierRepo;
    private readonly IRepository<DonHang, Guid> _donHangRepo;
    private readonly IdentityUserManager _userManager;
    private readonly IdentityRoleManager _roleManager;
    private readonly IStringEncryptionService _encryptionService;
    private readonly NhatKyHoatDongShopManager _nhatKyManager;

    public NhanVienVanChuyenAppService(
        IRepository<NhanVienVanChuyen, Guid> carrierRepo,
        IRepository<DonHang, Guid> donHangRepo,
        IdentityUserManager userManager,
        IdentityRoleManager roleManager,
        IStringEncryptionService encryptionService,
        NhatKyHoatDongShopManager nhatKyManager)
    {
        _carrierRepo = carrierRepo;
        _donHangRepo = donHangRepo;
        _userManager = userManager;
        _roleManager = roleManager;
        _encryptionService = encryptionService;
        _nhatKyManager = nhatKyManager;
    }

    private async Task EnsureRoleExistsAsync(string roleName)
    {
        if (await _roleManager.FindByNameAsync(roleName) == null)
        {
            await _roleManager.CreateAsync(new IdentityRole(GuidGenerator.Create(), roleName, CurrentTenant.Id)
            {
                IsDefault = false,
                IsPublic = false
            });
        }
    }

    private NhanVienVanChuyenDto MapToDto(NhanVienVanChuyen x, bool includePassword)
    {
        string? matKhau = null;
        if (includePassword && x.Duty() == null && !string.IsNullOrWhiteSpace(x.MatKhauMaHoa))
        {
            try
            {
                matKhau = _encryptionService.Decrypt(x.MatKhauMaHoa);
            }
            catch
            {
                matKhau = null;
            }
        }

        return new NhanVienVanChuyenDto
        {
            Id = x.Id,
            NguoiDungId = x.NguoiDungId,
            LeadId = x.LeadId,
            HoTen = x.HoTen,
            Email = x.Email,
            DonViVanChuyen = x.DonViVanChuyen,
            NhiemVu = x.Duty(),
            VaiTro = x.VaiTro,
            DangHoatDong = x.DangHoatDong,
            MatKhau = matKhau,
            CreationTime = x.CreationTime
        };
    }

    private async Task<NhanVienVanChuyen> GetCurrentLeadAsync()
    {
        var userId = CurrentUser.GetId();
        var lead = await _carrierRepo.FirstOrDefaultAsync(x =>
            x.NguoiDungId == userId && x.VaiTro == NhanVienVanChuyen.RoleLead && x.DangHoatDong);
        if (lead == null)
        {
            throw new UserFriendlyException("Chỉ Trưởng Bưu Cục (Lead ĐVVC) mới có quyền thực hiện thao tác này!");
        }
        return lead;
    }

    [Authorize(Roles = "admin")]
    public async Task<NhanVienVanChuyenDto> DangKyLeadAsync(DangKyLeadVanChuyenDto input)
    {
        var cleanEmail = input.Email.Trim().ToLowerInvariant();
        var cleanName = input.HoTen.Trim();
        if (await _carrierRepo.AnyAsync(x => x.VaiTro == NhanVienVanChuyen.RoleLead))
            throw new UserFriendlyException("Bưu cục trung tâm đã tồn tại.");
        const string dvvc = "KDExpress";

        var existingUser = await _userManager.FindByEmailAsync(cleanEmail);
        if (existingUser != null)
        {
            throw new UserFriendlyException("Email này đã tồn tại trên hệ thống! Vui lòng dùng Email riêng cho Trưởng Bưu Cục.");
        }

        var user = new IdentityUser(GuidGenerator.Create(), cleanEmail, cleanEmail, CurrentTenant.Id)
        {
            Name = cleanName
        };
        var createRes = await _userManager.CreateAsync(user, input.MatKhau);
        if (!createRes.Succeeded)
        {
            throw new UserFriendlyException(string.Join("; ", createRes.Errors.Select(e => e.Description)));
        }

        await EnsureRoleExistsAsync(NhanVienVanChuyen.RoleLead);
        await _userManager.AddToRoleAsync(user, NhanVienVanChuyen.RoleLead);

        var lead = new NhanVienVanChuyen(
            GuidGenerator.Create(),
            user.Id,
            cleanName,
            cleanEmail,
            dvvc,
            NhanVienVanChuyen.RoleLead,
            null,
            true
        );
        await _carrierRepo.InsertAsync(lead, autoSave: true);
        return MapToDto(lead, false);
    }

    public async Task<NhanVienVanChuyenDto?> GetMyProfileAsync()
    {
        var userId = CurrentUser.GetId();
        var profile = await _carrierRepo.FirstOrDefaultAsync(x => x.NguoiDungId == userId && x.DangHoatDong);
        return profile == null ? null : MapToDto(profile, false);
    }

    public async Task<List<NhanVienVanChuyenDto>> GetMyShippersAsync()
    {
        var lead = await GetCurrentLeadAsync();
        var list = await _carrierRepo.GetListAsync(x => x.LeadId == lead.Id && x.VaiTro == NhanVienVanChuyen.RoleShipper);
        return list.OrderByDescending(x => x.CreationTime).Select(x => MapToDto(x, true)).ToList();
    }

    public async Task<NhanVienVanChuyenDto> CreateShipperAsync(TaoShipperDto input)
    {
        var lead = await GetCurrentLeadAsync();
        if (lead.Duty() == "OFFICE") throw new UserFriendlyException("Bưu cục đang dùng hai tài khoản COD cố định.");
        var cleanEmail = input.Email.Trim().ToLowerInvariant();
        var cleanName = input.HoTen.Trim();

        var user = await _userManager.FindByEmailAsync(cleanEmail);
        if (user == null)
        {
            user = new IdentityUser(GuidGenerator.Create(), cleanEmail, cleanEmail, CurrentTenant.Id)
            {
                Name = cleanName
            };
            var res = await _userManager.CreateAsync(user, input.MatKhau);
            if (!res.Succeeded)
            {
                throw new UserFriendlyException(string.Join("; ", res.Errors.Select(e => e.Description)));
            }
            await EnsureRoleExistsAsync(NhanVienVanChuyen.RoleShipper);
            await _userManager.AddToRoleAsync(user, NhanVienVanChuyen.RoleShipper);
        }
        else
        {
            if (!await _userManager.IsInRoleAsync(user, NhanVienVanChuyen.RoleShipper))
            {
                throw new UserFriendlyException("Email này đã thuộc tài khoản khác trên hệ thống! Vui lòng dùng Email riêng cho Shipper.");
            }
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var resetRes = await _userManager.ResetPasswordAsync(user, token, input.MatKhau);
            if (!resetRes.Succeeded)
            {
                throw new UserFriendlyException(string.Join("; ", resetRes.Errors.Select(e => e.Description)));
            }
            await _userManager.SetLockoutEndDateAsync(user, null);
            await _userManager.ResetAccessFailedCountAsync(user);
        }

        var existingShipper = await _carrierRepo.FirstOrDefaultAsync(x => x.LeadId == lead.Id && x.NguoiDungId == user.Id);
        if (existingShipper != null)
        {
            throw new UserFriendlyException("Shipper này đã tồn tại trong bưu cục của bạn!");
        }

        var shipper = new NhanVienVanChuyen(
            GuidGenerator.Create(),
            user.Id,
            cleanName,
            cleanEmail,
            lead.DonViVanChuyen,
            NhanVienVanChuyen.RoleShipper,
            lead.Id,
            true
        )
        {
            MatKhauMaHoa = _encryptionService.Encrypt(input.MatKhau)
        };
        await _carrierRepo.InsertAsync(shipper, autoSave: true);
        return MapToDto(shipper, true);
    }

    public async Task<NhanVienVanChuyenDto> ToggleShipperStatusAsync(Guid id)
    {
        var lead = await GetCurrentLeadAsync();
        var shipper = await _carrierRepo.GetAsync(id);
        if (shipper.Duty() != null) throw new UserFriendlyException("Tài khoản COD cố định được quản lý tại cấu hình local.");
        if (shipper.LeadId != lead.Id)
        {
            throw new UserFriendlyException("Bạn không có quyền thao tác trên Shipper của bưu cục khác!");
        }

        shipper.DangHoatDong = !shipper.DangHoatDong;
        await _carrierRepo.UpdateAsync(shipper, autoSave: true);

        var user = await _userManager.FindByIdAsync(shipper.NguoiDungId.ToString());
        if (user != null)
        {
            await _userManager.SetLockoutEnabledAsync(user, true);
            await _userManager.SetLockoutEndDateAsync(user, shipper.DangHoatDong ? null : DateTimeOffset.MaxValue);
        }

        return MapToDto(shipper, true);
    }

    public async Task ResetShipperPasswordAsync(Guid id, ResetMatKhauShipperDto input)
    {
        var lead = await GetCurrentLeadAsync();
        var shipper = await _carrierRepo.GetAsync(id);
        if (shipper.Duty() != null) throw new UserFriendlyException("Tài khoản COD cố định được quản lý tại cấu hình local.");
        if (shipper.LeadId != lead.Id)
        {
            throw new UserFriendlyException("Bạn không có quyền đặt lại mật khẩu Shipper của bưu cục khác!");
        }

        var user = await _userManager.FindByIdAsync(shipper.NguoiDungId.ToString());
        if (user == null)
        {
            throw new UserFriendlyException("Không tìm thấy tài khoản Shipper!");
        }

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var res = await _userManager.ResetPasswordAsync(user, token, input.MatKhauMoi);
        if (!res.Succeeded)
        {
            throw new UserFriendlyException(string.Join("; ", res.Errors.Select(e => e.Description)));
        }

        shipper.MatKhauMaHoa = _encryptionService.Encrypt(input.MatKhauMoi);
        await _carrierRepo.UpdateAsync(shipper, autoSave: true);
        await _userManager.ResetAccessFailedCountAsync(user);
        if (shipper.DangHoatDong)
        {
            await _userManager.SetLockoutEndDateAsync(user, null);
        }
    }

    public async Task DeleteShipperAsync(Guid id)
    {
        var lead = await GetCurrentLeadAsync();
        var shipper = await _carrierRepo.GetAsync(id);
        if (shipper.Duty() != null) throw new UserFriendlyException("Tài khoản COD cố định được quản lý tại cấu hình local.");
        if (shipper.LeadId != lead.Id)
        {
            throw new UserFriendlyException("Bạn không có quyền xóa Shipper của bưu cục khác!");
        }

        await _carrierRepo.DeleteAsync(shipper, autoSave: true);
    }

    public async Task<DonHangDto> GanShipperChoDonAsync(GanShipperDonHangDto input)
    {
        var lead = await GetCurrentLeadAsync();
        var donHang = await _donHangRepo.GetAsync(input.DonHangId);

        KdExpressManager.RequireCarrier(donHang, lead, true);
        donHang.CheckIncident();
        if (lead.Duty() == "OFFICE") throw new UserFriendlyException("KDExpress tự phân công theo chặng.");
        if (donHang.Stage() is not ("READY" or "WAREHOUSE" or "RETURN_STOCK" or "REVERSE_READY") ||
            donHang.TrangThai is not (DonHang.TrangThaiChoLayHang or DonHang.TrangThaiDangGiao or DonHang.TrangThaiYeuCauTraHang))
            throw new UserFriendlyException("Chỉ phân công kiện chờ lấy hoặc đang ở kho.");
        if (input.ShipperNhanVienId.HasValue)
        {
            var shipper = await _carrierRepo.GetAsync(input.ShipperNhanVienId.Value);
            if (shipper.LeadId != lead.Id || !shipper.DangHoatDong)
            {
                throw new UserFriendlyException("Shipper không hợp lệ hoặc đang bị khóa!");
            }
            donHang.ShipperId = shipper.NguoiDungId;
            donHang.TenShipper = shipper.HoTen;
        }
        else
        {
            donHang.ShipperId = null;
            donHang.TenShipper = null;
        }

        await _donHangRepo.UpdateAsync(donHang, autoSave: true);

        await _nhatKyManager.GhiNhanAsync(
            donHang.CuaHangId,
            NhatKyHoatDongShop.DoiTuongDonHang,
            input.ShipperNhanVienId.HasValue ? "PhanCongShipper" : "GoPhanCongShipper",
            input.ShipperNhanVienId.HasValue ? $"Điều phối Shipper: {donHang.TenShipper}" : "Gỡ phân công Shipper",
            input.ShipperNhanVienId.HasValue
                ? $"Bưu cục đã phân công Shipper {donHang.TenShipper} phụ trách giao đơn #{donHang.MaDon} ({donHang.MaVanDon})."
                : $"Bưu cục đã gỡ phân công Shipper cho đơn #{donHang.MaDon}.",
            donHang.Id,
            donHang.MaDon
        );

        return new DonHangDto
        {
            Id = donHang.Id,
            MaDon = donHang.MaDon,
            MaVanDon = donHang.MaVanDon,
            ShipperId = donHang.ShipperId,
            TenShipper = donHang.TenShipper
        };
    }

    public async Task<List<NhanVienVanChuyenDto>> GetAllCarriersForAdminAsync()
    {
        if (!CurrentUser.IsInRole("admin"))
        {
            throw new UserFriendlyException("Chỉ Quản trị viên sàn (Admin) mới có quyền xem danh sách đối tác vận chuyển!");
        }

        var list = await _carrierRepo.GetListAsync();
        return list.OrderByDescending(x => x.CreationTime)
            .Select(x => MapToDto(x, includePassword: false))
            .ToList();
    }

    public async Task<NhanVienVanChuyenDto> AdminToggleStatusAsync(Guid id)
    {
        if (!CurrentUser.IsInRole("admin"))
        {
            throw new UserFriendlyException("Chỉ Quản trị viên sàn (Admin) mới có quyền khóa/mở tài khoản ĐVVC!");
        }

        var item = await _carrierRepo.GetAsync(id);
        item.DangHoatDong = !item.DangHoatDong;
        await _carrierRepo.UpdateAsync(item, autoSave: true);

        var user = await _userManager.FindByIdAsync(item.NguoiDungId.ToString());
        if (user != null)
        {
            await _userManager.SetLockoutEndDateAsync(
                user,
                item.DangHoatDong ? null : DateTimeOffset.UtcNow.AddYears(100)
            );
        }

        return MapToDto(item, includePassword: false);
    }
}
