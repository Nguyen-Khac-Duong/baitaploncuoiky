using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using testtttt88.CuaHangs;
using Volo.Abp;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Users;

namespace testtttt88.Vouchers;

public class VoucherAppService : testtttt88AppService, IVoucherAppService
{
    private readonly IRepository<Voucher, Guid> _voucherRepository;
    private readonly IRepository<CuaHang, Guid> _cuaHangRepository;
    private readonly IRepository<NhanVienCuaHang, Guid> _nhanVienRepository;
    private readonly VoucherManager _voucherManager;
    private readonly NhatKyHoatDongShopManager _nhatKyManager;

    public VoucherAppService(
        IRepository<Voucher, Guid> voucherRepository,
        IRepository<CuaHang, Guid> cuaHangRepository,
        IRepository<NhanVienCuaHang, Guid> nhanVienRepository,
        VoucherManager voucherManager,
        NhatKyHoatDongShopManager nhatKyManager)
    {
        _voucherRepository = voucherRepository;
        _cuaHangRepository = cuaHangRepository;
        _nhanVienRepository = nhanVienRepository;
        _voucherManager = voucherManager;
        _nhatKyManager = nhatKyManager;
    }

    private async Task<CuaHang?> GetAuthorizedShopForCurrentUserAsync()
    {
        if (!CurrentUser.Id.HasValue) return null;
        var userId = CurrentUser.GetId();
        var ownShop = await _cuaHangRepository.FirstOrDefaultAsync(x => x.ChuSoHuuId == userId);
        if (ownShop != null) return ownShop;

        var staff = await _nhanVienRepository.FirstOrDefaultAsync(x => x.NguoiDungId == userId && x.DangHoatDong);
        if (staff == null) return null;

        return await _cuaHangRepository.FindAsync(staff.CuaHangId);
    }

    private static VoucherDto MapToDto(Voucher x, string? tenCuaHang = null, bool internalView = false)
    {
        return new VoucherDto
        {
            Id = x.Id,
            CreationTime = x.CreationTime,
            CreatorId = x.CreatorId,
            LastModificationTime = x.LastModificationTime,
            LastModifierId = x.LastModifierId,
            MaVoucher = x.MaVoucher,
            TieuDe = x.TieuDe,
            MoTa = x.MoTa,
            LoaiGiamGia = x.LoaiGiamGia,
            GiaTriGiam = x.GiaTriGiam,
            GiaTriDonToiThieu = x.GiaTriDonToiThieu,
            GiamToiDa = x.GiamToiDa,
            SoLuong = x.SoLuong,
            SoLuongDaDung = x.SoLuongDaDung,
            NganSach = internalView ? x.Budget() : 0, DaGiu = internalView ? x.Reserved() : 0, DaChi = internalView ? x.Spent() : 0, TyLeExpress = x.CarrierPercent(),
            NgayBatDau = x.NgayBatDau,
            NgayKetThuc = x.NgayKetThuc,
            CuaHangId = x.CuaHangId,
            TenCuaHang = tenCuaHang ?? (!x.CuaHangId.HasValue ? "Sàn Thương Mại" : null),
            KichHoat = x.KichHoat
        };
    }

    /// <summary>
    /// Kiểm tra tính hợp lệ và số tiền giảm giá của mã voucher
    /// </summary>
    public async Task<KetQuaKiemTraVoucherDto> KiemTraVoucherAsync(KiemTraVoucherInputDto input)
    {
        var (hopLe, soTienGiam, thongBao, voucher) = await _voucherManager.KiemTraVaTinhGiamGiaAsync(
            input.MaVoucher,
            input.TongTienHang,
            input.CuaHangId
        );

        decimal tongSauGiam = Math.Max(0, input.TongTienHang - soTienGiam);
        string? tenShop = null;
        if (voucher?.CuaHangId.HasValue == true)
        {
            var shop = await _cuaHangRepository.FindAsync(voucher.CuaHangId.Value);
            tenShop = shop?.Ten;
        }

        return new KetQuaKiemTraVoucherDto
        {
            HopLe = hopLe,
            SoTienGiam = soTienGiam,
            TongTienSauGiam = tongSauGiam,
            ThongBao = thongBao,
            LaVoucherSan = voucher != null ? !voucher.CuaHangId.HasValue : true,
            CuaHangId = voucher?.CuaHangId,
            Voucher = voucher != null ? MapToDto(voucher, tenShop) : null
        };
    }

