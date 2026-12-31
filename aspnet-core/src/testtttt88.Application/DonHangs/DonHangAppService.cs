using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using testtttt88.CuaHangs;
using testtttt88.Permissions;
using testtttt88.SanPhams;
using testtttt88.ThongBaos;
using testtttt88.ViCuaHangs;
using testtttt88.ViKDpays;
using testtttt88.Vouchers;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Data;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Users;

namespace testtttt88.DonHangs;

/// <summary>
/// Application Service quản lý Đơn Hàng theo chuẩn DDD của công ty
/// Hỗ trợ Multi-vendor Split Order và Escrow Wallet
/// </summary>
public partial class DonHangAppService : testtttt88AppService, IDonHangAppService
{
    private readonly IRepository<DonHang, Guid> _donHangRepository;
    private readonly IRepository<DonHangTong, Guid> _donHangTongRepository;
    private readonly IRepository<SanPham, Guid> _sanPhamRepository;
    private readonly IRepository<CuaHang, Guid> _cuaHangRepository;
    private readonly IRepository<NhanVienCuaHang, Guid> _nhanVienRepository;
    private readonly IRepository<NhanVienVanChuyen, Guid> _carrierRepo;
    private readonly IRepository<ThongBao, Guid> _thongBaoRepository;
    private readonly IRepository<Voucher, Guid> _voucherRepository;
    private readonly IRepository<NhatKyHoatDongShop, Guid> _nhatKyRepository;
    private readonly IRepository<ButToanVanChuyen, Guid> _soVanChuyen;
    private readonly IRepository<PhienDoiSoat, Guid> _phien;
    private readonly DonHangManager _donHangManager;
    private readonly ViCuaHangManager _viCuaHangManager;
    private readonly ViKDpayManager _viKDpayManager;
    private readonly NhatKyHoatDongShopManager _nhatKyManager;

    private readonly IOrderPostingLock _postingLock;

    public DonHangAppService(
        IOrderPostingLock postingLock,
        IRepository<DonHang, Guid> donHangRepository,
        IRepository<DonHangTong, Guid> donHangTongRepository,
        IRepository<SanPham, Guid> sanPhamRepository,
        IRepository<CuaHang, Guid> cuaHangRepository,
        IRepository<NhanVienCuaHang, Guid> nhanVienRepository,
        IRepository<NhanVienVanChuyen, Guid> carrierRepo,
        IRepository<ThongBao, Guid> thongBaoRepository,
        IRepository<Voucher, Guid> voucherRepository,
        IRepository<NhatKyHoatDongShop, Guid> nhatKyRepository,
        IRepository<ButToanVanChuyen, Guid> soVanChuyen,
        IRepository<PhienDoiSoat, Guid> phien,
        DonHangManager donHangManager,
        ViCuaHangManager viCuaHangManager,
        ViKDpayManager viKDpayManager,
        NhatKyHoatDongShopManager nhatKyManager)
    {
        _postingLock = postingLock;
        _donHangRepository = donHangRepository;
        _donHangTongRepository = donHangTongRepository;
        _sanPhamRepository = sanPhamRepository;
        _cuaHangRepository = cuaHangRepository;
        _nhanVienRepository = nhanVienRepository;
        _carrierRepo = carrierRepo;
        _thongBaoRepository = thongBaoRepository;
        _voucherRepository = voucherRepository;
        _nhatKyRepository = nhatKyRepository;
        _soVanChuyen = soVanChuyen;
        _phien = phien;
        _donHangManager = donHangManager;
        _viCuaHangManager = viCuaHangManager;
        _viKDpayManager = viKDpayManager;
        _nhatKyManager = nhatKyManager;
    }

    private async Task<CuaHang?> GetAuthorizedShopForCurrentUserAsync()
    {
        var userId = CurrentUser.GetId();
        var ownShop = await _cuaHangRepository.FirstOrDefaultAsync(x => x.ChuSoHuuId == userId);
        if (ownShop != null) return ownShop;

        var staff = await _nhanVienRepository.FirstOrDefaultAsync(x => x.NguoiDungId == userId && x.DangHoatDong);
        if (staff == null) return null;

        return await _cuaHangRepository.FindAsync(staff.CuaHangId);
    }

    private async Task<bool> IsAuthorizedShopMemberAsync(Guid cuaHangId, Guid userId)
    {
        if (cuaHangId == Guid.Empty) return false;
        var shop = await _cuaHangRepository.FindAsync(cuaHangId);
        if (shop != null && shop.ChuSoHuuId == userId) return true;
        return await _nhanVienRepository.AnyAsync(x => x.CuaHangId == cuaHangId && x.NguoiDungId == userId && x.DangHoatDong);
    }

    private string GetCurrentActorName()
    {
        return CurrentUser.Name ?? CurrentUser.UserName ?? CurrentUser.Email ?? "Nhân viên Shop";
    }

    private async Task TaoThongBaoAsync(
        string doiTuong,
        Guid? nguoiDungId,
        Guid? cuaHangId,
        string tieuDe,
        string noiDung,
        string loai,
        string? lienKet = null)
    {
        try
        {
            var tb = new ThongBao(
                GuidGenerator.Create(),
                tieuDe,
                noiDung,
                loai,
                lienKet,
                nguoiDungId,
                cuaHangId,
                doiTuong
            );
            await _thongBaoRepository.InsertAsync(tb);
        }
        catch
        {
            // Không để thông báo làm gián đoạn transaction chính
        }
    }

    private DonHangDto MapToDto(DonHang x, CuaHang? shop = null, DonHangTong? master = null, string? tenCuaHangFallback = null)
    {
        var phuongThuc = master?.PhuongThucThanhToan ?? "ChuaXacDinh";
        var isPaid = master != null && KdExpressManager.IsPrepaid(master);
        var trangThaiThanhToan = isPaid ? "DaThanhToan" : "ChuaThanhToan";

        var buyer = CurrentUser.Id is Guid user && x.NguoiDungId == user.ToString();
        var owner = shop != null && shop.ChuSoHuuId == CurrentUser.Id;
        var hideFinance = buyer || !(owner || CurrentUser.IsInRole("admin"));
        var showBank = owner || CurrentUser.IsInRole("admin") || (buyer && phuongThuc == "ChuyenKhoan" && !isPaid && x.TrangThai == DonHang.TrangThaiChoXuLy);
        return new DonHangDto
        {
            Id = x.Id,
            CuaHangId = x.CuaHangId,
            TenCuaHang = shop?.Ten ?? tenCuaHangFallback,
            SoTaiKhoanNganHang = !showBank ? null : shop?.SoTaiKhoanNganHang,
            TenNganHang = !showBank ? null : shop?.TenNganHang,
            TenChuTaiKhoan = !showBank ? null : shop?.TenChuTaiKhoan,
            DonHangTongId = x.DonHangTongId,
            MaDonTong = master?.MaDonTong,
            MaDon = x.MaDon,
            NguoiDungId = x.NguoiDungId,
            TenKhachHang = x.TenKhachHang,
            SoDienThoai = x.SoDienThoai,
            DiaChi = x.DiaChi,
            TienHang = x.TienHang,
            PhiVanChuyen = x.PhiVanChuyen,
            TienHoaHongSan = hideFinance ? 0 : x.TienHoaHongSan,
            ThucNhanCuaShop = hideFinance ? 0 : x.ThucNhanCuaShop,
            TongTien = x.TongTien,
            TienGiamVoucher = x.TienGiamVoucher,
            TrangThai = x.TrangThai,
            GhiChu = x.GhiChu,
            NgayTao = x.CreationTime,
            PhuongThucThanhToan = phuongThuc,
            DaThanhToan = isPaid,
            TrangThaiThanhToan = trangThaiThanhToan,
            LyDoTraHang = x.LyDoTraHang,
            GhiChuTraHang = x.GhiChuTraHang,
            HinhAnhTraHang = x.HinhAnhTraHang,
            ThoiGianYeuCauTraHang = x.ThoiGianYeuCauTraHang,
            PhanHoiTraHang = x.PhanHoiTraHang,
            ThoiGianXuLyTraHang = x.ThoiGianXuLyTraHang,
            DonViVanChuyen = x.DonViVanChuyen,
            MaVanDon = x.MaVanDon,
            ThoiGianLayHang = x.ThoiGianLayHang,
            NguoiXuLy = buyer ? null : x.NguoiXuLy,
            GhiChuVanChuyen = buyer ? null : x.GhiChuVanChuyen,
            DiaChiShop = x.GetProperty<string>("KdePickupAddress") ?? shop?.DiaChi,
            DiaChiNhanHoan = buyer ? null : x.GetProperty<string>("KdeReturnAddress") ?? shop?.ReturnAddress(),
            SoDienThoaiShop = shop?.SoDienThoai,
            AnhPOD = buyer ? null : x.AnhPOD,
            CoAnhLay = !buyer && x.HasProperty("KdePickupProof"),
            CoAnhGiao = !buyer && x.HasProperty("KdeDeliveryProof"),
            DaNopCod = !buyer && x.DaNopCod,
            DaQuyetToan = !hideFinance && x.DaQuyetToan,
            NganHangHoan = CurrentUser.IsInRole("admin") ? x.GetProperty<string>("KdeRefundBank") : null,
            TrangThaiHoanTien = x.GetProperty<string>("KdeRefund"),
            BenChiuPhiHoan = buyer ? null : hideFinance && x.GetProperty<string>("KdeReturnPayer") == "SHOP"
                ? "PLATFORM" : x.GetProperty<string>("KdeReturnPayer"),
            PhiHoan = buyer ? 0 : x.GetProperty<decimal>("KdeReturnFee"),
            BoiThuong = buyer ? null : x.GetProperty<decimal?>("KdeCompensation") ??
                (string.IsNullOrEmpty(x.GetProperty<string>("KdeIncident")) ? null : x.ParcelValue()),
            NgoaiLeKho = buyer ? null : x.GetProperty<string>("KdeIncident"),
            DuKienGiao = x.ThoiGianLayHang?.AddDays(x.GetProperty<int?>("KdeDeliveryDays") ?? 3),
            NhapKhoLuc = x.GetProperty<DateTime?>("KdeStockAt"),
            TienThua = buyer ? 0 : x.GetProperty<decimal>("KdeExcess"),
            DangThuHoi = x.GetProperty<bool>("KdeReverse") && x.TrangThai == DonHang.TrangThaiYeuCauTraHang,
            ChangVanChuyen = x.Stage(),
            DuocXemTaiChinhShop = !buyer && shop != null && shop.ChuSoHuuId == CurrentUser.Id,
            LyDoLayThatBai = buyer ? null : x.GetProperty<string>("KdePickupIssue"),
            TrachNhiem = buyer ? 0 : -x.Liability(phuongThuc == "COD"),
            DaChotVanChuyen = !buyer && x.CarrierCleared(),
            GiaTriDangGiu = !buyer && (x.InCustody() || x.OfficeCustody()) ? x.ParcelValue() : 0,
            ThoiGianGiao = x.GetProperty<DateTime?>("KdeDeliveredAt"),
            KhachDaNhan = x.GetProperty<bool>("KdeBuyerReceived"),
            PhieuCod = buyer ? null : x.Receipt(),
            TinhTrangDoiSoat = hideFinance ? null : x.GetProperty<string>("KdeStatus"),
            PhienDoiSoat = hideFinance ? null : x.GetProperty<string>("KdeBatch"),
            CodDaNhan = buyer ? 0 : x.DaNopCod ? x.TongTien : x.Collected(),
            TaiTroExpress = buyer ? 0 : x.GetProperty<decimal>("KdeExpressFunding"),
            TaiTroSan = hideFinance ? 0 : x.GetProperty<decimal>("KdeSubsidy") - x.GetProperty<decimal>("KdeExpressFunding"),
            ThoiGianNopCod = buyer ? null : x.ThoiGianNopCod,
            ShipperId = buyer ? null : x.ShipperId,
            TenShipper = x.TenShipper,
            ChiTiet = x.ChiTiet?.Select(c => new ChiTietDonHangDto
            {
                Id = c.Id,
                DonHangId = c.DonHangId,
                SanPhamId = c.SanPhamId,
                TenSanPham = c.TenSanPham,
                DonGia = c.DonGia,
                ThanhTien = c.ThanhTien,
                HinhAnh = c.HinhAnh,
                SoLuong = c.SoLuong
            }).ToList() ?? new List<ChiTietDonHangDto>()
        };
    }

    private DonHangDto MapToDto(DonHang x, string? tenCuaHang)
    {
        return MapToDto(x, null, null, tenCuaHang);
    }

    private async Task<Dictionary<Guid, DonHangTong>> GetMasterOrdersAsync(IEnumerable<Guid?> masterIds)
    {
        var distinctIds = masterIds.Where(x => x.HasValue && x.Value != Guid.Empty).Select(x => x!.Value).Distinct().ToList();
        if (!distinctIds.Any()) return new();
        var masters = await _donHangTongRepository.GetListAsync(x => distinctIds.Contains(x.Id));
        return masters.ToDictionary(x => x.Id, x => x);
    }

    private async Task<Dictionary<Guid, CuaHang>> GetStoresAsync(IEnumerable<Guid> storeIds)
    {
        var distinctIds = storeIds.Where(x => x != Guid.Empty).Distinct().ToList();
        if (!distinctIds.Any()) return new();
        var stores = await _cuaHangRepository.GetListAsync(x => distinctIds.Contains(x.Id));
        return stores.ToDictionary(x => x.Id, x => x);
    }

    private static readonly HashSet<string> AllowedOrderSortingFields = new(StringComparer.OrdinalIgnoreCase)
    {
        nameof(DonHang.CreationTime),
        nameof(DonHang.TongTien),
        nameof(DonHang.MaDon),
        nameof(DonHang.TrangThai),
        nameof(DonHang.TenKhachHang),
        "NgayTao"
    };

    private static string SanitizeOrderSorting(string? sorting)
    {
        if (string.IsNullOrWhiteSpace(sorting))
        {
            return $"{nameof(DonHang.CreationTime)} desc";
        }

        var parts = sorting.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var field = parts[0];
        var direction = parts.Length > 1 && parts[1].Equals("desc", StringComparison.OrdinalIgnoreCase) ? "desc" : "asc";

        if (AllowedOrderSortingFields.Contains(field))
        {
            if (field.Equals("NgayTao", StringComparison.OrdinalIgnoreCase))
            {
                field = nameof(DonHang.CreationTime);
            }
            return $"{field} {direction}";
        }

        return $"{nameof(DonHang.CreationTime)} desc";
    }

    /// <summary>
    /// Lấy danh sách toàn bộ đơn hàng kèm chi tiết sản phẩm
    /// </summary>
    [Authorize(testtttt88Permissions.DonHangs.Default)]
    public async Task<List<DonHangDto>> GetListAsync()
    {
        var query = await _donHangRepository.WithDetailsAsync(x => x.ChiTiet);
        var orders = await AsyncExecuter.ToListAsync(query.OrderByDescending(x => x.CreationTime));
        var storeDict = await GetStoresAsync(orders.Select(x => x.CuaHangId));
        var masterDict = await GetMasterOrdersAsync(orders.Select(x => x.DonHangTongId));
        return orders.Select(x => MapToDto(x, 
            storeDict.TryGetValue(x.CuaHangId, out var s) ? s : null,
            x.DonHangTongId.HasValue && masterDict.TryGetValue(x.DonHangTongId.Value, out var m) ? m : null
        )).ToList();
    }

    /// <summary>
    /// Lấy danh sách đơn hàng có phân trang và bộ lọc từ Server (toàn sàn - Platform Admin)
    /// </summary>
    [Authorize(testtttt88Permissions.DonHangs.Default)]
    public async Task<PagedResultDto<DonHangDto>> GetPagedListAsync(GetDonHangListFilterDto input)
    {
        var query = await _donHangRepository.WithDetailsAsync(x => x.ChiTiet);

        if (input.CuaHangId.HasValue && input.CuaHangId.Value != Guid.Empty)
        {
            query = query.Where(x => x.CuaHangId == input.CuaHangId.Value);
        }

        if (!string.IsNullOrWhiteSpace(input.Filter))
        {
            var keyword = input.Filter.Trim().ToLower();
            query = query.Where(x =>
                x.MaDon.ToLower().Contains(keyword) ||
                x.TenKhachHang.ToLower().Contains(keyword) ||
                x.SoDienThoai.Contains(keyword)
            );
        }

        if (!string.IsNullOrWhiteSpace(input.TrangThai) && input.TrangThai != "all")
        {
            query = query.Where(x => x.TrangThai == input.TrangThai);
        }

        var totalCount = await AsyncExecuter.CountAsync(query);
        var sorting = SanitizeOrderSorting(input.Sorting);
        var pagedQuery = query.OrderBy(sorting).Skip(input.SkipCount).Take(input.MaxResultCount);

        var orders = await AsyncExecuter.ToListAsync(pagedQuery);
        var storeDict = await GetStoresAsync(orders.Select(x => x.CuaHangId));
        var masterDict = await GetMasterOrdersAsync(orders.Select(x => x.DonHangTongId));
        var dtos = orders.Select(x => MapToDto(x, 
            storeDict.TryGetValue(x.CuaHangId, out var s) ? s : null,
            x.DonHangTongId.HasValue && masterDict.TryGetValue(x.DonHangTongId.Value, out var m) ? m : null
        )).ToList();

        return new PagedResultDto<DonHangDto>(totalCount, dtos);
    }

