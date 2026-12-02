using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;
using Volo.Abp.Security.Encryption;
using Volo.Abp.Users;

namespace testtttt88.CuaHangs;

[Authorize]
public class NhanVienCuaHangAppService : testtttt88AppService, INhanVienCuaHangAppService
{
    private readonly IRepository<NhanVienCuaHang, Guid> _nhanVienRepository;
    private readonly IRepository<CuaHang, Guid> _cuaHangRepository;
    private readonly IdentityUserManager _userManager;
    private readonly IdentityRoleManager _roleManager;
    private readonly IStringEncryptionService _encryptionService;

    public NhanVienCuaHangAppService(
        IRepository<NhanVienCuaHang, Guid> nhanVienRepository,
        IRepository<CuaHang, Guid> cuaHangRepository,
        IdentityUserManager userManager,
        IdentityRoleManager roleManager,
        IStringEncryptionService encryptionService)
    {
        _nhanVienRepository = nhanVienRepository;
        _cuaHangRepository = cuaHangRepository;
        _userManager = userManager;
        _roleManager = roleManager;
        _encryptionService = encryptionService;
    }

    private async Task<CuaHang> GetOwnerShopAsync()
    {
        var userId = CurrentUser.GetId();
        var shop = await _cuaHangRepository.FirstOrDefaultAsync(x => x.ChuSoHuuId == userId);
        if (shop == null)
        {
            throw new UserFriendlyException("Chỉ Chủ gian hàng (Owner) mới có quyền quản lý tài khoản nhân viên!");
        }
        return shop;
    }

    private NhanVienCuaHangDto MapToDto(NhanVienCuaHang x)
    {
        string? matKhauGiaiMa = null;
        if (!string.IsNullOrWhiteSpace(x.MatKhauMaHoa))
        {
            try
            {
                matKhauGiaiMa = _encryptionService.Decrypt(x.MatKhauMaHoa);
            }
            catch
            {
                matKhauGiaiMa = null;
            }
        }

        return new NhanVienCuaHangDto
        {
            Id = x.Id,
            CuaHangId = x.CuaHangId,
            NguoiDungId = x.NguoiDungId,
            HoTen = x.HoTen,
            Email = x.Email,
            VaiTro = x.VaiTro,
            DangHoatDong = x.DangHoatDong,
            MatKhau = matKhauGiaiMa,
            CreationTime = x.CreationTime
        };
    }

    public async Task<List<NhanVienCuaHangDto>> GetMyStaffListAsync()
    {
        var shop = await GetOwnerShopAsync();
        var list = await _nhanVienRepository.GetListAsync(x => x.CuaHangId == shop.Id);
        return list.OrderByDescending(x => x.CreationTime).Select(MapToDto).ToList();
    }

    public async Task<NhanVienCuaHangDto> CreateAsync(TaoNhanVienCuaHangDto input)
    {
        var shop = await GetOwnerShopAsync();
        var cleanEmail = input.Email.Trim().ToLowerInvariant();
        var cleanName = input.HoTen.Trim();

        if (string.Equals(cleanEmail, shop.Email, StringComparison.OrdinalIgnoreCase))
        {
            throw new UserFriendlyException("Không thể thêm chính tài khoản Chủ gian hàng làm nhân viên!");
        }

        var user = await _userManager.FindByEmailAsync(cleanEmail);
        if (user == null)
        {
            user = new Volo.Abp.Identity.IdentityUser(
                GuidGenerator.Create(),
                cleanEmail,
                cleanEmail,
                CurrentTenant.Id
            )
            {
                Name = cleanName
            };
            var result = await _userManager.CreateAsync(user, input.MatKhau);
            if (!result.Succeeded)
            {
                var errMsg = string.Join("; ", result.Errors.Select(e => e.Description));
                throw new UserFriendlyException($"Không thể tạo tài khoản nhân viên: {errMsg}");
            }
        }
        else
        {
            if (await _userManager.IsInRoleAsync(user, "admin"))
            {
                throw new UserFriendlyException("Không thể gắn tài khoản Quản trị viên sàn làm nhân viên shop!");
            }
            var ownShop = await _cuaHangRepository.FirstOrDefaultAsync(x => x.ChuSoHuuId == user.Id);
            if (ownShop != null)
            {
                throw new UserFriendlyException("Tài khoản này đang là Chủ của một gian hàng khác!");
            }
            if (!await _userManager.IsInRoleAsync(user, "ShopStaff"))
            {
                throw new UserFriendlyException("Email này đã được đăng ký làm tài khoản Khách hàng trên sàn! Vui lòng dùng một Email công việc riêng cho Nhân viên.");
            }

            // Nếu là tài khoản ShopStaff cũ (đã từng bị xóa khỏi shop rồi tạo lại), cập nhật lại mật khẩu mới & mở khóa
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var resetResult = await _userManager.ResetPasswordAsync(user, token, input.MatKhau);
            if (!resetResult.Succeeded)
            {
                var errMsg = string.Join("; ", resetResult.Errors.Select(e => e.Description));
                throw new UserFriendlyException($"Không thể cập nhật mật khẩu nhân viên: {errMsg}");
            }
            await _userManager.SetLockoutEndDateAsync(user, null);
            await _userManager.ResetAccessFailedCountAsync(user);
        }

        var existing = await _nhanVienRepository.FirstOrDefaultAsync(x => x.CuaHangId == shop.Id && x.NguoiDungId == user.Id);
        if (existing != null)
        {
            throw new UserFriendlyException("Nhân viên này đã tồn tại trong danh sách của gian hàng!");
        }

        const string shopStaffRole = "ShopStaff";
        if (await _roleManager.FindByNameAsync(shopStaffRole) == null)
        {
            await _roleManager.CreateAsync(new Volo.Abp.Identity.IdentityRole(GuidGenerator.Create(), shopStaffRole, CurrentTenant.Id)
            {
                IsDefault = false,
                IsPublic = false
            });
        }
        if (!await _userManager.IsInRoleAsync(user, shopStaffRole))
        {
            await _userManager.AddToRoleAsync(user, shopStaffRole);
        }

        var staff = new NhanVienCuaHang(
            GuidGenerator.Create(),
            shop.Id,
            user.Id,
            cleanName,
            cleanEmail,
            NhanVienCuaHang.VaiTroStaff,
            true
        )
        {
            MatKhauMaHoa = _encryptionService.Encrypt(input.MatKhau)
        };
        await _nhanVienRepository.InsertAsync(staff, autoSave: true);
        return MapToDto(staff);
    }

