using testtttt88.DonHangs;
using Volo.Abp.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using testtttt88.CuaHangs;
using testtttt88.Permissions;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Users;

namespace testtttt88.SanPhams;

/// <summary>
/// Application Service quản lý sản phẩm theo chuẩn DDD của công ty
/// </summary>
public class SanPhamAppService : testtttt88AppService, ISanPhamAppService
{
    private readonly IRepository<SanPham, Guid> _sanPhamRepository;
    private readonly IRepository<CuaHang, Guid> _cuaHangRepository;
    private readonly IRepository<NhanVienCuaHang, Guid> _nhanVienRepository;
    private readonly SanPhamManager _sanPhamManager;
    private readonly NhatKyHoatDongShopManager _nhatKyManager;

    public SanPhamAppService(
        IRepository<SanPham, Guid> sanPhamRepository,
        IRepository<CuaHang, Guid> cuaHangRepository,
        IRepository<NhanVienCuaHang, Guid> nhanVienRepository,
        SanPhamManager sanPhamManager,
        NhatKyHoatDongShopManager nhatKyManager)
    {
        _sanPhamRepository = sanPhamRepository;
        _cuaHangRepository = cuaHangRepository;
        _nhanVienRepository = nhanVienRepository;
        _sanPhamManager = sanPhamManager;
        _nhatKyManager = nhatKyManager;
    }

    private async Task<CuaHang?> GetAuthorizedShopAsync()
    {
        var userId = CurrentUser.GetId();
        var ownShop = await _cuaHangRepository.FirstOrDefaultAsync(x => x.ChuSoHuuId == userId);
        if (ownShop != null) return ownShop;

        var staff = await _nhanVienRepository.FirstOrDefaultAsync(x => x.NguoiDungId == userId && x.DangHoatDong);
        if (staff == null) return null;

        return await _cuaHangRepository.FindAsync(staff.CuaHangId);
    }

    private static SanPhamDto MapToDto(SanPham x, string? tenCuaHang = null, string? cuaHangSlug = null)
    {
        return new SanPhamDto
        {
            Id = x.Id,
            CuaHangId = x.CuaHangId,
            TenCuaHang = tenCuaHang,
            CuaHangSlug = cuaHangSlug,
            MaSp = x.MaSp,
            Ten = x.Ten,
            Gia = x.Gia,
            SoLuongTon = x.SoLuongTon,
            DanhMuc = x.DanhMuc,
            DanhMucId = x.DanhMucId,
            HinhAnh = x.HinhAnh,
            MoTa = x.MoTa,
            Gram = x.GetProperty<int?>("Gram"),
            DaiCm = x.GetProperty<int?>("DaiCm"),
            RongCm = x.GetProperty<int?>("RongCm"),
            CaoCm = x.GetProperty<int?>("CaoCm"),

            NgayTao = x.CreationTime,
            IsDeleted = x.IsDeleted
        };
    }

    private async Task<Dictionary<Guid, CuaHang>> GetStoresAsync(IEnumerable<Guid> storeIds)
    {
        var distinctIds = storeIds.Where(x => x != Guid.Empty).Distinct().ToList();
        if (!distinctIds.Any()) return new();
        var stores = await _cuaHangRepository.GetListAsync(x => distinctIds.Contains(x.Id));
        return stores.ToDictionary(x => x.Id, x => x);
    }

    /// <summary>
    /// Lấy thông tin chi tiết một sản phẩm theo Id
    /// </summary>
    public virtual async Task<SanPhamDto> GetAsync(Guid id)
    {
        var sanPham = await _sanPhamRepository.FindAsync(id);
        if (sanPham == null)
        {
            throw new EntityNotFoundException(typeof(SanPham), id);
        }

        string? storeName = null;
        string? storeSlug = null;
        if (sanPham.CuaHangId != Guid.Empty)
        {
            var shop = await _cuaHangRepository.FindAsync(sanPham.CuaHangId);
            storeName = shop?.Ten;
            storeSlug = shop?.Slug;
        }

        return MapToDto(sanPham, storeName, storeSlug);
    }