    /// <summary>
    /// Lấy danh sách đơn hàng của riêng gian hàng của tôi (Seller Center)
    /// </summary>
    [Authorize]
    public async Task<PagedResultDto<DonHangDto>> GetMyStoreOrdersAsync(GetDonHangListFilterDto input)
    {
        var shop = await GetAuthorizedShopForCurrentUserAsync();
        if (shop == null)
        {
            return new PagedResultDto<DonHangDto>(0, new List<DonHangDto>());
        }

        var query = await _donHangRepository.WithDetailsAsync(x => x.ChiTiet);
        query = query.Where(x => x.CuaHangId == shop.Id);

        if (!string.IsNullOrWhiteSpace(input.Filter))
        {
            var keyword = input.Filter.Trim().ToLower();
            query = query.Where(x =>
                x.MaDon.ToLower().Contains(keyword) ||
                x.TenKhachHang.ToLower().Contains(keyword) ||
                x.SoDienThoai.Contains(keyword)
            );
        }

        if (!string.IsNullOrWhiteSpace(input.TrangThai) && input.TrangThai != "all")
        {
            query = query.Where(x => x.TrangThai == input.TrangThai);
        }

        var totalCount = await AsyncExecuter.CountAsync(query);
        var sorting = SanitizeOrderSorting(input.Sorting);
        var pagedQuery = query.OrderBy(sorting).Skip(input.SkipCount).Take(input.MaxResultCount);

        var orders = await AsyncExecuter.ToListAsync(pagedQuery);
        var masterDict = await GetMasterOrdersAsync(orders.Select(x => x.DonHangTongId));
        var dtos = orders.Select(x => MapToDto(x, shop, 
            x.DonHangTongId.HasValue && masterDict.TryGetValue(x.DonHangTongId.Value, out var m) ? m : null
        )).ToList();

        return new PagedResultDto<DonHangDto>(totalCount, dtos);
    }

    /// <summary>
    /// Lấy chi tiết đơn hàng theo Id
    /// </summary>
    [Authorize]
    public async Task<DonHangDto> GetAsync(Guid id)
    {
        var query = await _donHangRepository.WithDetailsAsync(x => x.ChiTiet);
        var order = await AsyncExecuter.FirstOrDefaultAsync(query.Where(x => x.Id == id));
        if (order == null)
        {
            throw new EntityNotFoundException(typeof(DonHang), id);
        }

        var hasAdminPermission = await AuthorizationService.IsGrantedAsync(testtttt88Permissions.DonHangs.Default);
        var currentUserIdStr = CurrentUser.Id?.ToString();

        // Kiểm tra quyền: Admin, hoặc chính khách mua, hoặc chủ gian hàng
        bool isStoreOwner = false;
        if (CurrentUser.Id.HasValue && order.CuaHangId != Guid.Empty)
        {
            var shop = await _cuaHangRepository.FindAsync(order.CuaHangId);
            isStoreOwner = shop != null && shop.ChuSoHuuId == CurrentUser.GetId();
        }

        if (!hasAdminPermission && !isStoreOwner && (string.IsNullOrEmpty(currentUserIdStr) || order.NguoiDungId != currentUserIdStr))
        {
            throw new BusinessException(testtttt88DomainErrorCodes.KhongCoQuyenTruyCapDonHang);
        }

        var store = order.CuaHangId != Guid.Empty ? await _cuaHangRepository.FindAsync(order.CuaHangId) : null;
        DonHangTong? master = order.DonHangTongId.HasValue ? await _donHangTongRepository.FindAsync(order.DonHangTongId.Value) : null;
        return MapToDto(order, store, master);
    }

    /// <summary>
    /// Lấy danh sách đơn hàng con của khách hàng đang đăng nhập
    /// </summary>
    [Authorize]
    public async Task<List<DonHangDto>> GetByNguoiDungAsync(string? nguoiDungId = null, string? soDienThoai = null)
    {
        var currentUserIdStr = CurrentUser.GetId().ToString();
        var query = await _donHangRepository.WithDetailsAsync(x => x.ChiTiet);

        var orders = await AsyncExecuter.ToListAsync(
            query.Where(x => x.NguoiDungId == currentUserIdStr).OrderByDescending(x => x.CreationTime)
        );

        var storeDict = await GetStoresAsync(orders.Select(x => x.CuaHangId));
        var masterDict = await GetMasterOrdersAsync(orders.Select(x => x.DonHangTongId));
        return orders.Select(x => MapToDto(x, 
            storeDict.TryGetValue(x.CuaHangId, out var s) ? s : null,
            x.DonHangTongId.HasValue && masterDict.TryGetValue(x.DonHangTongId.Value, out var m) ? m : null
        )).ToList();
    }

    /// <summary>
    /// Lấy danh sách Đơn Hàng Tổng (Master Orders) của Buyer
    /// </summary>
    [Authorize]
    public async Task<List<DonHangTongDto>> GetDonHangTongByNguoiDungAsync(string? nguoiDungId = null)
    {
        var currentUserIdStr = CurrentUser.Id?.ToString();
        var hasAdminPermission = await AuthorizationService.IsGrantedAsync(testtttt88Permissions.DonHangs.Default);

        var targetUserId = hasAdminPermission && !string.IsNullOrWhiteSpace(nguoiDungId)
            ? nguoiDungId
            : currentUserIdStr;

        if (string.IsNullOrWhiteSpace(targetUserId))
        {
            return new List<DonHangTongDto>();
        }

        var masterOrders = await _donHangTongRepository.GetListAsync(x => x.NguoiDungId == targetUserId);
        var masterIds = masterOrders.Select(x => x.Id).ToList();

        var querySub = await _donHangRepository.WithDetailsAsync(x => x.ChiTiet);
        var subOrders = await AsyncExecuter.ToListAsync(querySub.Where(x => x.DonHangTongId.HasValue && masterIds.Contains(x.DonHangTongId.Value)));

        var storeDict = await GetStoresAsync(subOrders.Select(x => x.CuaHangId));

        var result = new List<DonHangTongDto>();
        foreach (var master in masterOrders.OrderByDescending(x => x.CreationTime))
        {
            var children = subOrders.Where(x => x.DonHangTongId == master.Id)
                .Select(x => MapToDto(x, storeDict.TryGetValue(x.CuaHangId, out var s) ? s : null, master))
                .ToList();

            result.Add(new DonHangTongDto
            {
                Id = master.Id,
                MaDonTong = master.MaDonTong,
                NguoiDungId = master.NguoiDungId,
                TenKhachHang = master.TenKhachHang,
                SoDienThoai = master.SoDienThoai,
                DiaChi = master.DiaChi,
                GhiChu = master.GhiChu,
                TongTien = master.TongTien,
                PhuongThucThanhToan = master.PhuongThucThanhToan,
                TrangThai = master.TrangThai,
                DonHangCons = children
            });
        }

        return result;
    }

    /// <summary>
    /// Tạo Đơn Hàng Tổng và Tự động Chia Thành Các Đơn Hàng Con Theo Từng Shop (Split Order)
    /// Đưa tiền vào Escrow tạm giữ của từng shop
    /// </summary>
    [Authorize]
    public async Task<DonHangTongDto> TaoDonHangTongAsync(CreateDonHangDto input)
    {
        if (CurrentUser.IsInRole("admin"))
        {
            throw new UserFriendlyException("Tài khoản Quản trị viên sàn (Admin) không được phép đặt mua hàng! Vui lòng đăng nhập hoặc tạo tài khoản Người Mua để mua sắm.");
        }

        if (CurrentUser.IsInRole("ShopStaff") || CurrentUser.IsInRole("CarrierLead") || CurrentUser.IsInRole("CarrierShipper"))
        {
            throw new UserFriendlyException("Tài khoản nội bộ (Nhân viên Shop / ĐVVC) không được phép đặt mua hàng!");
        }

        if (input.ChiTiet == null || !input.ChiTiet.Any())
        {
            throw new BusinessException(testtttt88DomainErrorCodes.DonHangPhaiCoSanPham);
        }

        if (input.PhuongThucThanhToan is not ("COD" or "ChuyenKhoan" or "KDpay"))
            throw new UserFriendlyException("Phương thức thanh toán không hợp lệ.");
        var currentUserIdVal = CurrentUser.GetId();
        var realUserId = currentUserIdVal.ToString();

        // Gom các chi tiết theo Product ID và kiểm tra số lượng
        var groupedInputs = input.ChiTiet
            .GroupBy(x => x.SanPhamId)
            .Select(g => (sanPhamId: g.Key, soLuong: g.Sum(x => x.SoLuong)))
            .ToList();

        // Lấy thông tin các sản phẩm
        var sanPhamIds = groupedInputs.Select(x => x.sanPhamId).ToList();
        var sanPhams = await _sanPhamRepository.GetListAsync(x => sanPhamIds.Contains(x.Id));

        if (sanPhams.Count != sanPhamIds.Count)
        {
            throw new UserFriendlyException("Một hoặc nhiều sản phẩm trong giỏ hàng không tồn tại!");
        }

        // KIỂM TRA CHẶN CHỦ GIAN HÀNG TỰ MUA HÀNG CỦA CHÍNH MÌNH (SELF-PURCHASE PROHIBITION)
        Guid? currentUserId = currentUserIdVal;

        if (currentUserId.HasValue)
        {
            var myShops = await _cuaHangRepository.GetListAsync(x => x.ChuSoHuuId == currentUserId.Value);
            if (myShops.Any())
            {
                var myShopIds = myShops.Select(x => x.Id).ToHashSet();
                foreach (var sp in sanPhams)
                {
                    if (myShopIds.Contains(sp.CuaHangId))
                    {
                        var shop = myShops.First(x => x.Id == sp.CuaHangId);
                        throw new UserFriendlyException($"Bạn là chủ gian hàng '{shop.Ten}', không được phép tự đặt mua sản phẩm '{sp.Ten}' của chính mình!");
                    }
                }
            }
        }

        // Lấy danh sách default shop nếu sản phẩm chưa gán shop
        var defaultShop = await _cuaHangRepository.FirstOrDefaultAsync();
        var defaultShopId = defaultShop?.Id ?? Guid.Empty;

        // Phân loại sản phẩm theo Shop
        var sanPhamTheoShop = new Dictionary<Guid, List<(SanPham sp, int qty)>>();
        foreach (var item in groupedInputs)
        {
            var sp = sanPhams.First(x => x.Id == item.sanPhamId);
            var shopId = sp.CuaHangId != Guid.Empty ? sp.CuaHangId : defaultShopId;

            if (!sanPhamTheoShop.ContainsKey(shopId))
            {
                sanPhamTheoShop[shopId] = new List<(SanPham, int)>();
            }
            sanPhamTheoShop[shopId].Add((sp, item.soLuong));
        }

        // Phân giải Voucher của Shop và Voucher của Sàn
        string? maVoucherShop = !string.IsNullOrWhiteSpace(input.MaVoucherShop) ? input.MaVoucherShop.Trim().ToUpper() : null;
        string? maVoucherSan = !string.IsNullOrWhiteSpace(input.MaVoucherSan) ? input.MaVoucherSan.Trim().ToUpper() : null;

        // Tương thích ngược: nếu client truyền input.MaVoucher đơn lẻ
        if (string.IsNullOrWhiteSpace(maVoucherShop) && string.IsNullOrWhiteSpace(maVoucherSan) && !string.IsNullOrWhiteSpace(input.MaVoucher))
        {
            var singleCode = input.MaVoucher.Trim().ToUpper();
            var singleVoucher = await _voucherRepository.FirstOrDefaultAsync(x => x.MaVoucher == singleCode);
            if (singleVoucher != null)
            {
                if (singleVoucher.CuaHangId.HasValue)
                {
                    maVoucherShop = singleVoucher.MaVoucher;
                }
                else
                {
                    maVoucherSan = singleVoucher.MaVoucher;
                }
            }
        }

        Voucher? shopVoucherEntity = null;
        if (!string.IsNullOrWhiteSpace(maVoucherShop))
        {
            shopVoucherEntity = await _voucherRepository.FirstOrDefaultAsync(x => x.MaVoucher == maVoucherShop && x.CuaHangId.HasValue);
        }

        var rates = BangCuoc.Read(await OfficeAsync());
        if (input.PhienBanCuoc.HasValue && input.PhienBanCuoc != rates.PhienBan)
            throw new UserFriendlyException("Bảng giá đã thay đổi, vui lòng tải lại báo giá.");
        // Tạo mã đơn tổng chống trùng
        var maDonTong = $"MALL{Clock.Now:yyMMddHHmmss}{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
        var donHangTong = new DonHangTong(
            GuidGenerator.Create(),
            maDonTong,
            input.TenKhachHang,
            input.SoDienThoai,
            input.DiaChi,
            tongTien: 0,
            nguoiDungId: realUserId,
            ghiChu: input.GhiChu
        );
        await _donHangTongRepository.InsertAsync(donHangTong);

        decimal tongTienTatCa = 0;
        decimal tongGiamShop = 0;
        string? maVoucherShopThanhCong = null;
        var createdSubOrders = new List<DonHang>();

        // Duyệt từng shop và tạo Sub-Order
        foreach (var (shopId, spList) in sanPhamTheoShop)
        {
            var shop = await _cuaHangRepository.FindAsync(shopId);
            if (shopId != Guid.Empty && (shop == null || shop.TrangThai != "HoatDong"))
            {
                throw new UserFriendlyException($"Gian hàng '{shop?.Ten ?? "không xác định"}' hiện đang tạm khóa hoặc chưa được duyệt hoạt động!");
            }

            var quote = rates.Quote(shop?.DiaChi ?? "", input.DiaChi, spList, input.GiaoNhanh);
            decimal hoaHongShop = shop?.PhanTramHoaHong ?? 5.0m;

            string maDonCon = $"DH{Clock.Now:yyMMddHHmmss}{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
            var donHangCon = new DonHang(
                GuidGenerator.Create(),
                maDonCon,
                input.TenKhachHang,
                input.SoDienThoai,
                input.DiaChi,
                tongTien: 0,
                nguoiDungId: realUserId,
                ghiChu: input.GhiChu,
                cuaHangId: shopId,
                donHangTongId: donHangTong.Id,
                phiVanChuyen: quote.Phi,
                phanTramHoaHong: hoaHongShop
            )
            {
                NgayTao = Clock.Now
            };

            if (shop != null)
            {
                donHangCon.SetProperty("KdePickupAddress", shop.DiaChi);
                donHangCon.SetProperty("KdeReturnAddress", shop.ReturnAddress());
            }
            donHangCon.SetProperty("KdeRateVersion", rates.PhienBan);
            donHangCon.SetProperty("KdeDeliveryDays", input.GiaoNhanh ? 1 :
                quote.Vung == "Vùng xa" ? 4 : quote.Vung == "Liên tỉnh" ? 3 : 2);
            donHangCon.SetProperty("KdeQuote", System.Text.Json.JsonSerializer.Serialize(quote));
            donHangCon.SetProperty("KdeReturnFee", rates.PhiHoan);
            donHangCon.SetProperty("KdeLimit", rates.GioiHanGiao);
            foreach (var (sp, qty) in spList)
            {
                // Trừ kho
                sp.GiamSoLuongTon(qty);
                await _sanPhamRepository.UpdateAsync(sp);

                // Thêm chi tiết với đúng phần trăm hoa hồng của shop
                donHangCon.ThemChiTiet(
                    GuidGenerator.Create(),
                    sp.Id,
                    sp.Ten,
                    qty,
                    sp.Gia,
                    sp.HinhAnh,
                    hoaHongShop
                );
            }

            // Áp dụng Voucher của Shop nếu đơn hàng con này thuộc shop phát hành voucher
            if (shopVoucherEntity != null && shopVoucherEntity.CuaHangId == shopId)
            {
                if (shopVoucherEntity.KiemTraHopLe(donHangCon.TienHang, out _))
                {
                    decimal tienGiamShop = shopVoucherEntity.TinhTienGiam(donHangCon.TienHang);
                    if (shopVoucherEntity.LoaiGiamGia == "Freeship")
                    {
                        tienGiamShop = Math.Min(shopVoucherEntity.GiaTriGiam, quote.Phi);
                        KdExpressManager.ApplyShopShipping(donHangCon, tienGiamShop);
                    }
                    else donHangCon.ApDungVoucherShop(tienGiamShop, hoaHongShop);
                    donHangCon.SetProperty("KdeShopVoucher", shopVoucherEntity.MaVoucher);
                    shopVoucherEntity.Reserve(tienGiamShop);
                    donHangCon.SetProperty("KdeShopHold", tienGiamShop);
                    donHangCon.SetProperty("KdeShopCampaign", shopVoucherEntity.Id.ToString());
                    await _voucherRepository.UpdateAsync(shopVoucherEntity);
                    tongGiamShop += tienGiamShop;
                    maVoucherShopThanhCong = shopVoucherEntity.MaVoucher;
                }
            }

            donHangCon.SetProperty("KdeHeld", donHangCon.TienHang - donHangCon.TienGiamVoucher);
            var insertedSub = await _donHangRepository.InsertAsync(donHangCon);
            createdSubOrders.Add(insertedSub);
            tongTienTatCa += donHangCon.TongTien;

            await _nhatKyManager.GhiNhanAsync(
                shopId,
                NhatKyHoatDongShop.DoiTuongDonHang,
                "TaoDonHang",
                "Khách hàng đặt đơn mới",
                $"Đơn #{donHangCon.MaDon} gồm {spList.Sum(x => x.qty)} sản phẩm, tổng {donHangCon.TongTien:N0}đ (PTTT: {input.PhuongThucThanhToan ?? "COD"}).",
                insertedSub.Id,
                donHangCon.MaDon,
                roleOverride: NhatKyHoatDongShop.VaiTroKhachHang,
                nameOverride: $"{donHangCon.TenKhachHang} ({donHangCon.SoDienThoai})"
            );

            // Ghi nhận vào ví Escrow của Shop (tính trên số tiền thực của đơn con)
            if (shopId != Guid.Empty)
            {
                await _viCuaHangManager.GhiNhanDonHangMoiAsync(shopId, donHangCon.Held(), donHangCon.MaDon);

                // Bắn thông báo cho Seller
                await TaoThongBaoAsync(
                    ThongBao.DoiTuongSeller,
                    null,
                    shopId,
                    $"📦 Đơn hàng mới #{donHangCon.MaDon}",
                    $"Khách hàng {donHangCon.TenKhachHang} vừa đặt đơn trị giá {donHangCon.TongTien:N0}đ. Vui lòng chuẩn bị và đóng gói sản phẩm.",
                    ThongBao.LoaiDonHang,
                    "/seller/don-hang"
                );
            }

            // Bắn thông báo cho Buyer
            if (Guid.TryParse(realUserId, out var bGuid))
            {
                await TaoThongBaoAsync(
                    ThongBao.DoiTuongBuyer,
                    bGuid,
                    null,
                    $"🎉 Đặt hàng thành công #{donHangCon.MaDon}",
                    $"Đơn hàng của bạn đã gửi đến Shop {shop?.Ten ?? "KD Shop"}. Bạn có thể theo dõi hành trình đơn hàng tại mục Đơn hàng của tôi.",
                    ThongBao.LoaiDonHang,
                    "/don-hang-cua-toi"
                );
            }
        }

        if (maVoucherShop != null && maVoucherShopThanhCong == null)
            throw new UserFriendlyException("Voucher shop không còn hợp lệ.");
        var goods = createdSubOrders.Sum(x => x.TienHang - x.TienGiamVoucher);
        // Áp dụng Voucher của SÀN (Platform Voucher)
        decimal tienGiamSan = 0;
        string? maVoucherSanThanhCong = null;
        if (!string.IsNullOrWhiteSpace(maVoucherSan))
        {
            var sanVoucher = await _voucherRepository.FirstOrDefaultAsync(x => x.MaVoucher == maVoucherSan && !x.CuaHangId.HasValue);
            if (sanVoucher != null && sanVoucher.KiemTraHopLe(goods, out _))
            {
                bool freeship = sanVoucher.LoaiGiamGia == "Freeship";
                tienGiamSan = freeship ? Math.Min(sanVoucher.GiaTriGiam, tongTienTatCa - goods)
                    : sanVoucher.TinhTienGiam(goods);
                if (tienGiamSan <= 0) throw new UserFriendlyException("Không còn giá trị để áp dụng mã.");
                KdExpressManager.AllocateSubsidy(createdSubOrders.ToArray(), tienGiamSan, freeship);
                donHangTong.SetProperty("KdePlatformVoucher", sanVoucher.MaVoucher);
                sanVoucher.Reserve(tienGiamSan);
                foreach (var child in createdSubOrders)
                {
                    var share = child.GetProperty<decimal>("KdeSubsidy");
                    if (share <= 0) continue;
                    child.SetProperty("KdePlatformHold", share);
                    child.SetProperty("KdePlatformCampaign", sanVoucher.Id.ToString());
                    child.SetProperty("KdeExpressFunding", Math.Floor(share * sanVoucher.CarrierPercent() / 100m));
                }
                await _voucherRepository.UpdateAsync(sanVoucher);
                maVoucherSanThanhCong = sanVoucher.MaVoucher;
            }
        }

        if (maVoucherSan != null && maVoucherSanThanhCong == null)
            throw new UserFriendlyException("Voucher sàn không còn hợp lệ.");
        decimal tongGiamTatCa = tongGiamShop + tienGiamSan;
        donHangTong.MaVoucher = maVoucherSanThanhCong ?? maVoucherShopThanhCong;
        donHangTong.TienGiamVoucher = tongGiamTatCa;
        donHangTong.TongTien = Math.Max(0, tongTienTatCa - tienGiamSan);
        if (createdSubOrders.Sum(x => x.TongTien) != donHangTong.TongTien ||
            input.TongDuKien.HasValue && donHangTong.TongTien != input.TongDuKien)
            throw new UserFriendlyException("Tổng thanh toán đã thay đổi. Kiểm tra lại giỏ hàng và cước.");
        donHangTong.PhuongThucThanhToan = string.IsNullOrWhiteSpace(input.PhuongThucThanhToan) ? "COD" : input.PhuongThucThanhToan;
        
        // Nếu thanh toán bằng Ví KDpay
        if (donHangTong.PhuongThucThanhToan == "KDpay")
        {
            if (Guid.TryParse(realUserId, out var bGuidKDpay))
            {
                await _viKDpayManager.ThanhToanDonHangAsync(bGuidKDpay, donHangTong.TongTien, donHangTong.MaDonTong);
            }
            donHangTong.TrangThai = "DaThanhToan";
            input.DaThanhToan = true;
        }
        else
        {
            donHangTong.TrangThai = donHangTong.PhuongThucThanhToan == "ChuyenKhoan" ? "ChoChuyenKhoan" : DonHangTong.TTDangXuLy;
        }
        await _donHangTongRepository.UpdateAsync(donHangTong);

        if (donHangTong.TrangThai == "DaThanhToan")
        {
            if (Guid.TryParse(donHangTong.NguoiDungId, out var bGuidPaid))
            {
                var ptText = donHangTong.PhuongThucThanhToan == "KDpay" ? "Ví KDpay" : "VietQR";
                await TaoThongBaoAsync(
                    ThongBao.DoiTuongBuyer,
                    bGuidPaid,
                    null,
                    $"💳 Đã thanh toán đơn hàng #{donHangTong.MaDonTong}",
                    $"Hệ thống đã ghi nhận thanh toán qua {ptText} số tiền {donHangTong.TongTien:N0}đ thành công cho đơn hàng tổng #{donHangTong.MaDonTong}. Tiền cần thu khi nhận hàng: 0đ.",
                    ThongBao.LoaiDonHang,
                    "/don-hang-cua-toi"
                );
            }

            foreach (var sub in createdSubOrders)
            {
                if (sub.CuaHangId != Guid.Empty)
                {
                    await TaoThongBaoAsync(
                        ThongBao.DoiTuongSeller,
                        null,
                        sub.CuaHangId,
                        $"💳 Đơn hàng #{sub.MaDon} đã thanh toán VietQR",
                        $"Khách hàng {sub.TenKhachHang} đã hoàn tất thanh toán VietQR {sub.TongTien:N0}đ. Vui lòng đóng gói và bàn giao hàng cho shipper với số tiền thu hộ 0đ (COD 0đ).",
                        ThongBao.LoaiDonHang,
                        "/seller/don-hang"
                    );
                }
            }
        }

        try
        {
            await CurrentUnitOfWork!.SaveChangesAsync();
        }
        catch (Volo.Abp.Data.AbpDbConcurrencyException)
        {
            throw new UserFriendlyException("Một hoặc nhiều sản phẩm vừa thay đổi tồn kho hoặc đã hết hàng do có khách hàng khác đặt cùng lúc. Vui lòng kiểm tra lại giỏ hàng!");
        }

        var storeDict = await GetStoresAsync(createdSubOrders.Select(x => x.CuaHangId));
        return new DonHangTongDto
        {
            Id = donHangTong.Id,
            MaDonTong = donHangTong.MaDonTong,
            NguoiDungId = donHangTong.NguoiDungId,
            TenKhachHang = donHangTong.TenKhachHang,
            SoDienThoai = donHangTong.SoDienThoai,
            DiaChi = donHangTong.DiaChi,
            GhiChu = donHangTong.GhiChu,
            TongTien = donHangTong.TongTien,
            MaVoucher = donHangTong.MaVoucher,
            TienGiamVoucher = donHangTong.TienGiamVoucher,
            MaVoucherSan = maVoucherSanThanhCong,
            TienGiamVoucherSan = tienGiamSan,
            MaVoucherShop = maVoucherShopThanhCong,
            TienGiamVoucherShop = tongGiamShop,
            PhuongThucThanhToan = donHangTong.PhuongThucThanhToan,
            TrangThai = donHangTong.TrangThai,
            DonHangCons = createdSubOrders.Select(x => MapToDto(x, storeDict.TryGetValue(x.CuaHangId, out var s) ? s : null, donHangTong)).ToList()
        };
    }

