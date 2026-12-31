using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using testtttt88.Permissions;
using testtttt88.ViCuaHangs;
using testtttt88.ViKDpays;
using Volo.Abp;
using Volo.Abp.Data;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Users;

namespace testtttt88.CuaHangs;

public class CuaHangAppService : testtttt88AppService, ICuaHangAppService
{
    private readonly IRepository<CuaHang, Guid> _cuaHangRepository;
    private readonly IRepository<NhanVienCuaHang, Guid> _nhanVienRepository;
    private readonly IRepository<ViCuaHang, Guid> _viCuaHangRepository;
    private readonly CuaHangManager _cuaHangManager;
    private readonly ViKDpayManager _viKDpayManager;

    public CuaHangAppService(
        IRepository<CuaHang, Guid> cuaHangRepository,
        IRepository<NhanVienCuaHang, Guid> nhanVienRepository,
        IRepository<ViCuaHang, Guid> viCuaHangRepository,
        CuaHangManager cuaHangManager,
        ViKDpayManager viKDpayManager)
    {
        _cuaHangRepository = cuaHangRepository;
        _nhanVienRepository = nhanVienRepository;
        _viCuaHangRepository = viCuaHangRepository;
        _cuaHangManager = cuaHangManager;
        _viKDpayManager = viKDpayManager;
    }

    private static CuaHangDto MapToDto(CuaHang x)
    {
        return new CuaHangDto
        {
            Id = x.Id,
            Ten = x.Ten,
            Slug = x.Slug,
            ChuSoHuuId = x.ChuSoHuuId,
            DiaChiNhanHoan = x.GetProperty<string>("KdeReturnAddress"),
            SoDienThoai = x.SoDienThoai,
            Email = x.Email,
            DiaChi = x.DiaChi,
            Logo = x.Logo,
            Banner = x.Banner,
            MoTa = x.MoTa,
            TrangThai = x.TrangThai,
            PhanTramHoaHong = x.PhanTramHoaHong,
            SoTaiKhoanNganHang = x.SoTaiKhoanNganHang,
            TenNganHang = x.TenNganHang,
            TenChuTaiKhoan = x.TenChuTaiKhoan
        };
    }

    private static CuaHangDto MapPublicDto(CuaHang x)
    {
        return new CuaHangDto
        {
            Id = x.Id,
            Ten = x.Ten,
            Slug = x.Slug,
            DiaChi = x.DiaChi,
            Logo = x.Logo,
            Banner = x.Banner,
            MoTa = x.MoTa,
            TrangThai = x.TrangThai,
            PhanTramHoaHong = x.PhanTramHoaHong
        };
    }

    public virtual async Task<CuaHangDto> GetAsync(Guid id)
    {
        var cuaHang = await _cuaHangRepository.GetAsync(id);
        var isOwnerOrAdmin = CurrentUser.IsInRole("admin") || (CurrentUser.Id.HasValue && cuaHang.ChuSoHuuId == CurrentUser.Id.Value);
        return isOwnerOrAdmin ? MapToDto(cuaHang) : MapPublicDto(cuaHang);
    }

    public virtual async Task<CuaHangDto?> GetMyStoreAsync()
    {
        if (CurrentUser.Id == null)
        {
            return null;
        }

        var userId = CurrentUser.GetId();
        var cuaHang = await _cuaHangRepository.FirstOrDefaultAsync(x => x.ChuSoHuuId == userId);
        if (cuaHang != null)
        {
            var dto = MapToDto(cuaHang);
            dto.VaiTroTrongShop = "Owner";
            return dto;
        }

        var staff = await _nhanVienRepository.FirstOrDefaultAsync(x => x.NguoiDungId == userId && x.DangHoatDong);
        if (staff == null)
        {
            return null;
        }

        var staffShop = await _cuaHangRepository.FindAsync(staff.CuaHangId);
        if (staffShop == null)
        {
            return null;
        }

        var staffDto = MapPublicDto(staffShop);
        staffDto.VaiTroTrongShop = "Staff";
        return staffDto;
    }

    public virtual async Task<CuaHangDto> GetBySlugAsync(string slug)
    {
        var slugChuanHoa = slug.Trim().ToLowerInvariant();
        var cuaHang = await _cuaHangRepository.FirstOrDefaultAsync(x => x.Slug == slugChuanHoa);
        if (cuaHang == null)
        {
            throw new UserFriendlyException($"Không tìm thấy gian hàng với đường dẫn '{slug}'");
        }

        var isOwnerOrAdmin = CurrentUser.IsInRole("admin") || (CurrentUser.Id.HasValue && cuaHang.ChuSoHuuId == CurrentUser.Id.Value);
        return isOwnerOrAdmin ? MapToDto(cuaHang) : MapPublicDto(cuaHang);
    }