    private static readonly HashSet<string> AllowedProductSortingFields = new(StringComparer.OrdinalIgnoreCase)
    {
        nameof(SanPham.CreationTime),
        nameof(SanPham.Gia),
        nameof(SanPham.Ten),
        nameof(SanPham.MaSp),
        nameof(SanPham.SoLuongTon),
        nameof(SanPham.DanhMuc),
        "NgayTao"
    };

    private static string SanitizeProductSorting(string? sorting)
    {
        if (string.IsNullOrWhiteSpace(sorting))
        {
            return $"{nameof(SanPham.CreationTime)} desc";
        }

        var parts = sorting.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var field = parts[0];
        var direction = parts.Length > 1 && parts[1].Equals("desc", StringComparison.OrdinalIgnoreCase) ? "desc" : "asc";

        if (AllowedProductSortingFields.Contains(field))
        {
            if (field.Equals("NgayTao", StringComparison.OrdinalIgnoreCase))
            {
                field = nameof(SanPham.CreationTime);
            }
            return $"{field} {direction}";
        }

        return $"{nameof(SanPham.CreationTime)} desc";
    }

    /// <summary>
    /// Lấy danh sách sản phẩm có phân trang và sắp xếp (toàn sàn)
    /// </summary>
    public virtual async Task<PagedResultDto<SanPhamDto>> GetListAsync(PagedAndSortedResultRequestDto input)
    {
        var sorting = SanitizeProductSorting(input.Sorting);
        var isAdmin = CurrentUser.IsInRole("admin");

        if (isAdmin)
        {
            var totalCount = await _sanPhamRepository.GetCountAsync();
            var entities = await _sanPhamRepository.GetPagedListAsync(
                input.SkipCount,
                input.MaxResultCount,
                sorting
            );
            var storeDict = await GetStoresAsync(entities.Select(x => x.CuaHangId));
            var dtos = entities.Select(x => {
                storeDict.TryGetValue(x.CuaHangId, out var shop);
                return MapToDto(x, shop?.Ten, shop?.Slug);
            }).ToList();
            return new PagedResultDto<SanPhamDto>(totalCount, dtos);
        }

        var activeShopIds = (await _cuaHangRepository.GetListAsync(x => x.TrangThai == "HoatDong"))
            .Select(x => x.Id)
            .ToHashSet();
        var allEntities = await _sanPhamRepository.GetListAsync();
        var visibleEntities = allEntities
            .Where(x => x.CuaHangId == Guid.Empty || activeShopIds.Contains(x.CuaHangId))
            .OrderByDescending(x => x.CreationTime)
            .ToList();
        var pagedEntities = visibleEntities.Skip(input.SkipCount).Take(input.MaxResultCount).ToList();
        var visibleStoreDict = await GetStoresAsync(pagedEntities.Select(x => x.CuaHangId));
        var visibleDtos = pagedEntities.Select(x => {
            visibleStoreDict.TryGetValue(x.CuaHangId, out var shop);
            return MapToDto(x, shop?.Ten, shop?.Slug);
        }).ToList();
        return new PagedResultDto<SanPhamDto>(visibleEntities.Count, visibleDtos);
    }

    /// <summary>
    /// Lấy danh sách sản phẩm của một shop cụ thể
    /// </summary>
    public virtual async Task<PagedResultDto<SanPhamDto>> GetListByShopAsync(Guid shopId, PagedAndSortedResultRequestDto input)
    {
        var totalCount = await _sanPhamRepository.CountAsync(x => x.CuaHangId == shopId);
        var query = await _sanPhamRepository.GetQueryableAsync();
        var entities = await AsyncExecuter.ToListAsync(
            query.Where(x => x.CuaHangId == shopId)
                 .OrderByDescending(x => x.CreationTime)
                 .Skip(input.SkipCount)
                 .Take(input.MaxResultCount)
        );

        var shop = await _cuaHangRepository.FindAsync(shopId);
        var dtos = entities.Select(x => MapToDto(x, shop?.Ten, shop?.Slug)).ToList();
        return new PagedResultDto<SanPhamDto>(totalCount, dtos);
    }