    /// <summary>
    /// Buyer xác nhận đã chuyển khoản thành công qua VietQR
    /// </summary>
    [Authorize]
    public async Task<DonHangTongDto> XacNhanThanhToanVietQrAsync(Guid donHangTongId)
    {
        var master = await _donHangTongRepository.FindAsync(donHangTongId);
        if (master == null)
        {
            var subOrder = await _donHangRepository.FindAsync(donHangTongId);
            if (subOrder != null && subOrder.DonHangTongId.HasValue)
            {
                master = await _donHangTongRepository.FindAsync(subOrder.DonHangTongId.Value);
            }
        }

        if (master == null)
        {
            throw new EntityNotFoundException(typeof(DonHangTong), donHangTongId);
        }

        var querySub = await _donHangRepository.WithDetailsAsync(x => x.ChiTiet);
        var subOrders = await AsyncExecuter.ToListAsync(querySub.Where(x => x.DonHangTongId == master.Id));
        KdExpressManager.ConfirmVietQr(master, CurrentUser.GetId(), subOrders.ToArray());
        await _donHangTongRepository.UpdateAsync(master);

        // Bắn thông báo cho Buyer
        if (Guid.TryParse(master.NguoiDungId, out var bGuid))
        {
            await TaoThongBaoAsync(
                ThongBao.DoiTuongBuyer,
                bGuid,
                null,
                $"💳 Đã thanh toán đơn hàng #{master.MaDonTong}",
                $"Hệ thống đã ghi nhận thanh toán VietQR số tiền {master.TongTien:N0}đ thành công cho đơn hàng tổng #{master.MaDonTong}. Tiền cần thu khi nhận hàng: 0đ.",
                ThongBao.LoaiDonHang,
                "/don-hang-cua-toi"
            );
        }

        var storeDict = await GetStoresAsync(subOrders.Select(x => x.CuaHangId));

        foreach (var sub in subOrders)
        {
            if (sub.CuaHangId != Guid.Empty)
            {
                await TaoThongBaoAsync(
                    ThongBao.DoiTuongSeller,
                    null,
                    sub.CuaHangId,
                    $"💳 Đơn hàng #{sub.MaDon} đã thanh toán VietQR",
                    $"Khách hàng {sub.TenKhachHang} đã hoàn tất thanh toán VietQR {sub.TongTien:N0}đ. Vui lòng đóng gói và bàn giao hàng cho shipper với số tiền thu hộ 0đ (COD 0đ).",
                    ThongBao.LoaiDonHang,
                    "/seller/don-hang"
                );
                await _nhatKyManager.GhiNhanAsync(
                    sub.CuaHangId,
                    NhatKyHoatDongShop.DoiTuongDonHang,
                    "XacNhanThanhToan",
                    "Xác nhận thanh toán VietQR",
                    $"Hệ thống ghi nhận thanh toán VietQR {sub.TongTien:N0}đ thành công (COD còn lại: 0đ).",
                    sub.Id,
                    sub.MaDon,
                    roleOverride: NhatKyHoatDongShop.VaiTroHeThong,
                    nameOverride: "Hệ thống thanh toán VietQR"
                );
            }
        }

        return new DonHangTongDto
        {
            Id = master.Id,
            MaDonTong = master.MaDonTong,
            NguoiDungId = master.NguoiDungId,
            TenKhachHang = master.TenKhachHang,
            SoDienThoai = master.SoDienThoai,
            DiaChi = master.DiaChi,
            GhiChu = master.GhiChu,
            TongTien = master.TongTien,
            PhuongThucThanhToan = master.PhuongThucThanhToan,
            TrangThai = master.TrangThai,
            DonHangCons = subOrders.Select(x => MapToDto(x, storeDict.TryGetValue(x.CuaHangId, out var s) ? s : null, master)).ToList()
        };
    }

    /// <summary>
    /// Hủy đơn hàng tổng (khi khách hủy trong quá trình thanh toán QR hoặc đổi ý)
    /// </summary>
    [Authorize]
    public async Task<bool> HuyDonHangTongAsync(Guid donHangTongId)
    {
        var master = await _donHangTongRepository.FindAsync(donHangTongId);
        if (master == null)
        {
            var subOrder = await _donHangRepository.FindAsync(donHangTongId);
            if (subOrder != null && subOrder.DonHangTongId.HasValue)
            {
                master = await _donHangTongRepository.FindAsync(subOrder.DonHangTongId.Value);
            }
        }

        if (master == null) return false;

        var querySub = await _donHangRepository.WithDetailsAsync(x => x.ChiTiet);
        var subOrders = await AsyncExecuter.ToListAsync(querySub.Where(x => x.DonHangTongId == master.Id));

        KdExpressManager.ValidateCancellation(master, CurrentUser.GetId(), subOrders.ToArray());
        var daThanhToanMaster = KdExpressManager.IsPrepaid(master);
        master.TrangThai = DonHangTong.TTDahuy;
        await _donHangTongRepository.UpdateAsync(master);

        var refundToBank = false;
        if (daThanhToanMaster && Guid.TryParse(master.NguoiDungId, out var bGuidRefund) && master.TongTien > 0)
        {
            var buyerWallet = await _viKDpayManager.GetWalletOrNullAsync(bGuidRefund);
            refundToBank = buyerWallet == null || !buyerWallet.DaKichHoat;
            if (!refundToBank)
            {
                await _viKDpayManager.HoanTienHuyDonAsync(
                    bGuidRefund,
                    master.TongTien,
                    master.MaDonTong,
                    "Hủy đơn hàng tổng"
                );
            }
        }

        foreach (var sub in subOrders)
        {
            if (sub.TrangThai == DonHang.TrangThaiChoXuLy)
            {
                sub.ChuyenTrangThai(DonHang.TrangThaiDaHuy);
                if (daThanhToanMaster) KdExpressManager.MarkCancellationRefund(sub, refundToBank);
                await _donHangRepository.UpdateAsync(sub);

                // Hoàn lại tồn kho
                foreach (var item in sub.ChiTiet)
                {
                    var sp = await _sanPhamRepository.FindAsync(item.SanPhamId);
                    if (sp != null)
                    {
                        sp.TangSoLuongTon(item.SoLuong);
                        await _sanPhamRepository.UpdateAsync(sp);
                    }
                }

                // Hủy đóng băng Escrow
                if (sub.CuaHangId != Guid.Empty)
                {
                    await _viCuaHangManager.HuyDonTamGiuAsync(sub.CuaHangId, sub.Held(), sub.MaDon);
                    await _nhatKyManager.GhiNhanAsync(
                        sub.CuaHangId,
                        NhatKyHoatDongShop.DoiTuongDonHang,
                        "HuyDon",
                        "Hủy đơn hàng tổng",
                        $"Đơn #{sub.MaDon} bị hủy cùng đơn hàng tổng #{master.MaDonTong}.",
                        sub.Id,
                        sub.MaDon
                    );
                }
            }
        }

        await ReleaseVouchersAsync(master, subOrders, true);
        return true;
    }

    private async Task MoveBudgetAsync(DonHang order, bool settle)
    {
        foreach (var issuer in new[] { "Shop", "Platform" })
        {
            if (!Guid.TryParse(order.GetProperty<string>($"Kde{issuer}Campaign"), out var id)) continue;
            var campaign = await _voucherRepository.GetAsync(id);
            var amount = order.GetProperty<decimal>($"Kde{issuer}Hold");
            campaign.MoveBudget(amount, settle, !settle && order.DaQuyetToan);
            await _voucherRepository.UpdateAsync(campaign);
        }
        order.SetProperty("KdeBudgetState", settle ? "SPENT" : "RELEASED");
    }