    public async Task<NhanVienCuaHangDto> ToggleStatusAsync(Guid id)
    {
        var shop = await GetOwnerShopAsync();
        var staff = await _nhanVienRepository.GetAsync(id);
        if (staff.CuaHangId != shop.Id)
        {
            throw new UserFriendlyException("Bạn không có quyền thao tác trên nhân viên của gian hàng khác!");
        }

        staff.DangHoatDong = !staff.DangHoatDong;
        await _nhanVienRepository.UpdateAsync(staff, autoSave: true);

        var user = await _userManager.FindByIdAsync(staff.NguoiDungId.ToString());
        if (user != null)
        {
            await _userManager.SetLockoutEnabledAsync(user, true);
            await _userManager.SetLockoutEndDateAsync(user, staff.DangHoatDong ? null : DateTimeOffset.MaxValue);
        }

        return MapToDto(staff);
    }

    public async Task ResetPasswordAsync(Guid id, ResetMatKhauNhanVienDto input)
    {
        var shop = await GetOwnerShopAsync();
        var staff = await _nhanVienRepository.GetAsync(id);
        if (staff.CuaHangId != shop.Id)
        {
            throw new UserFriendlyException("Bạn không có quyền đặt lại mật khẩu cho nhân viên của gian hàng khác!");
        }

        var user = await _userManager.FindByIdAsync(staff.NguoiDungId.ToString());
        if (user == null)
        {
            throw new UserFriendlyException("Không tìm thấy tài khoản người dùng của nhân viên này!");
        }

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var result = await _userManager.ResetPasswordAsync(user, token, input.MatKhauMoi);
        if (!result.Succeeded)
        {
            var errMsg = string.Join("; ", result.Errors.Select(e => e.Description));
            throw new UserFriendlyException($"Không thể đặt lại mật khẩu: {errMsg}");
        }

        staff.MatKhauMaHoa = _encryptionService.Encrypt(input.MatKhauMoi);
        await _nhanVienRepository.UpdateAsync(staff, autoSave: true);

        await _userManager.ResetAccessFailedCountAsync(user);
        if (staff.DangHoatDong)
        {
            await _userManager.SetLockoutEndDateAsync(user, null);
        }
    }

    public async Task ChangeMyPasswordAsync(TuDoiMatKhauDto input)
    {
        var userId = CurrentUser.GetId();
        var staff = await _nhanVienRepository.FirstOrDefaultAsync(x => x.NguoiDungId == userId && x.DangHoatDong);
        if (staff == null)
        {
            throw new UserFriendlyException("Chỉ tài khoản Nhân viên đang hoạt động mới sử dụng được tính năng này!");
        }

        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
        {
            throw new UserFriendlyException("Không tìm thấy tài khoản người dùng!");
        }

        var result = await _userManager.ChangePasswordAsync(user, input.MatKhauCu, input.MatKhauMoi);
        if (!result.Succeeded)
        {
            var errMsg = string.Join("; ", result.Errors.Select(e => e.Description));
            throw new UserFriendlyException($"Không thể đổi mật khẩu: {errMsg}");
        }

        staff.MatKhauMaHoa = _encryptionService.Encrypt(input.MatKhauMoi);
        await _nhanVienRepository.UpdateAsync(staff, autoSave: true);
    }

    public async Task DeleteAsync(Guid id)
    {
        var shop = await GetOwnerShopAsync();
        var staff = await _nhanVienRepository.GetAsync(id);
        if (staff.CuaHangId != shop.Id)
        {
            throw new UserFriendlyException("Bạn không có quyền xóa nhân viên của gian hàng khác!");
        }

        await _nhanVienRepository.DeleteAsync(staff, autoSave: true);
    }
}