    /// <summary>
    /// Lấy danh sách sản phẩm của chính gian hàng của người dùng đăng nhập (Seller Center)
    /// </summary>
    [Authorize]
    public virtual async Task<PagedResultDto<SanPhamDto>> GetMyProductsAsync(PagedAndSortedResultRequestDto input)
    {
        var cuaHang = await GetAuthorizedShopAsync();
        if (cuaHang == null)
        {
            return new PagedResultDto<SanPhamDto>(0, new List<SanPhamDto>());
        }

        return await GetListByShopAsync(cuaHang.Id, input);
    }

    /// <summary>
    /// Lấy toàn bộ danh sách sản phẩm (ẩn sản phẩm của gian hàng bị khóa đối với khách hàng)
    /// </summary>
    public virtual async Task<List<SanPhamDto>> GetAllListAsync()
    {
        var entities = await _sanPhamRepository.GetListAsync();
        var storeDict = await GetStoresAsync(entities.Select(x => x.CuaHangId));
        var isAdmin = CurrentUser.IsInRole("admin");

        return entities
            .Where(x => isAdmin || x.CuaHangId == Guid.Empty || (storeDict.TryGetValue(x.CuaHangId, out var s) && s.TrangThai == "HoatDong"))
            .Select(x => {
                storeDict.TryGetValue(x.CuaHangId, out var shop);
                return MapToDto(x, shop?.Ten, shop?.Slug);
            }).ToList();
    }

    /// <summary>
    /// Lấy toàn bộ sản phẩm (bao gồm sản phẩm bị Admin ẩn/gỡ vi phạm) để Admin kiểm duyệt
    /// </summary>
    [Authorize]
    public virtual async Task<List<SanPhamDto>> GetAdminAllListAsync()
    {
        if (!CurrentUser.IsInRole("admin"))
        {
            throw new UserFriendlyException("Chỉ Quản trị viên sàn (Admin) mới có quyền truy cập danh sách kiểm duyệt!");
        }

        using (DataFilter.Disable<ISoftDelete>())
        {
            var entities = await _sanPhamRepository.GetListAsync();
            var storeDict = await GetStoresAsync(entities.Select(x => x.CuaHangId));

            return entities
                .OrderByDescending(x => x.CreationTime)
                .Select(x => {
                    storeDict.TryGetValue(x.CuaHangId, out var shop);
                    return MapToDto(x, shop?.Ten, shop?.Slug);
                }).ToList();
        }
    }

    /// <summary>
    /// Khôi phục sản phẩm đã bị Admin ẩn/gỡ vi phạm
    /// </summary>
    [Authorize]
    public virtual async Task<SanPhamDto> KhoiPhucSanPhamAsync(Guid id)
    {
        if (!CurrentUser.IsInRole("admin"))
        {
            throw new UserFriendlyException("Chỉ Quản trị viên sàn (Admin) mới có quyền khôi phục sản phẩm!");
        }

        using (DataFilter.Disable<ISoftDelete>())
        {
            var sp = await _sanPhamRepository.FindAsync(id);
            if (sp == null)
            {
                throw new EntityNotFoundException(typeof(SanPham), id);
            }

            sp.IsDeleted = false;
            sp.DeleterId = null;
            sp.DeletionTime = null;
            await _sanPhamRepository.UpdateAsync(sp, autoSave: true);

            string? shopName = null;
            string? shopSlug = null;
            if (sp.CuaHangId != Guid.Empty)
            {
                var shop = await _cuaHangRepository.FindAsync(sp.CuaHangId);
                shopName = shop?.Ten;
                shopSlug = shop?.Slug;
            }
            return MapToDto(sp, shopName, shopSlug);
        }
    }

