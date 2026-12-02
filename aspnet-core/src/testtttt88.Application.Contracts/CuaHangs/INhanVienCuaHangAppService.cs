using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace testtttt88.CuaHangs;

public interface INhanVienCuaHangAppService : IApplicationService
{
    Task<List<NhanVienCuaHangDto>> GetMyStaffListAsync();
    Task<NhanVienCuaHangDto> CreateAsync(TaoNhanVienCuaHangDto input);
    Task<NhanVienCuaHangDto> ToggleStatusAsync(Guid id);
    Task ResetPasswordAsync(Guid id, ResetMatKhauNhanVienDto input);
    Task ChangeMyPasswordAsync(TuDoiMatKhauDto input);
    Task DeleteAsync(Guid id);
    Task<List<NhatKyHoatDongShopDto>> GetNhatKyHoatDongShopAsync(LocNhatKyShopInputDto input);
    Task<List<ThongKeNhanVienDto>> GetThongKeHieuSuatNhanVienAsync();
}