    /// <summary>
    /// Lấy danh sách Voucher của toàn Sàn (Platform Vouchers) do Quản trị viên phát hành
    /// </summary>
    public async Task<List<VoucherDto>> GetDanhSachVoucherSanAsync()
    {
        var query = await _voucherRepository.GetQueryableAsync();
        var list = query
            .Where(x => !x.CuaHangId.HasValue)
            .OrderByDescending(x => x.CreationTime)
            .ToList();
        return list.Select(x => MapToDto(x, "Sàn Thương Mại")).ToList();
    }

    /// <summary>
    /// Lấy danh sách Voucher khả dụng của một Gian hàng cụ thể (Shop Vouchers)
    /// </summary>
    public async Task<List<VoucherDto>> GetDanhSachVoucherShopAsync(Guid cuaHangId)
    {
        var now = DateTime.UtcNow;
        var query = await _voucherRepository.GetQueryableAsync();
        var list = query
            .Where(x => x.CuaHangId == cuaHangId && x.KichHoat && x.NgayBatDau <= now && x.NgayKetThuc >= now && x.SoLuongDaDung < x.SoLuong)
            .OrderBy(x => x.GiaTriDonToiThieu)
            .ToList();

        var shop = await _cuaHangRepository.FindAsync(cuaHangId);
        return list.Select(x => MapToDto(x, shop?.Ten)).ToList();
    }

    /// <summary>
    /// Lấy danh sách các voucher đang khả dụng cho đơn hàng để khách bấm chọn nhanh
    /// </summary>
    public async Task<List<VoucherDto>> GetDanhSachVoucherKhaDungAsync(decimal? tongTienHang = null, Guid? cuaHangId = null)
    {
        var now = DateTime.UtcNow;
        var query = await _voucherRepository.GetQueryableAsync();

        var vouchers = query
            .Where(x => x.KichHoat && x.NgayBatDau <= now && x.NgayKetThuc >= now && x.SoLuongDaDung < x.SoLuong)
            .Where(x => !x.CuaHangId.HasValue || (cuaHangId.HasValue && x.CuaHangId == cuaHangId.Value))
            .OrderBy(x => x.GiaTriDonToiThieu)
            .ToList();

        if (tongTienHang.HasValue)
        {
            // Sắp xếp đưa những voucher đủ điều kiện đơn tối thiểu lên đầu
            vouchers = vouchers
                .OrderByDescending(x => tongTienHang.Value >= x.GiaTriDonToiThieu)
                .ThenBy(x => x.GiaTriDonToiThieu)
                .ToList();
        }

        return vouchers.Select(x => MapToDto(x)).ToList();
    }

    /// <summary>
    /// Lấy danh sách toàn bộ voucher (Admin / Seller)
    /// </summary>
    [Authorize]
    public async Task<List<VoucherDto>> GetDanhSachAsync(Guid? cuaHangId = null)
    {
        var query = await _voucherRepository.GetQueryableAsync();
        if (!CurrentUser.IsInRole("admin"))
        {
            var myShop = await GetAuthorizedShopForCurrentUserAsync();
            if (myShop == null)
            {
                return new List<VoucherDto>();
            }
            query = query.Where(x => x.CuaHangId == myShop.Id);
        }
        else if (cuaHangId.HasValue)
        {
            query = query.Where(x => x.CuaHangId == cuaHangId.Value);
        }

        var list = await AsyncExecuter.ToListAsync(query.OrderByDescending(x => x.CreationTime));
        var shopIds = list.Where(x => x.CuaHangId.HasValue).Select(x => x.CuaHangId!.Value).Distinct().ToList();
        var shops = await _cuaHangRepository.GetListAsync(x => shopIds.Contains(x.Id));
        var shopDict = shops.ToDictionary(x => x.Id, x => x.Ten);

        return list.Select(x => MapToDto(x, x.CuaHangId.HasValue && shopDict.TryGetValue(x.CuaHangId.Value, out var name) ? name : (!x.CuaHangId.HasValue ? "Sàn Thương Mại" : null), true)).ToList();
    }