    /// <summary>
    /// Tạo mới một sản phẩm vào kho
    /// </summary>
    [Authorize]
    public virtual async Task<SanPhamDto> CreateAsync(CreateUpdateSanPhamDto input)
    {
        if (CurrentUser.IsInRole("admin"))
        {
            throw new UserFriendlyException("Tài khoản Quản trị viên sàn (Admin) không được phép đăng bán sản phẩm! Sản phẩm chỉ có thể được tạo bởi Chủ gian hàng đã được phê duyệt.");
        }

        // Xác định shop của sản phẩm: cho phép Owner hoặc Staff đang hoạt động
        var myShop = await GetAuthorizedShopAsync();
        if (myShop == null || myShop.TrangThai != "HoatDong")
        {
            throw new UserFriendlyException("Bạn phải thuộc một gian hàng đang hoạt động để đăng bán sản phẩm!");
        }
        Guid targetShopId = myShop.Id;

        var createdSanPham = await _sanPhamManager.CreateAsync(
            maSp: input.MaSp,
            ten: input.Ten,
            gia: input.Gia,
            soLuongTon: input.SoLuongTon,
            danhMuc: input.DanhMuc,
            hinhAnh: input.HinhAnh,
            moTa: input.MoTa,
            cuaHangId: targetShopId,
            danhMucId: input.DanhMucId
        );

        if (input.Gram.HasValue || input.DaiCm.HasValue || input.RongCm.HasValue || input.CaoCm.HasValue)
        {
            BangCuoc.Package(createdSanPham, input.Gram ?? 0, input.DaiCm ?? 0, input.RongCm ?? 0, input.CaoCm ?? 0);
            await _sanPhamRepository.UpdateAsync(createdSanPham);
        }

        string? shopName = null;
        string? shopSlug = null;
        if (targetShopId != Guid.Empty)
        {
            var shop = await _cuaHangRepository.FindAsync(targetShopId);
            shopName = shop?.Ten;
            shopSlug = shop?.Slug;

            await _nhatKyManager.GhiNhanAsync(
                targetShopId,
                NhatKyHoatDongShop.DoiTuongSanPham,
                "ThemSanPham",
                $"Thêm sản phẩm: {createdSanPham.Ten}",
                $"Đăng mới sản phẩm [{createdSanPham.MaSp}] '{createdSanPham.Ten}' — Giá {createdSanPham.Gia:N0}đ, tồn kho {createdSanPham.SoLuongTon}.",
                maDoiTuong: createdSanPham.MaSp
            );
        }

        return MapToDto(createdSanPham, shopName, shopSlug);
    }

    private async Task KiemTraQuyenSoHuuSanPhamAsync(Guid sanPhamId, bool batBuocChuShop = false)
    {
        if (CurrentUser.IsInRole("admin")) return;

        var sp = await _sanPhamRepository.GetAsync(sanPhamId);
        var userId = CurrentUser.GetId();
        var ownShop = await _cuaHangRepository.FirstOrDefaultAsync(x => x.ChuSoHuuId == userId);
        if (ownShop != null && sp.CuaHangId == ownShop.Id) return;

        if (!batBuocChuShop)
        {
            var isStaff = await _nhanVienRepository.AnyAsync(x => x.CuaHangId == sp.CuaHangId && x.NguoiDungId == userId && x.DangHoatDong);
            if (isStaff) return;
        }

        throw new UserFriendlyException(batBuocChuShop
            ? "Chỉ Chủ gian hàng (Owner) mới có quyền xóa sản phẩm!"
            : "Bạn không có quyền chỉnh sửa sản phẩm của gian hàng khác!");
    }