    [Authorize]
    public virtual async Task<CuaHangDto> DangKyAsync(DangKyCuaHangDto input)
    {
        if (CurrentUser.IsInRole("admin"))
        {
            throw new UserFriendlyException("Tài khoản Quản trị viên sàn (Admin) không được phép mở gian hàng! Vui lòng tạo tài khoản Người Dùng riêng để đăng ký Shop.");
        }

        if (CurrentUser.IsInRole("ShopStaff") || CurrentUser.IsInRole("CarrierLead") || CurrentUser.IsInRole("CarrierShipper"))
        {
            throw new UserFriendlyException("Tài khoản nội bộ (Nhân viên Shop / ĐVVC) không được phép đăng ký mở gian hàng riêng!");
        }

        var userId = CurrentUser.GetId();
        var cuaHang = await _cuaHangManager.DangKyCuaHangAsync(
            ten: input.Ten,
            slug: input.Slug,
            chuSoHuuId: userId,
            soDienThoai: input.SoDienThoai,
            email: input.Email,
            diaChi: input.DiaChi,
            logo: input.Logo,
            banner: input.Banner,
            moTa: input.MoTa
        );

        cuaHang.SetReturnAddress(input.DiaChiNhanHoan);

        // Khởi tạo ví cho gian hàng nếu chưa có & liên thông 1:1 với Ví KDpay
        var kdpay = await _viKDpayManager.GetWalletOrNullAsync(userId);
        if (kdpay == null || !kdpay.DaKichHoat)
        {
            // Trường hợp (d): Chưa có Ví KDpay khi mở Gian hàng -> Tự động kích hoạt & liên kết Ví KDpay
            kdpay = await _viKDpayManager.KichHoatViAsync(
                userId,
                input.SoDienThoai,
                null,
                tuDongTuShop: true
            );
        }

        var existingWallet = await _viCuaHangRepository.FirstOrDefaultAsync(x => x.CuaHangId == cuaHang.Id);
        if (existingWallet == null)
        {
            var viMoi = new ViCuaHang(GuidGenerator.Create(), cuaHang.Id);
            await _viCuaHangRepository.InsertAsync(viMoi);
        }

        return MapToDto(cuaHang);
    }

    [Authorize]
    public virtual async Task<CuaHangDto> CapNhatThongTinAsync(Guid id, DangKyCuaHangDto input)
    {
        var cuaHang = await _cuaHangRepository.GetAsync(id);
        var userId = CurrentUser.GetId();

        // Chỉ chủ shop hoặc Admin mới được cập nhật
        if (cuaHang.ChuSoHuuId != userId && !CurrentUser.IsInRole("admin"))
        {
            throw new UserFriendlyException("Bạn không có quyền chỉnh sửa thông tin gian hàng này!");
        }

        cuaHang.SetTen(input.Ten);
        cuaHang.SoDienThoai = input.SoDienThoai;
        cuaHang.Email = input.Email;
        cuaHang.DiaChi = input.DiaChi;
        if (input.DiaChiNhanHoan != null) cuaHang.SetReturnAddress(input.DiaChiNhanHoan);
        cuaHang.Logo = input.Logo;
        cuaHang.Banner = input.Banner;
        cuaHang.MoTa = input.MoTa;

        await _cuaHangRepository.UpdateAsync(cuaHang);
        return MapToDto(cuaHang);
    }

    [Authorize]
    public virtual async Task<CuaHangDto> CapNhatNganHangAsync(CapNhatNganHangCuaHangDto input)
    {
        var userId = CurrentUser.GetId();
        var cuaHang = await _cuaHangRepository.FirstOrDefaultAsync(x => x.ChuSoHuuId == userId);
        if (cuaHang == null)
        {
            throw new UserFriendlyException("Bạn chưa đăng ký gian hàng!");
        }

        cuaHang.CapNhatNganHang(input.SoTaiKhoanNganHang, input.TenNganHang, input.TenChuTaiKhoan);
        await _cuaHangRepository.UpdateAsync(cuaHang);
        return MapToDto(cuaHang);
    }

    [AllowAnonymous]
    public virtual async Task<PagedResultDto<CuaHangDto>> GetListAsync(PagedAndSortedResultRequestDto input)
    {
        var totalCount = await _cuaHangRepository.GetCountAsync();
        var query = await _cuaHangRepository.GetPagedListAsync(
            input.SkipCount,
            input.MaxResultCount,
            $"{nameof(CuaHang.CreationTime)} desc"
        );

        return new PagedResultDto<CuaHangDto>(totalCount, query.Select(MapToDto).ToList());
    }

    [Authorize(testtttt88Permissions.CuaHangs.Approve)]
    public virtual async Task<CuaHangDto> DuyetShopAsync(Guid id)
    {
        var cuaHang = await _cuaHangManager.DuyetGianHangAsync(id);
        return MapToDto(cuaHang);
    }

    [Authorize(testtttt88Permissions.CuaHangs.Manage)]
    public virtual async Task<CuaHangDto> KhoaShopAsync(Guid id)
    {
        var cuaHang = await _cuaHangManager.KhoaGianHangAsync(id);
        return MapToDto(cuaHang);
    }

    [Authorize(testtttt88Permissions.CuaHangs.Manage)]
    public virtual async Task<CuaHangDto> MoKhoaShopAsync(Guid id)
    {
        var cuaHang = await _cuaHangManager.MoKhoaGianHangAsync(id);
        return MapToDto(cuaHang);
    }

    [Authorize(testtttt88Permissions.CuaHangs.Manage)]
    public virtual async Task<CuaHangDto> CapNhatHoaHongAsync(Guid id, decimal phanTramHoaHong)
    {
        if (phanTramHoaHong < 0 || phanTramHoaHong > 50)
        {
            throw new UserFriendlyException("Phần trăm hoa hồng sàn phải nằm trong khoảng từ 0% đến 50%!");
        }

        var cuaHang = await _cuaHangRepository.GetAsync(id);
        cuaHang.PhanTramHoaHong = Math.Round(phanTramHoaHong, 2);
        await _cuaHangRepository.UpdateAsync(cuaHang, autoSave: true);
        return MapToDto(cuaHang);
    }
}