    private async Task ReleaseVouchersAsync(DonHangTong master, IEnumerable<DonHang> cancelled, bool allCancelled)
    {
        // Touch the master on every child cancellation to serialize concurrent cancellations.
        master.SetProperty("KdeCancellation", GuidGenerator.Create().ToString());
        foreach (var child in cancelled)
        {
            await MoveBudgetAsync(child, false);
            var code = child.GetProperty<string>("KdeShopVoucher") ?? master.MaVoucher;
            if (string.IsNullOrEmpty(code) || child.GetProperty<bool>("KdeShopReleased")) continue;
            var shop = await _voucherRepository.FirstOrDefaultAsync(x =>
                x.MaVoucher == code && x.CuaHangId == child.CuaHangId);
            if (shop == null) continue;
            shop.HoanLuot();
            child.SetProperty("KdeShopReleased", true);
            await _voucherRepository.UpdateAsync(shop);
            await _donHangRepository.UpdateAsync(child);
        }
        var platformCode = master.GetProperty<string>("KdePlatformVoucher") ?? master.MaVoucher;
        if (!string.IsNullOrEmpty(platformCode) && KdExpressManager.ReleasePlatformVoucher(master, allCancelled))
        {
            var platform = await _voucherRepository.FirstOrDefaultAsync(x =>
                x.MaVoucher == platformCode && !x.CuaHangId.HasValue);
            if (platform != null)
            {
                platform.HoanLuot();
                await _voucherRepository.UpdateAsync(platform);
            }
        }
        await _donHangTongRepository.UpdateAsync(master);
    }

    /// <summary>
    /// Tạo đơn hàng (tương thích backward API)
    /// </summary>
    public async Task<DonHangDto> CreateAsync(CreateDonHangDto input)
    {
        var masterResult = await TaoDonHangTongAsync(input);
        return masterResult.DonHangCons.First();
    }

    /// <summary>
    /// Thay đổi trạng thái đơn hàng (Duyệt đơn, Đang giao, Hoàn thành, Hủy)
    /// Tự động cập nhật Escrow Wallet (Quyết toán số dư khả dụng hoặc Hoàn tiền)
    /// </summary>
    [Authorize]
    public async Task<DonHangDto> DoiTrangThaiAsync(Guid id, DoiTrangThaiDonHangDto input)
    {
        var query = await _donHangRepository.WithDetailsAsync(x => x.ChiTiet);
        var donHang = await AsyncExecuter.FirstOrDefaultAsync(query.Where(x => x.Id == id));
        if (donHang == null)
        {
            throw new EntityNotFoundException(typeof(DonHang), id);
        }

        // Quyền kiểm tra: Admin sàn hoặc Chủ gian hàng
        var hasAdminPermission = await AuthorizationService.IsGrantedAsync(testtttt88Permissions.DonHangs.EditStatus);
        bool isStoreMember = CurrentUser.Id.HasValue && await IsAuthorizedShopMemberAsync(donHang.CuaHangId, CurrentUser.GetId());

        if (!hasAdminPermission && !isStoreMember)
        {
            throw new BusinessException(testtttt88DomainErrorCodes.KhongCoQuyenTruyCapDonHang);
        }

        var trangThaiCu = donHang.TrangThai;
        var trangThaiMoi = input.TrangThai;

        if (trangThaiCu == DonHang.TrangThaiHoanThanh ||
            trangThaiCu == DonHang.TrangThaiDaHuy ||
            trangThaiCu == DonHang.TrangThaiTraHang)
        {
            throw new UserFriendlyException("Đơn hàng đã hoàn thành, đã hủy hoặc đã trả hàng — không thể chuyển lại trạng thái trước đó!");
        }

        if (trangThaiMoi == DonHang.TrangThaiYeuCauTraHang ||
            trangThaiMoi == DonHang.TrangThaiTraHang ||
            trangThaiMoi == DonHang.TrangThaiTuChoiTraHang)
        {
            throw new UserFriendlyException("Thao tác yêu cầu hoặc xử lý trả hàng phải thực hiện qua quy trình Trả hàng/Hoàn tiền chuyên biệt!");
        }

        if (trangThaiMoi is DonHang.TrangThaiHoanThanh or DonHang.TrangThaiDangGiao ||
            donHang.TrangThai == DonHang.TrangThaiDangGiao)
            throw new UserFriendlyException("Vui lòng xử lý vận đơn qua KDExpress.");
        if (trangThaiMoi != DonHang.TrangThaiDaHuy || trangThaiCu != DonHang.TrangThaiChoXuLy)
            throw new UserFriendlyException("Hãy sử dụng thao tác vận đơn phù hợp.");
        donHang.NguoiXuLy = GetCurrentActorName();
        await ThucHienHuyDonVaHoanKhoAsync(donHang, null);

        await _nhatKyManager.GhiNhanAsync(
            donHang.CuaHangId,
            NhatKyHoatDongShop.DoiTuongDonHang,
            "DoiTrangThai",
            "Cập nhật trạng thái đơn hàng",
            $"Chuyển trạng thái đơn #{donHang.MaDon} từ '{trangThaiCu}' sang '{trangThaiMoi}'.",
            donHang.Id,
            donHang.MaDon
        );

        var shopEntity = donHang.CuaHangId != Guid.Empty ? await _cuaHangRepository.FindAsync(donHang.CuaHangId) : null;
        return MapToDto(donHang, shopEntity, donHang.DonHangTongId.HasValue ? await _donHangTongRepository.FindAsync(donHang.DonHangTongId.Value) : null);
    }

    /// <summary>
    /// Khách hàng (hoặc Shop/Admin) hủy đơn hàng khi đơn còn ở trạng thái Chờ xử lý
    /// </summary>
    [Authorize]
    public async Task<DonHangDto> HuyDonHangAsync(Guid id, HuyDonHangInputDto input)
    {
        var query = await _donHangRepository.WithDetailsAsync(x => x.ChiTiet);
        var donHang = await AsyncExecuter.FirstOrDefaultAsync(query.Where(x => x.Id == id));
        if (donHang == null)
        {
            throw new EntityNotFoundException(typeof(DonHang), id);
        }

        var hasAdminPermission = await AuthorizationService.IsGrantedAsync(testtttt88Permissions.DonHangs.EditStatus);
        bool isStoreMember = CurrentUser.Id.HasValue && await IsAuthorizedShopMemberAsync(donHang.CuaHangId, CurrentUser.GetId());

        bool isBuyerOwner = CurrentUser.Id.HasValue && donHang.NguoiDungId == CurrentUser.Id.Value.ToString();

        if (!hasAdminPermission && !isStoreMember && !isBuyerOwner)
        {
            throw new BusinessException(testtttt88DomainErrorCodes.KhongCoQuyenTruyCapDonHang);
        }

        if (donHang.TrangThai == DonHang.TrangThaiHoanThanh ||
            donHang.TrangThai == DonHang.TrangThaiYeuCauTraHang ||
            donHang.TrangThai == DonHang.TrangThaiTraHang ||
            donHang.TrangThai == DonHang.TrangThaiTuChoiTraHang)
        {
            throw new UserFriendlyException("Đơn hàng đã hoàn thành hoặc đang xử lý trả hàng! Không thể hủy đơn ở trạng thái này.");
        }

        if (donHang.TrangThai is DonHang.TrangThaiDangGiao or DonHang.TrangThaiChoLayHang)
        {
            throw new UserFriendlyException("Đơn hàng đã được shop đóng gói chờ J&T lấy hàng hoặc đang vận chuyển, bạn không thể tự hủy ngang!");
        }

        if (isStoreMember || hasAdminPermission)
        {
            donHang.NguoiXuLy = GetCurrentActorName();
        }

        if (donHang.TrangThai == DonHang.TrangThaiDaHuy)
        {
            var shopAlready = donHang.CuaHangId != Guid.Empty ? await _cuaHangRepository.FindAsync(donHang.CuaHangId) : null;
            return MapToDto(donHang, shopAlready);
        }

        await ThucHienHuyDonVaHoanKhoAsync(donHang, input);
        var shopEntity = donHang.CuaHangId != Guid.Empty ? await _cuaHangRepository.FindAsync(donHang.CuaHangId) : null;
        return MapToDto(donHang, shopEntity, donHang.DonHangTongId.HasValue ? await _donHangTongRepository.FindAsync(donHang.DonHangTongId.Value) : null);
    }

    private async Task ThucHienHuyDonVaHoanKhoAsync(DonHang donHang, HuyDonHangInputDto? input)
    {
        donHang.ChuyenTrangThai(DonHang.TrangThaiDaHuy);

        if (!string.IsNullOrWhiteSpace(input?.LyDoHuy))
        {
            donHang.GhiChu = string.IsNullOrWhiteSpace(donHang.GhiChu)
                ? $"[Lý do hủy: {input.LyDoHuy}]"
                : $"{donHang.GhiChu} | [Lý do hủy: {input.LyDoHuy}]";
        }

        // Hoàn lại tồn kho
        foreach (var item in donHang.ChiTiet)
        {
            var sanPham = await _sanPhamRepository.FindAsync(item.SanPhamId);
            if (sanPham != null)
            {
                sanPham.TangSoLuongTon(item.SoLuong);
                await _sanPhamRepository.UpdateAsync(sanPham);
            }
        }

        // Hủy tiền tạm giữ Escrow của Shop
        if (donHang.CuaHangId != Guid.Empty)
        {
            await _viCuaHangManager.HuyDonTamGiuAsync(
                donHang.CuaHangId,
                donHang.Held(),
                donHang.MaDon
            );

            // Bắn thông báo cho Seller
            await TaoThongBaoAsync(
                ThongBao.DoiTuongSeller,
                null,
                donHang.CuaHangId,
                $"❌ Đơn hàng #{donHang.MaDon} đã bị hủy",
                $"Đơn hàng #{donHang.MaDon} đã bị hủy. Lý do: {input?.LyDoHuy ?? "Khách hàng đổi ý"}. Hàng đã được tự động hoàn lại vào kho.",
                ThongBao.LoaiDonHang,
                "/seller/don-hang"
            );
        }

        // Hoàn tiền 100% khi hủy đơn đã thanh toán online:
        // - Nếu đã kích hoạt Ví KDpay (hoặc thanh toán qua KDpay) -> Hoàn ngay vào Ví KDpay
        // - Nếu trả qua VietQR trực tiếp mà chưa mở Ví KDpay & chọn hoàn về Ngân hàng -> Ghi nhận hoàn STK ngân hàng (không ép mở ví)
        var master = donHang.DonHangTongId.HasValue ? await _donHangTongRepository.FindAsync(donHang.DonHangTongId.Value) : null;
        if (master != null)
        {
            var remaining = await _donHangRepository.AnyAsync(x => x.DonHangTongId == master.Id &&
                x.Id != donHang.Id && x.TrangThai != DonHang.TrangThaiDaHuy);
            await ReleaseVouchersAsync(master, new[] { donHang }, !remaining);
        }
        var daThanhToan = master != null && KdExpressManager.IsPrepaid(master);

        if (daThanhToan && Guid.TryParse(donHang.NguoiDungId, out var buyerGuidRefund) && donHang.TongTien > 0)
        {
            var buyerWallet = await _viKDpayManager.GetWalletOrNullAsync(buyerGuidRefund);
            var chonHoanNganHang = input?.PhuongThucHoanTien == "NganHang" || buyerWallet == null || !buyerWallet.DaKichHoat;
            KdExpressManager.MarkCancellationRefund(donHang, chonHoanNganHang);

            if (chonHoanNganHang)
            {
                var bankInfo = CurrentUser.Id == buyerGuidRefund && !string.IsNullOrWhiteSpace(input?.SoTaiKhoanHoan)
                    ? $"{input.TenNganHangHoan} - STK: {input.SoTaiKhoanHoan} - Chủ TK: {input.TenChuTaiKhoanHoan}"
                    : "Tài khoản ngân hàng đã chuyển khoản";

                donHang.SetProperty("KdeRefundBank", bankInfo);

                await TaoThongBaoAsync(
                    ThongBao.DoiTuongBuyer,
                    buyerGuidRefund,
                    null,
                    $"🏦 Đã ghi nhận hoàn tiền {donHang.TongTien:N0}đ về Ngân hàng",
                    $"Đơn hàng #{donHang.MaDon} đã hủy. Sàn sẽ hoàn trả {donHang.TongTien:N0}đ về ({bankInfo}) trong 1-3 ngày làm việc.",
                    ThongBao.LoaiViTien,
                    "/don-hang-cua-toi"
                );
            }
            else if (buyerWallet != null && buyerWallet.DaKichHoat)
            {
                await _viKDpayManager.HoanTienHuyDonAsync(
                    buyerGuidRefund,
                    donHang.TongTien,
                    donHang.MaDon,
                    input?.LyDoHuy ?? "Khách hàng hủy đơn"
                );

                await TaoThongBaoAsync(
                    ThongBao.DoiTuongBuyer,
                    buyerGuidRefund,
                    null,
                    $"💰 Hoàn tiền thành công: +{donHang.TongTien:N0}đ vào Ví KDpay",
                    $"Đơn hàng #{donHang.MaDon} đã bị hủy. Hệ thống đã hoàn trả 100% số tiền {donHang.TongTien:N0}đ vào Ví KDpay của bạn. Bạn có thể dùng mua sắm ngay lập tức.",
                    ThongBao.LoaiViTien,
                    "/vi-kdpay"
                );
            }
        }
        else if (CurrentUser.Id.HasValue)
        {
            await TaoThongBaoAsync(
                ThongBao.DoiTuongBuyer,
                CurrentUser.Id.Value,
                null,
                $"❌ Hủy thành công đơn hàng #{donHang.MaDon}",
                $"Bạn đã hủy đơn hàng #{donHang.MaDon} thành công. Lý do: {input?.LyDoHuy ?? "Khách hàng đổi ý"}.",
                ThongBao.LoaiDonHang,
                "/don-hang-cua-toi"
            );
        }

        await _donHangRepository.UpdateAsync(donHang);

        await _nhatKyManager.GhiNhanAsync(
            donHang.CuaHangId,
            NhatKyHoatDongShop.DoiTuongDonHang,
            "HuyDon",
            "Hủy đơn & Hoàn tồn kho",
            $"Đơn #{donHang.MaDon} đã bị hủy. Lý do: {input?.LyDoHuy ?? "Không ghi chú"}.",
            donHang.Id,
            donHang.MaDon
        );
    }

    /// <summary>
    /// Khách hàng xác nhận đã nhận được hàng khi đơn ở trạng thái Đang giao -> Hoàn thành đơn & quyết toán Escrow
    /// </summary>
    [Authorize]
    public async Task<DonHangDto> XacNhanDaNhanHangAsync(Guid id)
    {
        var query = await _donHangRepository.WithDetailsAsync(x => x.ChiTiet);
        var donHang = await AsyncExecuter.FirstOrDefaultAsync(query.Where(x => x.Id == id));
        if (donHang == null)
        {
            throw new EntityNotFoundException(typeof(DonHang), id);
        }

        var hasAdminPermission = await AuthorizationService.IsGrantedAsync(testtttt88Permissions.DonHangs.EditStatus);
        bool isBuyerOwner = CurrentUser.Id.HasValue && donHang.NguoiDungId == CurrentUser.Id.Value.ToString();

        if (!hasAdminPermission && !isBuyerOwner)
        {
            throw new BusinessException(testtttt88DomainErrorCodes.KhongCoQuyenTruyCapDonHang);
        }

        if (donHang.TrangThai != DonHang.TrangThaiHoanThanh)
            throw new UserFriendlyException("Nhân viên cần xác nhận giao và thu tiền trước.");



        if (donHang.GetProperty<bool>("KdeBuyerReceived"))
            throw new UserFriendlyException("Đã ghi nhận xác nhận của khách.");
        donHang.SetProperty("KdeBuyerReceived", true);

        // Bắn thông báo cho Buyer: Mời đánh giá
        if (CurrentUser.Id.HasValue)
        {
            await TaoThongBaoAsync(
                ThongBao.DoiTuongBuyer,
                CurrentUser.Id.Value,
                null,
                $"🎉 Giao thành công! Mời đánh giá đơn #{donHang.MaDon}",
                $"Cảm ơn bạn đã xác nhận nhận hàng cho đơn #{donHang.MaDon}. Bạn hãy chia sẻ đánh giá để nhận thêm quà ưu đãi nhé!",
                ThongBao.LoaiDanhGia,
                "/don-hang-cua-toi"
            );
        }

        await _donHangRepository.UpdateAsync(donHang);

        await _nhatKyManager.GhiNhanAsync(
            donHang.CuaHangId,
            NhatKyHoatDongShop.DoiTuongDonHang,
            "KhachXacNhanNhanHang",
            "Khách xác nhận đã nhận hàng",
            $"Khách hàng xác nhận đã nhận đơn #{donHang.MaDon}. ",
            donHang.Id,
            donHang.MaDon,
            roleOverride: NhatKyHoatDongShop.VaiTroKhachHang
        );

        var shopEntity = donHang.CuaHangId != Guid.Empty ? await _cuaHangRepository.FindAsync(donHang.CuaHangId) : null;
        return MapToDto(donHang, shopEntity, donHang.DonHangTongId.HasValue ? await _donHangTongRepository.FindAsync(donHang.DonHangTongId.Value) : null);
    }