    /// <summary>
    /// Cập nhật thông tin sản phẩm
    /// </summary>
    [Authorize]
    public virtual async Task<SanPhamDto> UpdateAsync(Guid id, CreateUpdateSanPhamDto input)
    {
        if (CurrentUser.IsInRole("admin"))
        {
            throw new UserFriendlyException("Quản trị viên sàn (Admin) không được phép chỉnh sửa thông tin sản phẩm của gian hàng!");
        }

        await KiemTraQuyenSoHuuSanPhamAsync(id);

        var updatedSanPham = await _sanPhamManager.UpdateAsync(
            id: id,
            maSp: input.MaSp,
            ten: input.Ten,
            gia: input.Gia,
            soLuongTon: input.SoLuongTon,
            danhMuc: input.DanhMuc,
            hinhAnh: input.HinhAnh,
            moTa: input.MoTa,
            danhMucId: input.DanhMucId
        );

        if (input.Gram.HasValue || input.DaiCm.HasValue || input.RongCm.HasValue || input.CaoCm.HasValue)
        {
            BangCuoc.Package(updatedSanPham, input.Gram ?? 0, input.DaiCm ?? 0, input.RongCm ?? 0, input.CaoCm ?? 0);
            await _sanPhamRepository.UpdateAsync(updatedSanPham);
        }

        string? shopName = null;
        string? shopSlug = null;
        if (updatedSanPham.CuaHangId != Guid.Empty)
        {
            var shop = await _cuaHangRepository.FindAsync(updatedSanPham.CuaHangId);
            shopName = shop?.Ten;
            shopSlug = shop?.Slug;

            await _nhatKyManager.GhiNhanAsync(
                updatedSanPham.CuaHangId,
                NhatKyHoatDongShop.DoiTuongSanPham,
                "SuaSanPham",
                $"Cập nhật sản phẩm: {updatedSanPham.Ten}",
                $"Chỉnh sửa [{updatedSanPham.MaSp}] '{updatedSanPham.Ten}' — Giá {updatedSanPham.Gia:N0}đ, tồn kho {updatedSanPham.SoLuongTon}.",
                maDoiTuong: updatedSanPham.MaSp
            );
        }

        return MapToDto(updatedSanPham, shopName, shopSlug);
    }

    /// <summary>
    /// Cập nhật nhanh số lượng tồn kho cho Chủ gian hàng / Admin
    /// </summary>
    [Authorize]
    public virtual async Task<SanPhamDto> CapNhatTonKhoNhanhAsync(Guid id, int soLuongTon)
    {
        if (soLuongTon < 0)
        {
            throw new UserFriendlyException("Số lượng tồn kho không được nhỏ hơn 0!");
        }

        await KiemTraQuyenSoHuuSanPhamAsync(id);
        var sp = await _sanPhamRepository.GetAsync(id);
        sp.SoLuongTon = soLuongTon;
        await _sanPhamRepository.UpdateAsync(sp, autoSave: true);

        string? shopName = null;
        string? shopSlug = null;
        if (sp.CuaHangId != Guid.Empty)
        {
            var shop = await _cuaHangRepository.FindAsync(sp.CuaHangId);
            shopName = shop?.Ten;
            shopSlug = shop?.Slug;

            await _nhatKyManager.GhiNhanAsync(
                sp.CuaHangId,
                NhatKyHoatDongShop.DoiTuongSanPham,
                "CapNhatTonKho",
                $"Cập nhật tồn kho: {sp.Ten}",
                $"Điều chỉnh tồn kho [{sp.MaSp}] thành {sp.SoLuongTon} sản phẩm.",
                maDoiTuong: sp.MaSp
            );
        }

        return MapToDto(sp, shopName, shopSlug);
    }

    /// <summary>
    /// Xóa sản phẩm khỏi kho (kích hoạt Soft Delete của FullAuditedAggregateRoot)
    /// </summary>
    [Authorize]
    public virtual async Task DeleteAsync(Guid id)
    {
        await KiemTraQuyenSoHuuSanPhamAsync(id, batBuocChuShop: true);
        var sp = await _sanPhamRepository.FindAsync(id);
        await _sanPhamRepository.DeleteAsync(id);
        if (sp != null && sp.CuaHangId != Guid.Empty)
        {
            await _nhatKyManager.GhiNhanAsync(
                sp.CuaHangId,
                NhatKyHoatDongShop.DoiTuongSanPham,
                "XoaSanPham",
                $"Xóa sản phẩm: {sp.Ten}",
                $"Đã xóa sản phẩm [{sp.MaSp}] '{sp.Ten}' khỏi gian hàng.",
                maDoiTuong: sp.MaSp
            );
        }
    }
}