    /// <summary>
    /// Lấy danh sách Voucher của chính gian hàng mình (Seller)
    /// </summary>
    [Authorize]
    public async Task<List<VoucherDto>> GetMyStoreVouchersAsync()
    {
        var shop = await GetAuthorizedShopForCurrentUserAsync();
        if (shop == null) return new List<VoucherDto>();

        var query = await _voucherRepository.GetQueryableAsync();
        var list = await AsyncExecuter.ToListAsync(
            query.Where(x => x.CuaHangId == shop.Id).OrderByDescending(x => x.CreationTime));
        return list.Select(x => MapToDto(x, shop.Ten, true)).ToList();
    }

    /// <summary>
    /// Tạo mới Voucher (Admin tạo voucher Sàn hoặc Chủ shop tạo voucher Shop)
    /// </summary>
    [Authorize]
    public async Task<VoucherDto> CreateAsync(TaoCapNhatVoucherDto input)
    {
        var isAdmin = CurrentUser.IsInRole("admin");
        Guid? shopId = null;
        CuaHang? shop = null;

        if (isAdmin)
        {
            shopId = input.CuaHangId;
            if (shopId.HasValue)
            {
                shop = await _cuaHangRepository.FindAsync(shopId.Value);
            }
        }
        else
        {
            var myShop = await GetAuthorizedShopForCurrentUserAsync();
            if (myShop == null)
            {
                throw new UserFriendlyException("Chỉ Quản trị viên sàn, Chủ gian hàng hoặc Nhân viên Shop mới có quyền tạo Voucher!");
            }
            // Người dùng là Seller -> bắt buộc gán vào Shop của chính họ (chặn tạo voucher sàn hoặc tạo hộ shop khác)
            shopId = myShop.Id;
            shop = myShop;
        }

        var normalizedCode = input.MaVoucher.Trim().ToUpperInvariant();

        // Nếu là Voucher của Shop, tự động gắn prefix mã của shop nếu chưa có (Ví dụ: KD_FREESHIP)
        if (shop != null)
        {
            string shopPrefix = "SHOP";
            if (!string.IsNullOrWhiteSpace(shop.Slug))
            {
                var cleanSlug = shop.Slug.Replace("-", "").ToUpperInvariant();
                shopPrefix = cleanSlug.Length > 6 ? cleanSlug.Substring(0, 6) : cleanSlug;
            }
            else if (!string.IsNullOrWhiteSpace(shop.Ten))
            {
                var words = shop.Ten.Trim().Split(new[] { ' ', '-', '_' }, StringSplitOptions.RemoveEmptyEntries);
                shopPrefix = words.Length > 1
                    ? string.Concat(words.Select(w => char.ToUpperInvariant(w[0])))
                    : (shop.Ten.Length > 6 ? shop.Ten.Substring(0, 6).ToUpperInvariant() : shop.Ten.ToUpperInvariant());
            }

            if (!normalizedCode.StartsWith(shopPrefix + "_") && !normalizedCode.StartsWith(shopPrefix))
            {
                normalizedCode = $"{shopPrefix}_{normalizedCode}";
            }
        }

        var existing = await _voucherRepository.FirstOrDefaultAsync(x => x.MaVoucher == normalizedCode);
        if (existing != null)
        {
            throw new UserFriendlyException($"Mã voucher '{normalizedCode}' đã tồn tại trên hệ thống! Vui lòng chọn một mã khác (Ví dụ: {normalizedCode}2).");
        }

        var voucher = new Voucher(
            GuidGenerator.Create(),
            normalizedCode,
            input.TieuDe,
            input.LoaiGiamGia,
            input.GiaTriGiam,
            input.GiaTriDonToiThieu,
            input.GiamToiDa,
            input.SoLuong,
            input.NgayBatDau,
            input.NgayKetThuc,
            shopId,
            input.MoTa
        );

        voucher.ConfigureFunding(input.NganSach, input.TyLeExpress);
        await _voucherRepository.InsertAsync(voucher);
        if (voucher.CuaHangId.HasValue)
        {
            await _nhatKyManager.GhiNhanAsync(
                voucher.CuaHangId.Value,
                NhatKyHoatDongShop.DoiTuongVoucher,
                "TaoVoucher",
                $"Tạo Voucher: {voucher.MaVoucher}",
                $"Tạo mã khuyến mãi [{voucher.MaVoucher}] '{voucher.TieuDe}' (Số lượng: {voucher.SoLuong}).",
                maDoiTuong: voucher.MaVoucher
            );
        }
        return MapToDto(voucher, shop?.Ten);
    }