    /// <summary>
    /// Khách hàng gửi yêu cầu trả hàng / hoàn tiền cho đơn hàng
    /// </summary>
    [Authorize]
    public async Task<DonHangDto> YeuCauTraHangAsync(Guid id, YeuCauTraHangDto input)
    {
        var query = await _donHangRepository.WithDetailsAsync(x => x.ChiTiet);
        var donHang = await AsyncExecuter.FirstOrDefaultAsync(query.Where(x => x.Id == id));
        if (donHang == null)
        {
            throw new EntityNotFoundException(typeof(DonHang), id);
        }

        var userId = CurrentUser.GetId().ToString();
        if (!string.Equals(donHang.NguoiDungId, userId, StringComparison.OrdinalIgnoreCase))
        {
            throw new UserFriendlyException("Bạn chỉ có thể yêu cầu trả hàng cho đơn hàng của chính mình!");
        }

        if (donHang.TrangThai != DonHang.TrangThaiHoanThanh)
        {
            throw new UserFriendlyException("Chỉ đơn hàng đã nhận mới có thể yêu cầu trả hàng/hoàn tiền!");
        }

        if (donHang.TrangThai == DonHang.TrangThaiHoanThanh)
        {
            var mocHoanThanh = donHang.GetProperty<DateTime?>("KdeDeliveredAt") ?? donHang.LastModificationTime ?? donHang.CreationTime;
            if ((Clock.Now - mocHoanThanh).TotalDays > 7)
            {
                throw new UserFriendlyException("Đã quá thời hạn 7 ngày kể từ khi giao hàng thành công, đơn hàng không còn đủ điều kiện yêu cầu trả hàng/hoàn tiền!");
            }
        }

        donHang.GuiYeuCauTraHang(input.LyDoTraHang, input.GhiChuTraHang, input.HinhAnhTraHang);
        await _donHangRepository.UpdateAsync(donHang);

        await _nhatKyManager.GhiNhanAsync(
            donHang.CuaHangId,
            NhatKyHoatDongShop.DoiTuongDonHang,
            "YeuCauTraHang",
            "Khách gửi yêu cầu trả hàng",
            $"Lý do: '{input.LyDoTraHang}'. Ghi chú: {input.GhiChuTraHang ?? "Không có"}.",
            donHang.Id,
            donHang.MaDon,
            roleOverride: NhatKyHoatDongShop.VaiTroKhachHang
        );

        Guid? bUid = Guid.TryParse(donHang.NguoiDungId, out var bGuidParsed) ? bGuidParsed : null;

        // Thông báo Buyer: Đã ghi nhận yêu cầu hoàn trả
        if (bUid.HasValue)
        {
            await TaoThongBaoAsync(
                ThongBao.DoiTuongBuyer,
                bUid.Value,
                null,
                $"⏳ Đã gửi yêu cầu trả hàng đơn #{donHang.MaDon}",
                $"Yêu cầu hoàn trả với lý do: '{input.LyDoTraHang}' đã được chuyển đến Người bán. Vui lòng chờ phản hồi từ Shop.",
                ThongBao.LoaiHoanTien,
                "/don-hang-cua-toi"
            );
        }

        // Thông báo Seller: Có yêu cầu hoàn trả cần xử lý
        if (donHang.CuaHangId != Guid.Empty)
        {
            await TaoThongBaoAsync(
                ThongBao.DoiTuongSeller,
                null,
                donHang.CuaHangId,
                $"⚠️ Yêu cầu hoàn trả mới cho đơn #{donHang.MaDon}",
                $"Khách hàng vừa gửi yêu cầu hoàn trả cho đơn #{donHang.MaDon}. Lý do: '{input.LyDoTraHang}'. Vui lòng xử lý.",
                ThongBao.LoaiHoanTien,
                "/seller/don-hang"
            );
        }

        var shop = donHang.CuaHangId != Guid.Empty ? await _cuaHangRepository.FindAsync(donHang.CuaHangId) : null;
        return MapToDto(donHang, shop);
    }

    /// <summary>
    /// Chủ shop hoặc Platform Admin phê duyệt hoặc từ chối yêu cầu trả hàng / hoàn tiền
    /// </summary>
    [Authorize]
    public async Task<DonHangDto> XuLyTraHangAsync(Guid id, XuLyTraHangDto input)
    {
        var query = await _donHangRepository.WithDetailsAsync(x => x.ChiTiet);
        var donHang = await AsyncExecuter.FirstOrDefaultAsync(query.Where(x => x.Id == id));
        if (donHang == null)
        {
            throw new EntityNotFoundException(typeof(DonHang), id);
        }

        var hasAdminPermission = await AuthorizationService.IsGrantedAsync(testtttt88Permissions.DonHangs.EditStatus);
        var isStoreMember = CurrentUser.Id.HasValue && donHang.CuaHangId != Guid.Empty &&
                            await IsAuthorizedShopMemberAsync(donHang.CuaHangId, CurrentUser.GetId());

        if (!hasAdminPermission && !isStoreMember)
        {
            throw new BusinessException(testtttt88DomainErrorCodes.KhongCoQuyenTruyCapDonHang);
        }
        donHang.NguoiXuLy = GetCurrentActorName();

        if (donHang.TrangThai != DonHang.TrangThaiYeuCauTraHang)
        {
            throw new UserFriendlyException("Đơn hàng hiện không có yêu cầu trả hàng đang chờ xử lý!");
        }

        var reverse = donHang.GetProperty<bool>("KdeReverse");
        if (input.DongY && !reverse)
        {
            KdExpressManager.StartReverse(donHang, await MasterAsync(donHang));
            if (donHang.Stage() == "REVERSE_READY") await AssignDefaultAsync(donHang);
            await SaveEventAsync(donHang, "REVERSE_APPROVE", "Đã duyệt thu hồi hàng", input.PhanHoi ?? "");
            if (Guid.TryParse(donHang.NguoiDungId, out var buyer))
                await TaoThongBaoAsync(ThongBao.DoiTuongBuyer, buyer, null, $"Thu hồi đơn #{donHang.MaDon}",
                    "Shop đã đồng ý nhận lại hàng. Tiền sẽ hoàn sau khi shop kiểm định kiện hàng.",
                    ThongBao.LoaiHoanTien, "/don-hang-cua-toi");
            return MapToDto(donHang, await _cuaHangRepository.FindAsync(donHang.CuaHangId), await MasterAsync(donHang));
        }
        if (reverse)
        {
            if (!input.DongY) throw new UserFriendlyException("Đơn đang thu hồi, không thể từ chối lại.");
            KdExpressManager.InspectReverse(donHang, input.BanLai);
        }
        donHang.XuLyTraHang(input.DongY, input.PhanHoi);

        if (input.DongY)
        {
            // Hàng hỏng chỉ ghi nhận kiểm định, không tăng tồn bán.
            foreach (var item in donHang.ChiTiet.Where(_ => input.BanLai != false))
            {
                var sanPham = await _sanPhamRepository.FindAsync(item.SanPhamId);
                if (sanPham != null)
                {
                    sanPham.TangSoLuongTon(item.SoLuong);
                    await _sanPhamRepository.UpdateAsync(sanPham);
                }
            }

            // 2. Trừ tiền hoàn trả từ ví Shop (dựa theo đúng trạng thái đã quyết toán hay đang giữ Escrow)
            if (donHang.CuaHangId != Guid.Empty)
            {
                await _viCuaHangManager.HoanTienDonHangAsync(
                    donHang.CuaHangId,
                    donHang.ThucNhanCuaShop,
                    donHang.Held(),
                    donHang.MaDon,
                    daQuyetToan: donHang.DaQuyetToan
                );
            }

            var parent = await MasterAsync(donHang);
            var refundState = KdExpressManager.PrepareRefund(donHang, parent);
            await MoveBudgetAsync(donHang, false);
            if (!Guid.TryParse(donHang.NguoiDungId, out var buyerId))
                throw new UserFriendlyException("Không xác định được người nhận tiền hoàn.");
            if (reverse)
            {
                var officeId = donHang.Office() ?? (await OfficeAsync()).Id;
                await RecordAsync(donHang, officeId, "REFUND", donHang.MaDon, cod: KdExpressManager.IsCod(parent));
            }
            if (refundState == "WALLET_PAID")
                await _viKDpayManager.HoanTienHuyDonAsync(buyerId, donHang.TongTien, donHang.MaDon,
                    $"Hoàn tiền trả hàng: {input.PhanHoi}");
        }

        await _donHangRepository.UpdateAsync(donHang);

        await _nhatKyManager.GhiNhanAsync(
            donHang.CuaHangId,
            NhatKyHoatDongShop.DoiTuongDonHang,
            input.DongY ? "DuyetTraHang" : "TuChoiTraHang",
            input.DongY ? "Chấp thuận trả hàng & hoàn tiền" : "Từ chối yêu cầu trả hàng",
            $"Phản hồi xử lý đơn #{donHang.MaDon}: '{input.PhanHoi}'.",
            donHang.Id,
            donHang.MaDon
        );

        // Thông báo phản hồi hoàn trả cho Buyer
        Guid? bUidProc = Guid.TryParse(donHang.NguoiDungId, out var bGuidProcParsed) ? bGuidProcParsed : null;
        if (bUidProc.HasValue)
        {
            if (input.DongY)
            {
                var daHoanVi = donHang.GetProperty<string>("KdeRefund") == "WALLET_PAID";
                await TaoThongBaoAsync(
                    ThongBao.DoiTuongBuyer,
                    bUidProc.Value,
                    null,
                    daHoanVi
                        ? $"💰 Hoàn tiền trả hàng +{donHang.TongTien:N0}đ vào Ví KDpay (#{donHang.MaDon})"
                        : $"✅ Shop đã chấp thuận yêu cầu hoàn tiền #{donHang.MaDon}",
                    daHoanVi
                        ? $"Yêu cầu trả hàng cho đơn #{donHang.MaDon} đã được Shop đồng ý. Hệ thống đã hoàn trả 100% số tiền {donHang.TongTien:N0}đ vào Ví KDpay của bạn!"
                        : $"Yêu cầu trả hàng cho đơn #{donHang.MaDon} đã được Shop đồng ý hoàn tiền. Phản hồi: '{input.PhanHoi}'.",
                    ThongBao.LoaiHoanTien,
                    daHoanVi ? "/vi-kdpay" : "/don-hang-cua-toi"
                );
            }
            else
            {
                await TaoThongBaoAsync(
                    ThongBao.DoiTuongBuyer,
                    bUidProc.Value,
                    null,
                    $"❌ Yêu cầu trả hàng #{donHang.MaDon} đã bị từ chối",
                    $"Shop đã từ chối yêu cầu trả hàng của bạn. Lý do phản hồi từ Shop: '{input.PhanHoi}'.",
                    ThongBao.LoaiHoanTien,
                    "/don-hang-cua-toi"
                );
            }
        }

        var shopEntity = donHang.CuaHangId != Guid.Empty ? await _cuaHangRepository.FindAsync(donHang.CuaHangId) : null;
        return MapToDto(donHang, shopEntity, donHang.DonHangTongId.HasValue ? await _donHangTongRepository.FindAsync(donHang.DonHangTongId.Value) : null);
    }

    /// <summary>
    /// Duyệt & tạo vận đơn ĐVVC (J&T Express / GHN / VTP) hàng loạt cho Seller (RM-015)
    /// </summary>
    [Authorize]
    public async Task<List<DonHangDto>> TaoVanDonHangLoatAsync(TaoVanDonHangLoatDto input)
    {
        if (input.DonHangIds == null || !input.DonHangIds.Any())
        {
            throw new UserFriendlyException("Vui lòng chọn ít nhất 1 đơn hàng để tạo vận đơn!");
        }

        var shop = await GetAuthorizedShopForCurrentUserAsync();
        var hasAdmin = await AuthorizationService.IsGrantedAsync(testtttt88Permissions.DonHangs.EditStatus);
        if (shop == null && !hasAdmin)
        {
            throw new UserFriendlyException("Bạn không thuộc gian hàng nào đang hoạt động!");
        }

        var lead = await OfficeAsync();
        const string dvvc = "KDExpress";
        const string prefix = "KDE";

        var query = await _donHangRepository.WithDetailsAsync(x => x.ChiTiet);
        var orders = await AsyncExecuter.ToListAsync(query.Where(x => input.DonHangIds.Contains(x.Id)));
        var actorName = GetCurrentActorName();
        var result = new List<DonHangDto>();

        foreach (var dh in orders)
        {
            if (!hasAdmin && shop != null && dh.CuaHangId != shop.Id)
            {
                continue;
            }
            if (dh.TrangThai != DonHang.TrangThaiChoXuLy)
            {
                continue;
            }

            var maVanDon = $"{prefix}{Clock.Now:yyMMdd}{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
            KdExpressManager.CheckPayment(await MasterAsync(dh));
            dh.SetProperty("KdeOffice", lead.Id.ToString());
            dh.GanVanDon(dvvc, maVanDon, actorName);
            await AssignDefaultAsync(dh);
            await _donHangRepository.UpdateAsync(dh);

            await _nhatKyManager.GhiNhanAsync(
                dh.CuaHangId,
                NhatKyHoatDongShop.DoiTuongDonHang,
                "TaoVanDon",
                $"Tạo vận đơn {dvvc}",
                $"Đơn #{dh.MaDon} đã được đẩy sang {dvvc} với mã vận đơn {maVanDon}.",
                dh.Id,
                dh.MaDon
            );

            if (Guid.TryParse(dh.NguoiDungId, out var buyerId))
            {
                await TaoThongBaoAsync(
                    ThongBao.DoiTuongBuyer,
                    buyerId,
                    null,
                    $"📦 Đơn #{dh.MaDon} đã được đóng gói",
                    $"Shop đã bàn giao thông tin đơn hàng cho {dvvc} (Mã vận đơn: {maVanDon}). Chờ shipper đến lấy hàng!",
                    ThongBao.LoaiDonHang,
                    "/don-hang-cua-toi"
                );
            }

            var shopEntity = dh.CuaHangId != Guid.Empty ? await _cuaHangRepository.FindAsync(dh.CuaHangId) : null;
            result.Add(MapToDto(dh, shopEntity));
        }

        if (!result.Any())
        {
            throw new UserFriendlyException("Không có đơn hàng nào ở trạng thái 'Chờ xác nhận' hợp lệ để tạo vận đơn!");
        }

        return result;
    }

    /// <summary>
    /// Web ĐVVC (Lead Bưu Cục) tạo vận đơn từ danh sách Mã đơn hàng (CSV upload)
    /// </summary>
    [Authorize]
    public async Task<List<DonHangDto>> TaoVanDonTuMaDonAsync(TaoVanDonTuMaDonDto input)
    {
        var lead = await _carrierRepo.FirstOrDefaultAsync(x =>
            x.NguoiDungId == CurrentUser.GetId() && x.VaiTro == NhanVienVanChuyen.RoleLead && x.DangHoatDong);
        if (lead == null)
        {
            throw new UserFriendlyException("Chỉ Trưởng Bưu Cục (Lead ĐVVC) mới có quyền nhập file CSV tạo vận đơn!");
        }

        if (input.MaDons == null || !input.MaDons.Any())
        {
            throw new UserFriendlyException("Danh sách mã đơn hàng trống!");
        }

        var cleanCodes = input.MaDons
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x.Trim().TrimStart('#').ToUpperInvariant())
            .Distinct()
            .ToList();

        const string dvvc = "KDExpress";
        const string prefix = "KDE";

        var query = await _donHangRepository.WithDetailsAsync(x => x.ChiTiet);
        var orders = await AsyncExecuter.ToListAsync(query.Where(x => cleanCodes.Contains(x.MaDon)));
        var result = new List<DonHangDto>();

        var masters = await GetMasterOrdersAsync(orders.Select(x => x.DonHangTongId));
        foreach (var dh in orders)
        {
            if (dh.TrangThai != DonHang.TrangThaiChoXuLy)
            {
                continue;
            }

            var maVanDon = $"{prefix}{Clock.Now:yyMMdd}{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
            if (dh.DonHangTongId is not Guid id || !masters.TryGetValue(id, out var master) ||
                !KdExpressManager.CanShip(master)) continue;
            dh.SetProperty("KdeOffice", lead.Id.ToString());
            dh.GanVanDon(dvvc, maVanDon, $"Cổng ĐVVC ({dvvc})");
            await AssignDefaultAsync(dh);
            await _donHangRepository.UpdateAsync(dh);

            await _nhatKyManager.GhiNhanAsync(
                dh.CuaHangId,
                NhatKyHoatDongShop.DoiTuongDonHang,
                "DvvcTiepNhan",
                $"Bưu cục {dvvc} tiếp nhận & cấp Mã VĐ",
                $"Trưởng bưu cục đã lên vận đơn {maVanDon} cho đơn #{dh.MaDon} (từ file CSV / Cổng ĐVVC).",
                dh.Id,
                dh.MaDon
            );

            if (Guid.TryParse(dh.NguoiDungId, out var buyerId))
            {
                await TaoThongBaoAsync(
                    ThongBao.DoiTuongBuyer,
                    buyerId,
                    null,
                    $"📦 Đơn #{dh.MaDon} đã được lên vận đơn {dvvc}",
                    $"Đơn hàng đã được tiếp nhận trên hệ thống {dvvc} (Mã vận đơn: {maVanDon}). Chờ shipper đến lấy hàng!",
                    ThongBao.LoaiDonHang,
                    "/don-hang-cua-toi"
                );
            }

            var shopEntity = dh.CuaHangId != Guid.Empty ? await _cuaHangRepository.FindAsync(dh.CuaHangId) : null;
            result.Add(MapToDto(dh, shopEntity, master));
        }