    private async Task KiemTraQuyenSoHuuVoucherAsync(Voucher voucher)
    {
        if (CurrentUser.IsInRole("admin")) return;

        var myShop = await GetAuthorizedShopForCurrentUserAsync();
        if (myShop == null || !voucher.CuaHangId.HasValue || voucher.CuaHangId.Value != myShop.Id)
        {
            throw new UserFriendlyException("Bạn không có quyền chỉnh sửa hoặc xóa Voucher này!");
        }
    }

    [Authorize]
    public async Task<VoucherDto> UpdateAsync(Guid id, TaoCapNhatVoucherDto input)
    {
        var voucher = await _voucherRepository.FindAsync(id);
        if (voucher == null)
        {
            throw new EntityNotFoundException(typeof(Voucher), id);
        }

        await KiemTraQuyenSoHuuVoucherAsync(voucher);

        voucher.TieuDe = input.TieuDe;
        voucher.MoTa = input.MoTa;
        voucher.LoaiGiamGia = input.LoaiGiamGia;
        voucher.GiaTriGiam = input.GiaTriGiam;
        voucher.GiaTriDonToiThieu = input.GiaTriDonToiThieu;
        voucher.GiamToiDa = input.GiamToiDa;
        voucher.SoLuong = input.SoLuong;
        voucher.NgayBatDau = input.NgayBatDau;
        voucher.NgayKetThuc = input.NgayKetThuc;
        voucher.KichHoat = input.KichHoat;
        voucher.ConfigureFunding(input.NganSach, input.TyLeExpress);

        await _voucherRepository.UpdateAsync(voucher);
        if (voucher.CuaHangId.HasValue)
        {
            await _nhatKyManager.GhiNhanAsync(
                voucher.CuaHangId.Value,
                NhatKyHoatDongShop.DoiTuongVoucher,
                "SuaVoucher",
                $"Cập nhật Voucher: {voucher.MaVoucher}",
                $"Cập nhật mã [{voucher.MaVoucher}] '{voucher.TieuDe}' (Số lượng: {voucher.SoLuong}, Kích hoạt: {(voucher.KichHoat ? "Bật" : "Tắt")}).",
                maDoiTuong: voucher.MaVoucher
            );
        }
        return MapToDto(voucher);
    }

    [Authorize]
    public async Task<VoucherDto> DoiTrangThaiKichHoatAsync(Guid id)
    {
        var voucher = await _voucherRepository.FindAsync(id);
        if (voucher == null)
        {
            throw new EntityNotFoundException(typeof(Voucher), id);
        }

        await KiemTraQuyenSoHuuVoucherAsync(voucher);

        voucher.KichHoat = !voucher.KichHoat;
        await _voucherRepository.UpdateAsync(voucher);
        if (voucher.CuaHangId.HasValue)
        {
            await _nhatKyManager.GhiNhanAsync(
                voucher.CuaHangId.Value,
                NhatKyHoatDongShop.DoiTuongVoucher,
                "SuaVoucher",
                $"{(voucher.KichHoat ? "Bật" : "Tắt")} Voucher: {voucher.MaVoucher}",
                $"Đã chuyển trạng thái mã [{voucher.MaVoucher}] sang {(voucher.KichHoat ? "Đang hoạt động" : "Tạm tắt")}.",
                maDoiTuong: voucher.MaVoucher
            );
        }
        return MapToDto(voucher);
    }

    [Authorize]
    public async Task DeleteAsync(Guid id)
    {
        var voucher = await _voucherRepository.FindAsync(id);
        if (voucher == null)
        {
            throw new EntityNotFoundException(typeof(Voucher), id);
        }

        await KiemTraQuyenSoHuuVoucherAsync(voucher);
        if (voucher.Reserved() > 0 || voucher.Spent() > 0)
            throw new UserFriendlyException("Voucher đã phát sinh ngân sách. Hãy tắt mã để giữ lịch sử.");
        await _voucherRepository.DeleteAsync(id);
        if (voucher.CuaHangId.HasValue)
        {
            await _nhatKyManager.GhiNhanAsync(
                voucher.CuaHangId.Value,
                NhatKyHoatDongShop.DoiTuongVoucher,
                "XoaVoucher",
                $"Xóa Voucher: {voucher.MaVoucher}",
                $"Đã xóa mã khuyến mãi [{voucher.MaVoucher}] '{voucher.TieuDe}'.",
                maDoiTuong: voucher.MaVoucher
            );
        }
    }
}