        return result;
    }

    /// <summary>
    /// Lấy danh sách vận đơn cho Bưu cục Lead / Shipper đã đăng nhập (RM-017)
    /// </summary>
    [Authorize]
    public async Task<List<DonHangDto>> GetShipperOrdersAsync(string? donViVanChuyen = null)
    {
        var userId = CurrentUser.GetId();
        var carrierProfile = await _carrierRepo.FirstOrDefaultAsync(x => x.NguoiDungId == userId && x.DangHoatDong);
        if (carrierProfile == null)
        {
            throw new UserFriendlyException("Chỉ tài khoản Bưu cục / Shipper ĐVVC đang hoạt động mới có quyền truy cập!");
        }

        var query = await _donHangRepository.WithDetailsAsync(x => x.ChiTiet);
        var filtered = query.Where(x => x.MaVanDon != null && x.MaVanDon != "" && (x.DonViVanChuyen == carrierProfile.DonViVanChuyen || x.DonViVanChuyen == "KDExpress"));

        if (carrierProfile.VaiTro == NhanVienVanChuyen.RoleShipper)
        {
            filtered = filtered.Where(x => x.ShipperId == userId);
        }

        var list = (await AsyncExecuter.ToListAsync(filtered.OrderByDescending(x => x.CreationTime)))
            .Where(x => KdExpressManager.BelongsTo(x, carrierProfile)).ToList();
        var masters = await GetMasterOrdersAsync(list.Select(x => x.DonHangTongId));
        var stores = await GetStoresAsync(list.Select(x => x.CuaHangId));
        return list.Select(dh =>
        {
            stores.TryGetValue(dh.CuaHangId, out var shop);
            return MapToDto(dh, shop, masters.GetValueOrDefault(dh.DonHangTongId ?? Guid.Empty), shop?.Ten);
        }).ToList();
    }

    /// <summary>
    /// Shipper quét mã vạch lấy hàng (Pickup Scan) với kiểm tra 4 trạng thái chuẩn
    /// </summary>
    [Authorize]
    public async Task<DonHangDto> QuetLayHangAsync(QuetLayHangDto input)
    {
        var userId = CurrentUser.GetId();
        var carrierProfile = await _carrierRepo.FirstOrDefaultAsync(x => x.NguoiDungId == userId && x.DangHoatDong);
        if (carrierProfile == null)
        {
            throw new UserFriendlyException("Chỉ tài khoản ĐVVC đang hoạt động mới có quyền quét lấy hàng!");
        }
        var cleanTracking = (input.MaVanDon ?? string.Empty).Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(cleanTracking))
        {
            throw new UserFriendlyException("Mã vận đơn không tồn tại trên hệ thống", code: "404");
        }

        var query = await _donHangRepository.WithDetailsAsync(x => x.ChiTiet);
        var donHang = await AsyncExecuter.FirstOrDefaultAsync(query.Where(x => x.MaVanDon == cleanTracking));
        if (donHang == null)
        {
            throw new UserFriendlyException("Mã vận đơn không tồn tại trên hệ thống", code: "404");
        }

        if (donHang.TrangThai == DonHang.TrangThaiDangGiao)
        {
            throw new UserFriendlyException("Đơn hàng này đã được quét lấy trước đó", code: "409");
        }

        if (donHang.TrangThai != DonHang.TrangThaiChoLayHang && donHang.TrangThai != DonHang.TrangThaiChoXuLy)
        {
            throw new UserFriendlyException("Trạng thái đơn không hợp lệ để lấy hàng", code: "400");
        }

        KdExpressManager.PickUp(donHang, carrierProfile, await MasterAsync(donHang), Clock.Now);
        await SaveProofAsync(donHang, true, input.AnhLay);
        await _donHangRepository.UpdateAsync(donHang);

        await _nhatKyManager.GhiNhanAsync(
            donHang.CuaHangId,
            NhatKyHoatDongShop.DoiTuongDonHang,
            "ShipperLayHang",
            $"Shipper {donHang.DonViVanChuyen ?? "KDExpress"} quét lấy hàng",
            $"Shipper {carrierProfile.HoTen} đã quét mã vạch lấy kiện hàng {donHang.MaVanDon} của đơn #{donHang.MaDon}.",
            donHang.Id,
            donHang.MaDon
        );

        if (Guid.TryParse(donHang.NguoiDungId, out var buyerId))
        {
            await TaoThongBaoAsync(
                ThongBao.DoiTuongBuyer,
                buyerId,
                null,
                $"🚚 Shipper {donHang.DonViVanChuyen ?? "KDExpress"} đã lấy đơn #{donHang.MaDon}",
                $"Shipper đã quét lấy kiện hàng (Mã vận đơn: {donHang.MaVanDon}) và đang đưa về bưu cục!",
                ThongBao.LoaiDonHang,
                "/don-hang-cua-toi"
            );
        }

        var shopEntity = donHang.CuaHangId != Guid.Empty ? await _cuaHangRepository.FindAsync(donHang.CuaHangId) : null;
        return MapToDto(donHang, shopEntity, donHang.DonHangTongId.HasValue ? await _donHangTongRepository.FindAsync(donHang.DonHangTongId.Value) : null);
    }

    /// <summary>
    /// Shipper nộp tiền mặt COD đã thu hộ về Bưu cục cuối ngày
    /// </summary>
    [Authorize]
    public async Task<int> NopTienCodAsync(NopTienCodDto input)
    {
        var carrierProfile = await _carrierRepo.FirstOrDefaultAsync(x => x.NguoiDungId == CurrentUser.GetId() && x.DangHoatDong);
        if (carrierProfile == null)
        {
            throw new UserFriendlyException("Chỉ tài khoản ĐVVC đang hoạt động mới có quyền nộp/đối soát COD!");
        }
        var ids = input.DonHangIds.Distinct().ToList();
        var orders = await _donHangRepository.GetListAsync(x => ids.Contains(x.Id));
        if (ids.Count == 0 || ids.Count != orders.Count) throw new UserFriendlyException("Kiểm tra danh sách đơn.");
        var receipt = $"COD-{GuidGenerator.Create():N}";
        foreach (var dh in orders)
        {
            KdExpressManager.Submit(dh, carrierProfile, await MasterAsync(dh), receipt);
            if (!await _soVanChuyen.AnyAsync(x => x.DonHangId == dh.Id && x.Loai == "DELIVERED"))
                await RecordAsync(dh, carrierProfile.LeadId!.Value, "OPENING_COD", receipt);
            await RecordAsync(dh, carrierProfile.LeadId!.Value, "SUBMIT", receipt);
            await SaveEventAsync(dh, "PhieuCod", "Đã lập phiếu nộp COD", receipt);
        }
        return orders.Count;
    }

    private async Task AssignDefaultAsync(DonHang order)
    {
        if (order.Office() is not Guid officeId) return;
        var office = await _carrierRepo.GetAsync(officeId);
        if (office.Duty() != "OFFICE") return;
        var staff = await _carrierRepo.GetListAsync(x => x.LeadId == officeId && x.DangHoatDong);
        KdExpressManager.AssignDefault(order, office, staff.ToArray());
    }

    private async Task<DonHangTong> MasterAsync(DonHang d)
        => d.DonHangTongId is Guid id ? await _donHangTongRepository.GetAsync(id)
            : throw new UserFriendlyException("Thiếu chứng từ thanh toán đơn tổng.");

    private async Task SaveEventAsync(DonHang d, string code, string title, string detail)
    {
        await _donHangRepository.UpdateAsync(d);
        await _nhatKyManager.GhiNhanAsync(d.CuaHangId, NhatKyHoatDongShop.DoiTuongDonHang,
            code, title, detail, d.Id, d.MaDon);
    }

    [Authorize]
    public async Task<List<ButToanDto>> GetBienNhanCodAsync(Guid donHangId)
    {
        var user = CurrentUser.GetId();
        var actor = await _carrierRepo.FirstOrDefaultAsync(x => x.NguoiDungId == user && x.DangHoatDong);
        if (actor == null) throw new UserFriendlyException("Cần tài khoản vận chuyển.");
        var query = (await _soVanChuyen.GetQueryableAsync()).Where(x =>
            x.DonHangId == donHangId && (x.Loai == "SUBMIT" || x.Loai == "RECEIVE" || x.Loai == "EXCESS" || x.Loai == "EXCESS_RETURN"));
        if (actor.VaiTro == NhanVienVanChuyen.RoleLead)
            query = query.Where(x => x.BuuCucId == actor.Id);
        else if (actor.VaiTro == NhanVienVanChuyen.RoleShipper && actor.LeadId.HasValue)
            query = query.Where(x => x.BuuCucId == actor.LeadId && x.ShipperId == user);
        else throw new UserFriendlyException("Không có quyền xem biên nhận.");
        var rows = await AsyncExecuter.ToListAsync(query.OrderBy(x => x.CreationTime).ThenBy(x => x.Id));
        return rows.Select(x => ObjectMapper.Map<ButToanVanChuyen, ButToanDto>(x)).ToList();
    }

    [Authorize]
    public async Task<List<ButToanDto>> GetSoVanChuyenAsync()
    {
        var query = await _soVanChuyen.GetQueryableAsync();
        if (!CurrentUser.IsInRole("admin"))
        {
            var office = await OfficeAsync(true);
            query = query.Where(x => x.BuuCucId == office.Id && x.Loai != "SHOP_RETURN_FEE" && x.Loai != "DRAFT" && x.Loai != "DISPUTE" &&
                x.Loai != "APPROVE" && x.Loai != "VOID" && (x.Loai != "PAY" || x.QuyCod != 0 || x.Cuoc != 0));
        }
        var entries = await AsyncExecuter.ToListAsync(query.OrderByDescending(x => x.CreationTime));
        var stores = await GetStoresAsync(entries.Select(x => x.CuaHangId));
        return entries.Select(x =>
        {
            var row = ObjectMapper.Map<ButToanVanChuyen, ButToanDto>(x);
            if (!CurrentUser.IsInRole("admin"))
            {
                row.TaiTro = row.HoaHong = row.TraTruoc = 0;
                if (x.Loai is not ("LOSS" or "LOSS_STOCK")) row.TienShop = 0;
            }
            row.ChuyenSan = x.PlatformTransfer();
            row.TenShop = stores.GetValueOrDefault(x.CuaHangId)?.Ten;
            return row;
        }).ToList();
    }

    [Authorize]
    public async Task<List<ButToanDto>> GetSoDoiSoatShopAsync()
    {
        var owner = CurrentUser.GetId();
        var shops = await _cuaHangRepository.GetListAsync(x => x.ChuSoHuuId == owner);
        if (shops.Count == 0) throw new UserFriendlyException("Chỉ chủ shop được xem sổ đối soát.");
        var ids = shops.Select(s => s.Id).ToList();
        var names = shops.ToDictionary(s => s.Id, s => s.Ten);
        var rows = await _soVanChuyen.GetListAsync(x => ids.Contains(x.CuaHangId) &&
            (x.Loai == "PAY" || x.Loai == "REFUND" || x.Loai == "LOSS" || x.Loai == "LOSS_STOCK" || x.Loai == "SHOP_RETURN_FEE" || x.Loai == "RETURN_FEE"));
        return rows.OrderByDescending(x => x.CreationTime).Select(x => new ButToanDto
        {
            Id = x.Id, CuaHangId = x.CuaHangId, TenShop = names[x.CuaHangId],
            DonHangId = x.DonHangId, MaDon = x.MaDon, CreationTime = x.CreationTime,
            Loai = x.Loai, ChungTu = x.ChungTu, TienShop = x.TienShop, HoaHong = x.HoaHong
        }).ToList();
    }

    [Authorize]
    public async Task<List<DonHangDto>> GetBangKeAsync(string phien)
    {
        if (string.IsNullOrWhiteSpace(phien) || !phien.StartsWith("DS-") ||
            !Guid.TryParseExact(phien[3..], "N", out var id))
            throw new UserFriendlyException("Mã phiên không hợp lệ.");
        var batch = await _phien.GetAsync(id);
        if (!CurrentUser.IsInRole("admin") && !await _cuaHangRepository.AnyAsync(s => s.Id == batch.CuaHangId && s.ChuSoHuuId == CurrentUser.GetId()))
            throw new UserFriendlyException("Không có quyền xem bảng kê này.");
        var lines = await _soVanChuyen.GetListAsync(x => x.ChungTu == phien && x.Loai == "DRAFT");
        var ids = lines.Select(x => x.DonHangId).ToList();
        var orders = await _donHangRepository.GetListAsync(x => ids.Contains(x.Id) && x.CuaHangId == batch.CuaHangId);
        return orders.Select(x => new DonHangDto
        {
            Id = x.Id, MaDon = x.MaDon, CuaHangId = x.CuaHangId, MaVanDon = x.MaVanDon,
            TienHang = x.TienHang, TienHoaHongSan = x.TienHoaHongSan,
            PhiVanChuyen = x.PhiVanChuyen, ThucNhanCuaShop = x.ThucNhanCuaShop,
            TaiTroExpress = x.GetProperty<decimal>("KdeExpressFunding"),
            TaiTroSan = x.GetProperty<decimal>("KdeSubsidy") - x.GetProperty<decimal>("KdeExpressFunding"), TongTien = x.TongTien,
            TinhTrangDoiSoat = batch.TrangThai, PhienDoiSoat = phien
        }).ToList();
    }

    private Task RecordAsync(DonHang dh, Guid office, string action, string reference,
        decimal received = 0, bool cod = false, Guid? driver = null)
        => _soVanChuyen.InsertAsync(new ButToanVanChuyen(GuidGenerator.Create(), dh, office,
            CurrentUser.GetId(), action, reference, received, cod, driver));

    private async Task<int> ReconcileAsync(DieuPhoiDto input, List<DonHang> orders)
    {
        var action = input.ThaoTac;
        var shop = orders[0].CuaHangId;
        var office = await OfficeAsync();
        var masterOrders = await GetMasterOrdersAsync(orders.Select(x => x.DonHangTongId));
        if (!await _cuaHangRepository.AnyAsync(x => x.Id == shop && x.ChuSoHuuId == CurrentUser.GetId()))
            throw new UserFriendlyException("Chỉ chủ shop được đối soát doanh thu với sàn.");

        foreach (var d in orders)
        {
            KdExpressManager.RequireCarrier(d, office, true);
            if (action != "VOID")
            {
                if (!masterOrders.TryGetValue(d.DonHangTongId ?? Guid.Empty, out var master))
                    throw new UserFriendlyException("Đơn thiếu thông tin thanh toán.");
                KdExpressManager.CheckSettlement(d, office, master);
                if (action == "DRAFT" && !d.CarrierCleared())
                    throw new UserFriendlyException("Chờ KDExpress chốt vận chuyển với sàn.");
            }
        }

        PhienDoiSoat batch;
        if (action == "DRAFT")
        {
            batch = new PhienDoiSoat(GuidGenerator.Create(), office.Id, orders.ToArray());
            await _phien.InsertAsync(batch);
        }
        else
        {
            if (input.Phien == null || !input.Phien.StartsWith("DS-") ||
                !Guid.TryParseExact(input.Phien[3..], "N", out var batchId))
                throw new UserFriendlyException("Thiếu mã phiên hợp lệ.");
            batch = await _phien.GetAsync(batchId);
            if (batch.BuuCucId != office.Id || batch.CuaHangId != shop)
                throw new UserFriendlyException("Phiên không thuộc đơn vị này.");
            batch.Change(action, orders.ToArray(), input.LyDo);
            if (action == "APPROVE")
            {
                foreach (var order in orders)
                    await RecordAsync(order, office.Id, "APPROVE", batch.Ma());
                batch.Change("PAY", orders.ToArray(), null);
                action = "PAY";
            }
            await _phien.UpdateAsync(batch);
        }

        foreach (var d in orders)
        {
            if (action == "PAY")
            {
                var master = masterOrders[d.DonHangTongId!.Value];
                await MoveBudgetAsync(d, true);
                KdExpressManager.Settle(d, office, master, batch.Ma());
                await _viCuaHangManager.QuyetToanDonHangAsync(d.CuaHangId, d.ThucNhanCuaShop, d.Held(), d.MaDon);
                await RecordAsync(d, office.Id, action, batch.Ma(), cod: KdExpressManager.IsCod(master));
            }
            else await RecordAsync(d, office.Id, action, batch.Ma());
            await SaveEventAsync(d, action, "Đối soát " + batch.TrangThai,
                $"{batch.Ma()} • Shop {d.ThucNhanCuaShop:N0}đ • Cước {d.PhiVanChuyen:N0}đ • Hoa hồng {d.TienHoaHongSan:N0}đ. {input.LyDo}");
        }
        await TaoThongBaoAsync(ThongBao.DoiTuongSeller, null, shop, "Đối soát doanh thu với sàn",
            $"{batch.Ma()} • {batch.TrangThai} • {batch.TienShop:N0}đ", ThongBao.LoaiViTien, "/seller/don-hang");
        return orders.Count;
    }

    [Authorize]
    public async Task<int> DieuPhoiAsync(DieuPhoiDto input)
    {
        if (input.ThaoTac is "APPROVE" or "DISPUTE" or "VOID" or "PAY" &&
            input.Phien != null && input.Phien.StartsWith("DS-") && Guid.TryParseExact(input.Phien[3..], "N", out var id))
        {
            var batch = await _phien.GetAsync(id);
            var draft = await _soVanChuyen.GetListAsync(x => x.ChungTu == input.Phien && x.Loai == "DRAFT");
            if (draft.Count != batch.SoDon || !draft.Any(x => input.DonHangIds.Contains(x.DonHangId)))
                throw new UserFriendlyException("Đơn không thuộc phiên đã chọn.");
            input.DonHangIds = draft.Select(x => x.DonHangId).ToList();
        }
        var ids = input.DonHangIds.Distinct().ToList();
        if (input.ThaoTac is "CARRIER_CLEAR" or "FEE_SHOP" or "FEE_PLATFORM" or "FEE_EXPRESS" or "DRAFT" or "APPROVE" or "DISPUTE" or "PAY" or "VOID")
            foreach (var key in ids.OrderBy(x => x)) await _postingLock.AcquireAsync(key);
        if (ids.Count == 1 && input.ThaoTac is "RECEIVE" or "RECEIVE_EXTRA" or "LOSS_RECEIVE" or "CANCEL_REFUND" or "REFUND_CONFIRM")
            await _postingLock.AcquireAsync(ids[0]);
        var orders = await AsyncExecuter.ToListAsync((await _donHangRepository.WithDetailsAsync(x => x.ChiTiet))
            .Where(x => ids.Contains(x.Id)).OrderBy(x => x.Id));
        var reconcile = input.ThaoTac is "DRAFT" or "APPROVE" or "DISPUTE" or "VOID" or "PAY";
        if (orders.Count == 0 || orders.Count != ids.Count ||
            (orders.Count > 1 && (!reconcile || orders.Select(x => x.CuaHangId).Distinct().Count() != 1)))
            throw new UserFriendlyException("Chỉ đối soát theo từng shop.");
        var actor = await _carrierRepo.FirstOrDefaultAsync(x => x.NguoiDungId == CurrentUser.GetId() && x.DangHoatDong);
        if (reconcile) return await ReconcileAsync(input, orders);
        if (input.ThaoTac == "CARRIER_CLEAR")
        {
            var office = await OfficeAsync(true);
            var order = orders.Single();
            var master = await MasterAsync(order);
            KdExpressManager.ClearCarrier(order, office, master);
            var reference = $"VC-{order.Id:N}";
            await RecordAsync(order, office.Id, "CARRIER_CLEAR", reference, cod: KdExpressManager.IsCod(master));
            await SaveEventAsync(order, "CARRIER_CLEAR", "KDExpress đã đối soát với sàn", reference);
            return 1;
        }
        foreach (var dh in orders)
        {
            if (input.ThaoTac == "FEE_SHOP")
            {
                if (!CurrentUser.IsInRole("admin"))
                    throw new UserFriendlyException("Chỉ sàn được phân bổ phí hoàn cho shop.");
                var fee = KdExpressManager.RecoverReturnFee(dh);
                var officeId = dh.Office() ?? (await OfficeAsync()).Id;
                const string reason = "Shop gửi sai hàng, sàn thu lại phí hoàn đã trả KDExpress";
                await _viCuaHangManager.ThuPhiHoanAsync(dh.CuaHangId, fee, dh.MaDon, reason);
                await RecordAsync(dh, officeId, "SHOP_RETURN_FEE", dh.MaDon, fee);
                await SaveEventAsync(dh, "SHOP_RETURN_FEE", "Sàn thu lại phí hoàn", reason);
                await TaoThongBaoAsync(ThongBao.DoiTuongSeller, null, dh.CuaHangId,
                    $"Phí hoàn đơn #{dh.MaDon}", $"{reason} · {fee:N0}đ", ThongBao.LoaiViTien, "/seller/vi-tien");
                continue;
            }
            if (input.ThaoTac == "CANCEL_REFUND")
            {
                if (!CurrentUser.IsInRole("admin"))
                    throw new UserFriendlyException("Chỉ quản trị viên được xác nhận hoàn đơn hủy.");
                KdExpressManager.ConfirmCancellationRefund(dh, input.SoTien, CurrentUser.GetId());
                var receipt = $"HT-{GuidGenerator.Create():N}";
                dh.SetProperty("KdeRefundReceipt", receipt);
                await SaveEventAsync(dh, "BANK_PAID", "Đã hoàn chuyển khoản cho đơn hủy", $"{receipt} • {dh.TongTien:N0}đ");
                if (Guid.TryParse(dh.NguoiDungId, out var recipient))
                    await TaoThongBaoAsync(ThongBao.DoiTuongBuyer, recipient, null,
                        $"Hoàn đơn #{dh.MaDon}", $"Đã xác nhận hoàn {dh.TongTien:N0}đ. Mã {receipt}.",
                        ThongBao.LoaiHoanTien, "/don-hang-cua-toi");
                continue;
            }
            if (input.ThaoTac == "RETURN_ACCEPT")
            {
                if (dh.TrangThai != DonHang.TrangThaiDangGiao || dh.Stage() != "RETURN_WAIT" || !await IsAuthorizedShopMemberAsync(dh.CuaHangId, CurrentUser.GetId()))
                    throw new UserFriendlyException("Shop chưa thể nhận kiện này.");
                dh.CheckIncident();
                dh.SetProperty("KdeStage", "RETURNED");
                await ThucHienHuyDonVaHoanKhoAsync(dh, new HuyDonHangInputDto { LyDoHuy = "Đã trả hàng về shop" });
                await SaveEventAsync(dh, "RETURN_ACCEPT", "Shop đã nhận lại hàng", dh.MaDon);
                continue;
            }
            if (actor == null) throw new UserFriendlyException("Cần tài khoản vận chuyển.");
            if (input.ThaoTac == "PICKUP_FAILED")
            {
                var reason = KdExpressManager.ReportPickupFailure(dh, actor, input.LyDo);
                await SaveEventAsync(dh, "PICKUP_FAILED", "Chưa lấy được hàng", reason);
                await TaoThongBaoAsync(ThongBao.DoiTuongSeller, null, dh.CuaHangId,
                    $"Chưa lấy được đơn #{dh.MaDon}", reason, ThongBao.LoaiDonHang, "/seller/don-hang");
                continue;
            }
            if (input.ThaoTac == "LOSS_RECEIVE")
            {
                KdExpressManager.ReceiveLoss(dh, actor, input.SoTien);
                var receipt = $"BT-{GuidGenerator.Create():N}";
                await RecordAsync(dh, actor.Id, "LOSS_RECEIVE", receipt, input.SoTien);
                await SaveEventAsync(dh, "LOSS_RECEIVE", $"Đã thu bồi thường {input.SoTien:N0} đ", receipt);
                continue;
            }
            if (input.ThaoTac == "LOSS")
            {
                var parent = await MasterAsync(dh);
                var reverse = dh.TrangThai == DonHang.TrangThaiYeuCauTraHang;
                var inStock = dh.OfficeCustody();
                var amount = KdExpressManager.ConfirmLoss(dh, actor, parent, input.LyDo);
                if (!Guid.TryParse(dh.NguoiDungId, out var customer))
                    throw new UserFriendlyException("Không xác định được khách hàng.");
                var reference = $"BT-{GuidGenerator.Create():N}";
                if (reverse)
                {
                    await MoveBudgetAsync(dh, false);
                    await _viCuaHangManager.HoanTienDonHangAsync(dh.CuaHangId, dh.ThucNhanCuaShop,
                        dh.Held(), dh.MaDon, dh.DaQuyetToan);
                    await RecordAsync(dh, actor.Id, "REFUND", reference, cod: KdExpressManager.IsCod(parent));
                }
                else
                {
                    var remaining = await _donHangRepository.AnyAsync(x => x.DonHangTongId == parent.Id &&
                        x.Id != dh.Id && x.TrangThai != DonHang.TrangThaiDaHuy);
                    await ReleaseVouchersAsync(parent, new[] { dh }, !remaining);
                    await _viCuaHangManager.HuyDonTamGiuAsync(dh.CuaHangId, dh.Held(), dh.MaDon);
                }
                await _viCuaHangManager.BoiThuongAsync(dh.CuaHangId, amount, dh.MaDon, reference);
                var refund = dh.GetProperty<string>("KdeRefund");
                if (refund == "WALLET_PAID")
                    await _viKDpayManager.HoanTienHuyDonAsync(customer, dh.TongTien, dh.MaDon, "Thất lạc kiện hàng");
                await RecordAsync(dh, actor.Id, inStock ? "LOSS_STOCK" : "LOSS", reference);
                await SaveEventAsync(dh, "LOSS", "KDExpress xác nhận thất lạc kiện", $"{reference} • {input.LyDo}");
                await TaoThongBaoAsync(ThongBao.DoiTuongSeller, null, dh.CuaHangId,
                    $"Bồi thường đơn #{dh.MaDon}", $"KDExpress ghi có {amount:N0}đ. Mã {reference}.",
                    ThongBao.LoaiViTien, "/seller/don-hang");
                await TaoThongBaoAsync(ThongBao.DoiTuongBuyer, customer, null,
                    $"Thất lạc đơn #{dh.MaDon}", refund switch
                    {
                        "ZERO" => "Bạn không cần thanh toán.",
                        "WALLET_PAID" => "Đã hoàn tiền vào KDpay.",
                        "CASH_PENDING" => "Đang chờ hoàn tiền mặt.",
                        _ => "Đang chờ hoàn qua ngân hàng."
                    }, ThongBao.LoaiHoanTien, "/don-hang-cua-toi");
            }
            else if (input.ThaoTac is "FEE_PLATFORM" or "FEE_EXPRESS")
            {
                var payer = input.ThaoTac.Substring(4);
                var fee = KdExpressManager.ChargeReturn(dh, actor, payer, input.LyDo);
                await RecordAsync(dh, actor.Id, "RETURN_FEE", $"PH-{GuidGenerator.Create():N}");
                var detail = $"{payer} • {fee:N0}đ • {input.LyDo}";
                await SaveEventAsync(dh, "RETURN_FEE", "Xác nhận phí chuyển hoàn", detail);
                await TaoThongBaoAsync(ThongBao.DoiTuongSeller, null, dh.CuaHangId,
                    $"Phí hoàn đơn #{dh.MaDon}", detail, ThongBao.LoaiViTien, "/seller/don-hang");
            }
            else if (input.ThaoTac is "HOLD" or "RESOLVE")
            {
                var resolve = input.ThaoTac == "RESOLVE";
                KdExpressManager.Incident(dh, actor, resolve, input.LyDo);
                await RecordAsync(dh, actor.Id, input.ThaoTac, $"BB-{GuidGenerator.Create():N}");
                await SaveEventAsync(dh, input.ThaoTac, resolve ? "Đã xử lý ngoại lệ" : "Tạm giữ vì ngoại lệ", input.LyDo!);
                await TaoThongBaoAsync(ThongBao.DoiTuongSeller, null, dh.CuaHangId,
                    $"Biên bản đơn #{dh.MaDon}", input.LyDo!, ThongBao.LoaiDonHang, "/seller/don-hang");
            }
            else if (input.ThaoTac == "REFUND_CONFIRM")
            {
                var state = KdExpressManager.ConfirmRefund(dh, actor);
                var reference = $"HT-{GuidGenerator.Create():N}";
                await RecordAsync(dh, actor.Id, state, reference);
                await SaveEventAsync(dh, state, "Đã xác nhận chi hoàn", reference);
                if (Guid.TryParse(dh.NguoiDungId, out var recipient))
                    await TaoThongBaoAsync(ThongBao.DoiTuongBuyer, recipient, null,
                        $"Hoàn tiền đơn #{dh.MaDon}", $"KDExpress đã xác nhận hoàn {dh.TongTien:N0}đ. Mã {reference}.",
                        ThongBao.LoaiHoanTien, "/don-hang-cua-toi");
            }
            else if (input.ThaoTac == "EXCESS_RETURN")
            {
                var excess = KdExpressManager.ReleaseSurplus(dh, actor, input.SoTien);
                if (!Guid.TryParse(dh.GetProperty<string>("KdeDepositor"), out var depositor) || input.PhieuCod != dh.Receipt())
                    throw new UserFriendlyException("Không khớp người nộp hoặc phiếu.");
                await RecordAsync(dh, actor.Id, "EXCESS_RETURN", dh.Receipt()!, excess, driver: depositor);
                await SaveEventAsync(dh, "EXCESS_RETURN", "Đã trả tiền thừa cho người nộp", dh.Receipt()!);
            }
            else if (input.ThaoTac is "RECEIVE" or "RECEIVE_EXTRA")
            {
                KdExpressManager.RequireCarrier(dh, actor, true);
                if (dh.Receipt() == null || dh.Receipt() != input.PhieuCod)
                    throw new UserFriendlyException("Kiểm tra lại mã phiếu.");
                if (input.DaNhan != dh.Collected())
                {
                    if (input.DaNhan >= 0 && input.SoTien > 0 && input.SoTien <= dh.Collected() - input.DaNhan)
                    {
                        var key = ButToanVanChuyen.ReceiptKey(input.DaNhan + input.SoTien);
                        var previous = await _soVanChuyen.FirstOrDefaultAsync(x => x.DonHangId == dh.Id && x.Khoa == key);
                        if (previous?.MatchesPayment(dh, actor, input.DaNhan, input.SoTien) == true)
                            return 0;
                    }
                    throw new UserFriendlyException("Phiếu đã thay đổi, vui lòng tải lại.");
                }
                var depositor = dh.ShipperId;
                var extra = input.ThaoTac == "RECEIVE_EXTRA" ? KdExpressManager.HoldSurplus(dh, actor, input.SoTien) : 0;
                var applied = input.SoTien - extra;
                KdExpressManager.Receive(dh, actor, await MasterAsync(dh), applied, Clock.Now);
                if (dh.Stage() == "REVERSE_READY") await AssignDefaultAsync(dh);
                await RecordAsync(dh, actor.Id, "RECEIVE", dh.Receipt()!, applied, driver: depositor);
                if (extra > 0) await RecordAsync(dh, actor.Id, "EXCESS", dh.Receipt()!, extra, driver: depositor);
                await SaveEventAsync(dh, "NhanCod", "Bưu cục nhận COD", $"{dh.Receipt()} • +{input.SoTien:N0}đ");
            }
            else
            {
                if (input.ThaoTac is not ("HAND_IN" or "DISPATCH" or "DISPATCH_RETURN" or "IN" or "OUT" or "RETURN_IN" or "RETURN_OUT" or "RETURN_HANDOFF" or "REVERSE_PICK" or "RETURN_RETRY"))
                    throw new UserFriendlyException("Thao tác không được hỗ trợ.");
                if (input.ThaoTac is "DISPATCH" or "DISPATCH_RETURN") await AssignDefaultAsync(dh);
                var driver = dh.ShipperId;
                var title = KdExpressManager.Move(dh, actor, input.ThaoTac);
                if (input.ThaoTac is "IN" or "RETURN_IN")
                {
                    dh.SetProperty("KdeStockAt", Clock.Now);
                }
                await RecordAsync(dh, actor.LeadId ?? actor.Id, input.ThaoTac, $"KHO-{GuidGenerator.Create():N}", driver: driver);
                await SaveEventAsync(dh, input.ThaoTac, title, dh.MaVanDon ?? dh.MaDon);
            }
        }
        return orders.Count;
    }

    /// <summary>
    /// Tiếp nhận Webhook trạng thái vận chuyển từ J&T / ĐVVC hoặc App Shipper (RM-017)
    /// </summary>
    [Authorize]
    public async Task<DonHangDto> XuLyWebhookVanChuyenAsync(WebhookVanChuyenDto input)
    {
        var carrierProfile = await _carrierRepo.FirstOrDefaultAsync(x => x.NguoiDungId == CurrentUser.GetId() && x.DangHoatDong);
        if (carrierProfile == null)
        {
            throw new UserFriendlyException("Chỉ tài khoản ĐVVC đang hoạt động mới có quyền cập nhật trạng thái vận chuyển!");
        }
        if (string.IsNullOrWhiteSpace(input.MaVanDon))
        {
            throw new UserFriendlyException("Vui lòng nhập Mã vận đơn!");
        }

        var cleanTracking = input.MaVanDon.Trim().ToUpperInvariant();
        var query = await _donHangRepository.WithDetailsAsync(x => x.ChiTiet);
        var donHang = await AsyncExecuter.FirstOrDefaultAsync(query.Where(x => x.MaVanDon == cleanTracking));
        if (donHang == null)
        {
            throw new UserFriendlyException($"Không tìm thấy đơn hàng nào có mã vận đơn '{cleanTracking}'!");
        }

        var suKien = (input.SuKien ?? string.Empty).Trim().ToUpperInvariant();
        Guid? buyerId = Guid.TryParse(donHang.NguoiDungId, out var bId) ? bId : null;

        var parent = await MasterAsync(donHang);
        KdExpressManager.CheckPayment(parent);
        if (suKien is "DELIVERED" or "RETRY_DELIVERY" or "DELIVERY_FAILED")
            KdExpressManager.Move(donHang, carrierProfile, suKien);
        if (suKien == "RETRY_DELIVERY" && donHang.Stage() == "RETURN")
            suKien = "DELIVERY_FAILED";
        if (suKien == "PICKED_UP")
        {
            if (donHang.TrangThai != DonHang.TrangThaiChoLayHang && donHang.TrangThai != DonHang.TrangThaiChoXuLy)
            {
                throw new UserFriendlyException($"Đơn hàng #{donHang.MaDon} đang ở trạng thái '{donHang.TrangThai}', không thể cập nhật Đã lấy hàng!");
            }
            KdExpressManager.PickUp(donHang, carrierProfile, parent, Clock.Now);
            await _donHangRepository.UpdateAsync(donHang);

            await _nhatKyManager.GhiNhanAsync(
                donHang.CuaHangId,
                NhatKyHoatDongShop.DoiTuongDonHang,
                "ShipperLayHang",
                $"ĐVVC {donHang.DonViVanChuyen ?? "KDExpress"} đã lấy hàng",
                $"Kiện hàng {donHang.MaVanDon} (đơn #{donHang.MaDon}) đã được nhận để đi giao.",
                donHang.Id,
                donHang.MaDon
            );

            if (buyerId.HasValue)
            {
                await TaoThongBaoAsync(
                    ThongBao.DoiTuongBuyer,
                    buyerId.Value,
                    null,
                    $"🚚 Shipper {donHang.DonViVanChuyen ?? "J&T"} đã lấy đơn #{donHang.MaDon}",
                    $"Shipper đã lấy kiện hàng (Mã vận đơn: {donHang.MaVanDon}) và đang đưa về bưu cục!",
                    ThongBao.LoaiDonHang,
                    "/don-hang-cua-toi"
                );
            }
        }
        else if (suKien == "DELIVERED")
        {
            if (donHang.TrangThai != DonHang.TrangThaiDangGiao)
            {
                throw new UserFriendlyException("Đơn hàng phải ở trạng thái 'Đang giao' mới có thể xác nhận giao thành công!");
            }
            donHang.ChuyenTrangThai(DonHang.TrangThaiHoanThanh);
            donHang.SetProperty("KdeDeliveredAt", Clock.Now);
            await RecordAsync(donHang, carrierProfile.LeadId!.Value, "DELIVERED", donHang.MaVanDon!,
                cod: KdExpressManager.IsCod(parent));
            if (!string.IsNullOrWhiteSpace(input.GhiChu))
            {
                donHang.GhiChuVanChuyen = input.GhiChu.Trim();
            }
            await SaveProofAsync(donHang, false, input.AnhPOD);
            await TaoThongBaoAsync(ThongBao.DoiTuongSeller, null, donHang.CuaHangId,
                $"Đã giao đơn #{donHang.MaDon}", "Đang chờ đối soát.", ThongBao.LoaiDonHang, "/seller/don-hang");
            if (buyerId.HasValue)
            {
                await TaoThongBaoAsync(
                    ThongBao.DoiTuongBuyer,
                    buyerId.Value,
                    null,
                    $"🎉 Giao thành công đơn #{donHang.MaDon}",
                    $"Kiện hàng {donHang.MaVanDon} đã được giao thành công. Hãy chia sẻ đánh giá sản phẩm nhé!",
                    ThongBao.LoaiDanhGia,
                    "/don-hang-cua-toi"
                );
            }
            await _donHangRepository.UpdateAsync(donHang);

            await _nhatKyManager.GhiNhanAsync(
                donHang.CuaHangId,
                NhatKyHoatDongShop.DoiTuongDonHang,
                "ShipperGiaoThanhCong",
                "Giao hàng thành công",
                $"Đơn #{donHang.MaDon} đang chờ đối soát.",
                donHang.Id,
                donHang.MaDon
            );
        }
        else if (suKien == "RETRY_DELIVERY")
        {
            if (donHang.TrangThai != DonHang.TrangThaiDangGiao)
            {
                throw new UserFriendlyException("Chỉ đơn hàng đang giao mới có thể cập nhật hẹn giao lại!");
            }
            var note = string.IsNullOrWhiteSpace(input.GhiChu) ? "Khách không nghe máy — Hẹn giao lại" : input.GhiChu.Trim();
            donHang.GhiChuVanChuyen = string.IsNullOrWhiteSpace(donHang.GhiChuVanChuyen)
                ? $"[{Clock.Now:dd/MM HH:mm}] {note}"
                : $"{donHang.GhiChuVanChuyen} | [{Clock.Now:dd/MM HH:mm}] {note}";
            await _donHangRepository.UpdateAsync(donHang);

            await _nhatKyManager.GhiNhanAsync(
                donHang.CuaHangId,
                NhatKyHoatDongShop.DoiTuongDonHang,
                "ShipperHenGiaoLai",
                "Shipper hẹn giao lại",
                $"Đơn #{donHang.MaDon} ({donHang.MaVanDon}): {note}.",
                donHang.Id,
                donHang.MaDon
            );

            if (buyerId.HasValue)
            {
                await TaoThongBaoAsync(
                    ThongBao.DoiTuongBuyer,
                    buyerId.Value,
                    null,
                    $"⏳ Shipper hẹn giao lại đơn #{donHang.MaDon}",
                    $"Shipper {donHang.DonViVanChuyen ?? "J&T"} báo: {note}. Vui lòng chú ý điện thoại để nhận hàng!",
                    ThongBao.LoaiDonHang,
                    "/don-hang-cua-toi"
                );
            }
        }
        else if (suKien == "DELIVERY_FAILED")
        {
            if (donHang.TrangThai == DonHang.TrangThaiHoanThanh || donHang.TrangThai == DonHang.TrangThaiDaHuy)
            {
                throw new UserFriendlyException("Đơn hàng đã hoàn thành hoặc đã hủy trước đó!");
            }
            var lyDo = $"[ĐVVC {donHang.DonViVanChuyen ?? "J&T"} hoàn hàng] {input.GhiChu ?? "Giao không thành công / Khách không nhận hàng"}";
            donHang.GhiChuVanChuyen = lyDo;
            await SaveEventAsync(donHang, "ChuyenHoan", "Đang chuyển hoàn về bưu cục", lyDo);
            if (buyerId.HasValue)
                await TaoThongBaoAsync(ThongBao.DoiTuongBuyer, buyerId.Value, null,
                    $"Đơn #{donHang.MaDon} chuyển hoàn", "Giao không thành công, kiện đang về kho hoàn.",
                    ThongBao.LoaiDonHang, "/don-hang-cua-toi");
        }
        else
        {
            throw new UserFriendlyException("Sự kiện Webhook không hợp lệ (hỗ trợ: PICKED_UP, DELIVERED, RETRY_DELIVERY, DELIVERY_FAILED)!");
        }

        var shopEntity = donHang.CuaHangId != Guid.Empty ? await _cuaHangRepository.FindAsync(donHang.CuaHangId) : null;
        return MapToDto(donHang, shopEntity, donHang.DonHangTongId.HasValue ? await _donHangTongRepository.FindAsync(donHang.DonHangTongId.Value) : null);
    }

    /// <summary>
    /// Thống kê Dashboard (Platform Admin)
    /// </summary>
    [Authorize(testtttt88Permissions.DonHangs.Default)]
    public async Task<ThongKeDashboardDto> GetThongKeDashboardAsync()
    {
        var totalOrders = await _donHangRepository.GetCountAsync();
        var totalProducts = await _sanPhamRepository.GetCountAsync();
        var outOfStockCount = await _sanPhamRepository.CountAsync(x => x.SoLuongTon <= 0);

        var queryOrders = await _donHangRepository.GetQueryableAsync();
        var completedOrders = queryOrders.Where(x => x.TrangThai == DonHang.TrangThaiHoanThanh);
        var totalRevenue = await AsyncExecuter.SumAsync(completedOrders, x => x.TongTien);

        return new ThongKeDashboardDto
        {
            TongDonHang = (int)totalOrders,
            TongSanPham = (int)totalProducts,
            SanPhamHetHang = (int)outOfStockCount,
            TongDoanhThu = totalRevenue
        };
    }

    /// <summary>
    /// Thống kê Dashboard cho Seller Center (Shop của tôi)
    /// </summary>
    [Authorize]
    public async Task<ThongKeDashboardDto> GetThongKeMyStoreAsync()
    {
        var shop = await GetAuthorizedShopForCurrentUserAsync();
        if (shop == null)
        {
            return new ThongKeDashboardDto();
        }

        var totalProducts = await _sanPhamRepository.CountAsync(x => x.CuaHangId == shop.Id);
        var outOfStockCount = await _sanPhamRepository.CountAsync(x => x.CuaHangId == shop.Id && x.SoLuongTon <= 0);
        var lowStockCount = await _sanPhamRepository.CountAsync(x => x.CuaHangId == shop.Id && x.SoLuongTon <= 5);

        var totalOrders = await _donHangRepository.CountAsync(x => x.CuaHangId == shop.Id);
        var pendingOrders = await _donHangRepository.CountAsync(x => x.CuaHangId == shop.Id && x.TrangThai == DonHang.TrangThaiChoXuLy);
        var returnOrders = await _donHangRepository.CountAsync(x => x.CuaHangId == shop.Id && x.TrangThai == DonHang.TrangThaiYeuCauTraHang);
        var queryOrders = await _donHangRepository.GetQueryableAsync();
        var completedOrders = queryOrders.Where(x => x.CuaHangId == shop.Id && x.TrangThai == DonHang.TrangThaiHoanThanh);
        var totalRevenue = shop.ChuSoHuuId == CurrentUser.GetId()
            ? await AsyncExecuter.SumAsync(completedOrders, x => x.ThucNhanCuaShop) : 0m;

        return new ThongKeDashboardDto
        {
            TongDonHang = (int)totalOrders,
            TongSanPham = (int)totalProducts,
            SanPhamHetHang = (int)outOfStockCount,
            SanPhamSapHet = (int)lowStockCount,
            DonChoXacNhan = (int)pendingOrders,
            DonYeuCauTraHang = (int)returnOrders,
            TongDoanhThu = totalRevenue
        };
    }

    private static NhatKyHoatDongShopDto MapLogToDto(NhatKyHoatDongShop x) => new()
    {
        Id = x.Id,
        CreationTime = x.CreationTime,
        CreatorId = x.CreatorId,
        CuaHangId = x.CuaHangId,
        DonHangId = x.DonHangId,
        MaDoiTuong = x.MaDoiTuong,
        LoaiDoiTuong = x.LoaiDoiTuong,
        HanhDong = x.HanhDong,
        TieuDe = x.TieuDe,
        MoTa = x.MoTa,
        NguoiThucHienId = x.NguoiThucHienId,
        TenNguoiThucHien = x.TenNguoiThucHien,
        VaiTroNguoiThucHien = x.VaiTroNguoiThucHien
    };

    /// <summary>
    /// Xem toàn bộ nhật ký xử lý từ đầu đến đuôi của 1 đơn hàng (Cả Chủ shop và mọi Nhân viên trong shop đều xem được để kiểm soát chéo)
    /// </summary>
    [Authorize]
    public async Task<List<NhatKyHoatDongShopDto>> GetNhatKyDonHangAsync(Guid donHangId)
    {
        var donHang = await _donHangRepository.FindAsync(donHangId);
        if (donHang == null)
        {
            throw new EntityNotFoundException(typeof(DonHang), donHangId);
        }

        var hasAdmin = await AuthorizationService.IsGrantedAsync(testtttt88Permissions.DonHangs.Default);
        var isMember = CurrentUser.Id.HasValue && donHang.CuaHangId != Guid.Empty &&
                       await IsAuthorizedShopMemberAsync(donHang.CuaHangId, CurrentUser.GetId());
        var isBuyer = CurrentUser.Id.HasValue && donHang.NguoiDungId == CurrentUser.Id.Value.ToString();

        if (!hasAdmin && !isMember && !isBuyer)
        {
            throw new BusinessException(testtttt88DomainErrorCodes.KhongCoQuyenTruyCapDonHang);
        }

        var logs = await _nhatKyRepository.GetListAsync(x => x.DonHangId == donHangId);
        if (!CurrentUser.IsInRole("admin") && !await _cuaHangRepository.AnyAsync(x =>
            x.Id == donHang.CuaHangId && x.ChuSoHuuId == CurrentUser.GetId()))
        {
            logs.RemoveAll(x => x.HanhDong is "DRAFT" or "APPROVE" or "DISPUTE" or "VOID" or "PAY"
                or "SHOP_RETURN_FEE" or "RETURN_FEE" or "LOSS_RECEIVE" or "NhanCod" or "PhieuCod" or "RECEIVE" or "EXCESS" or "EXCESS_RETURN");
        }
        var result = logs.OrderBy(x => x.CreationTime).Select(MapLogToDto).ToList();

        // Đảm bảo các đơn cũ trước khi có bảng Audit vẫn hiển thị mốc khởi tạo đơn hàng đầu tiên
        if (!result.Any(x => x.HanhDong == "TaoDonHang"))
        {
            result.Insert(0, new NhatKyHoatDongShopDto
            {
                Id = Guid.Empty,
                CreationTime = donHang.NgayTao != default ? donHang.NgayTao : donHang.CreationTime,
                CuaHangId = donHang.CuaHangId,
                DonHangId = donHang.Id,
                MaDoiTuong = donHang.MaDon,
                LoaiDoiTuong = NhatKyHoatDongShop.DoiTuongDonHang,
                HanhDong = "TaoDonHang",
                TieuDe = "Khách hàng đặt đơn mới",
                MoTa = $"Đơn #{donHang.MaDon}, tổng {donHang.TongTien:N0}đ.",
                TenNguoiThucHien = $"{donHang.TenKhachHang} ({donHang.SoDienThoai})",
                VaiTroNguoiThucHien = NhatKyHoatDongShop.VaiTroKhachHang
            });
        }

        if (!hasAdmin && !isMember)
        {
            string[] visible = { "TaoDonHang", "TaoVanDon", "ShipperLayHang", "IN", "OUT",
                "ShipperGiaoThanhCong", "ShipperHenGiaoLai", "ChuyenHoan", "RETURN_IN",
                "RETURN_OUT", "RETURN_HANDOFF", "RETURN_ACCEPT", "REVERSE_APPROVE", "REVERSE_PICK", "RETURN_RETRY",
                "LOSS", "BANK_PAID", "CASH_PAID", "KhachXacNhanNhanHang" };
            return result.Where(x => visible.Contains(x.HanhDong)).Select(x => new NhatKyHoatDongShopDto
            {
                Id = x.Id, CreationTime = x.CreationTime, HanhDong = x.HanhDong,
                TieuDe = x.HanhDong == "ShipperGiaoThanhCong" ? "Giao thành công" : x.TieuDe
            }).ToList();
        }
        return result;
    }

    /// <summary>
    /// Ghi nhận lịch sử nhân viên/chủ shop xuất file CSV chốt danh sách đơn hàng gửi ĐVVC
    /// </summary>
    [Authorize]
    public async Task<int> GhiNhanXuatCsvAsync(GhiNhanXuatCsvDonHangDto input)
    {
        if (input.DonHangIds == null || !input.DonHangIds.Any())
        {
            return 0;
        }

        var shop = await GetAuthorizedShopForCurrentUserAsync();
        var hasAdmin = await AuthorizationService.IsGrantedAsync(testtttt88Permissions.DonHangs.EditStatus);
        if (shop == null && !hasAdmin)
        {
            throw new UserFriendlyException("Bạn không thuộc gian hàng nào đang hoạt động!");
        }

        var orders = await _donHangRepository.GetListAsync(x => input.DonHangIds.Contains(x.Id));
        var dvvcLabel = string.IsNullOrWhiteSpace(input.DonViVanChuyen) ? "ĐVVC" : input.DonViVanChuyen.Trim();
        var actorName = GetCurrentActorName();
        var batchCount = orders.Count(dh => hasAdmin || (shop != null && dh.CuaHangId == shop.Id));
        int logged = 0;

        foreach (var dh in orders)
        {
            if (!hasAdmin && shop != null && dh.CuaHangId != shop.Id)
            {
                continue;
            }

            if (string.IsNullOrWhiteSpace(dh.NguoiXuLy))
            {
                dh.NguoiXuLy = actorName;
                await _donHangRepository.UpdateAsync(dh);
            }

            await _nhatKyManager.GhiNhanAsync(
                dh.CuaHangId,
                NhatKyHoatDongShop.DoiTuongDonHang,
                "XuatCsvChotDon",
                "Xuất CSV chốt danh sách gửi ĐVVC",
                $"Chốt đơn #{dh.MaDon} trong lô {batchCount} đơn xuất file gửi {dvvcLabel}{(string.IsNullOrWhiteSpace(input.TenFile) ? "" : $" ({input.TenFile.Trim()})")}." ,
                dh.Id,
                dh.MaDon
            );
            logged++;
        }

        return logged;
    }
}
