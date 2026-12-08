using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using testtttt88.CuaHangs;
using testtttt88.DonHangs;
using testtttt88.Permissions;
using testtttt88.ViKDpays;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Users;

namespace testtttt88.ViCuaHangs;

[Authorize]
public class ViCuaHangAppService : testtttt88AppService, IViCuaHangAppService
{
    private readonly IRepository<ViCuaHang, Guid> _viRepository;
    private readonly IRepository<GiaoDichVi, Guid> _giaoDichRepository;
    private readonly IRepository<YeuCauRutTien, Guid> _rutTienRepository;
    private readonly IRepository<CuaHang, Guid> _cuaHangRepository;
    private readonly IRepository<ViKDpay, Guid> _viKDpayRepository;
    private readonly IRepository<GiaoDichKDpay, Guid> _giaoDichKDpayRepository;
    private readonly IRepository<DonHang, Guid> _donHangRepository;
    private readonly ViCuaHangManager _viCuaHangManager;
    private readonly ViKDpayManager _viKDpayManager;

    public ViCuaHangAppService(
        IRepository<ViCuaHang, Guid> viRepository,
        IRepository<GiaoDichVi, Guid> giaoDichRepository,
        IRepository<YeuCauRutTien, Guid> rutTienRepository,
        IRepository<CuaHang, Guid> cuaHangRepository,
        IRepository<ViKDpay, Guid> viKDpayRepository,
        IRepository<GiaoDichKDpay, Guid> giaoDichKDpayRepository,
        IRepository<DonHang, Guid> donHangRepository,
        ViCuaHangManager viCuaHangManager,
        ViKDpayManager viKDpayManager)
    {
        _viRepository = viRepository;
        _giaoDichRepository = giaoDichRepository;
        _rutTienRepository = rutTienRepository;
        _cuaHangRepository = cuaHangRepository;
        _viKDpayRepository = viKDpayRepository;
        _giaoDichKDpayRepository = giaoDichKDpayRepository;
        _donHangRepository = donHangRepository;
        _viCuaHangManager = viCuaHangManager;
        _viKDpayManager = viKDpayManager;
    }

    private async Task<CuaHang> GetCurrentShopAsync()
    {
        var userId = CurrentUser.GetId();
        var cuaHang = await _cuaHangRepository.FirstOrDefaultAsync(x => x.ChuSoHuuId == userId);
        if (cuaHang == null)
        {
            throw new UserFriendlyException("Bạn chưa đăng ký hoặc chưa sở hữu gian hàng nào!");
        }
        return cuaHang;
    }

    public virtual async Task<ViCuaHangDto> GetMyWalletAsync()
    {
        var cuaHang = await GetCurrentShopAsync();
        var vi = await _viRepository.FirstOrDefaultAsync(x => x.CuaHangId == cuaHang.Id);
        if (vi == null)
        {
            vi = await _viCuaHangManager.TaoViChoCuaHangAsync(cuaHang.Id);
        }

        // Đồng bộ 2 chiều với Ví KDpay của chủ shop (nếu đã kích hoạt)
        var userId = CurrentUser.GetId();
        var kdpay = await _viKDpayManager.GetWalletOrNullAsync(userId);
        if (kdpay != null && kdpay.DaKichHoat)
        {
            var maxKhaDung = Math.Max(vi.SoDuKhaDung, kdpay.SoDuKhaDung);
            var maxDaRut = Math.Max(vi.TongTienDaRut, kdpay.TongTienDaRut);
            if (vi.SoDuKhaDung != maxKhaDung || vi.TongTienDaRut != maxDaRut)
            {
                vi.SoDuKhaDung = maxKhaDung;
                vi.TongTienDaRut = maxDaRut;
                await _viRepository.UpdateAsync(vi, autoSave: true);
            }
            if (kdpay.SoDuKhaDung != maxKhaDung || kdpay.SoDuDongBang != vi.SoDuTamGiu || kdpay.TongTienDaRut != maxDaRut)
            {
                kdpay.SoDuKhaDung = maxKhaDung;
                kdpay.SoDuDongBang = vi.SoDuTamGiu;
                kdpay.TongTienDaRut = maxDaRut;
                await _viKDpayRepository.UpdateAsync(kdpay, autoSave: true);
            }
        }

        var rutTienQuery = await _rutTienRepository.GetQueryableAsync();
        var tongChoDuyet = await AsyncExecuter.SumAsync(
            rutTienQuery
                .Where(x => x.CuaHangId == cuaHang.Id && x.TrangThai == YeuCauRutTien.TrangThaiChoDuyet)
                .Select(x => (decimal?)x.SoTien)
        ) ?? 0m;

        return new ViCuaHangDto
        {
            Id = vi.Id,
            CuaHangId = vi.CuaHangId,
            SoDuKhaDung = vi.SoDuKhaDung,
            SoDuTamGiu = vi.SoDuTamGiu,
            TongTienDaRut = vi.TongTienDaRut,
            TongTienDangChoDuyet = tongChoDuyet
        };
    }

    public virtual async Task<PagedResultDto<GiaoDichViDto>> GetMyTransactionsAsync(PagedAndSortedResultRequestDto input)
    {
        var cuaHang = await GetCurrentShopAsync();
        var userId = CurrentUser.GetId();

        var query = await _giaoDichRepository.GetQueryableAsync();
        var shopItems = query
            .Where(x => x.CuaHangId == cuaHang.Id)
            .OrderByDescending(x => x.CreationTime)
            .Take(100)
            .ToList();

        var dtos = shopItems.Select(x => new GiaoDichViDto
        {
            Id = x.Id,
            ViCuaHangId = x.ViCuaHangId,
            CuaHangId = x.CuaHangId,
            LoaiGiaoDich = x.LoaiGiaoDich,
            SoTien = x.SoTien,
            SoDuSauGiaoDich = x.SoDuSauGiaoDich,
            MoTa = x.MoTa,
            MaDonHangLienQuan = x.MaDonHangLienQuan,
            CreationTime = x.CreationTime
        }).ToList();

        // Hợp nhất thêm các giao dịch Ví KDpay của chủ shop (nạp tiền, mua sắm, hoàn đơn)
        var kdQuery = await _giaoDichKDpayRepository.GetQueryableAsync();
        var kdItems = kdQuery
            .Where(x => x.NguoiDungId == userId)
            .OrderByDescending(x => x.CreationTime)
            .Take(100)
            .ToList();

        foreach (var kd in kdItems)
        {
            if (!string.IsNullOrEmpty(kd.MaDonHangLienQuan) &&
                dtos.Any(d => d.MaDonHangLienQuan == kd.MaDonHangLienQuan && Math.Abs(d.SoTien) == Math.Abs(kd.SoTien)))
            {
                continue;
            }

            dtos.Add(new GiaoDichViDto
            {
                Id = kd.Id,
                ViCuaHangId = Guid.Empty,
                CuaHangId = cuaHang.Id,
                LoaiGiaoDich = kd.LoaiGiaoDich,
                SoTien = kd.SoTien,
                SoDuSauGiaoDich = kd.SoDuSauGiaoDich,
                MoTa = $"[KDpay] {kd.MoTa}",
                MaDonHangLienQuan = kd.MaDonHangLienQuan,
                CreationTime = kd.CreationTime
            });
        }

        var ordered = dtos.OrderByDescending(x => x.CreationTime).ToList();
        var totalCount = ordered.Count;
        var paged = ordered.Skip(input.SkipCount).Take(input.MaxResultCount).ToList();

        return new PagedResultDto<GiaoDichViDto>(totalCount, paged);
    }

    public virtual async Task<YeuCauRutTienDto> TaoYeuCauRutTienAsync(TaoYeuCauRutTienDto input)
    {
        var cuaHang = await GetCurrentShopAsync();
        if (string.IsNullOrWhiteSpace(cuaHang.SoTaiKhoanNganHang) ||
            string.IsNullOrWhiteSpace(cuaHang.TenNganHang) ||
            string.IsNullOrWhiteSpace(cuaHang.TenChuTaiKhoan))
        {
            throw new UserFriendlyException("Vui lòng cập nhật đầy đủ thông tin tài khoản ngân hàng của gian hàng trước khi rút tiền!");
        }

        var yeuCau = await _viCuaHangManager.TaoYeuCauRutTienAsync(
            cuaHang.Id,
            input.SoTien,
            cuaHang.TenNganHang,
            cuaHang.SoTaiKhoanNganHang,
            cuaHang.TenChuTaiKhoan,
            input.GhiChu
        );

        return new YeuCauRutTienDto
        {
            Id = yeuCau.Id,
            CuaHangId = yeuCau.CuaHangId,
            TenCuaHang = cuaHang.Ten,
            SoTien = yeuCau.SoTien,
            TenNganHang = yeuCau.TenNganHang,
            SoTaiKhoan = yeuCau.SoTaiKhoan,
            TenChuTaiKhoan = yeuCau.TenChuTaiKhoan,
            TrangThai = yeuCau.TrangThai,
            GhiChu = yeuCau.GhiChu,
            CreationTime = yeuCau.CreationTime
        };
    }

    public virtual async Task<PagedResultDto<YeuCauRutTienDto>> GetMyPayoutRequestsAsync(PagedAndSortedResultRequestDto input)
    {
        var cuaHang = await GetCurrentShopAsync();
        var totalCount = await _rutTienRepository.CountAsync(x => x.CuaHangId == cuaHang.Id);
        var query = await _rutTienRepository.GetQueryableAsync();
        var items = query
            .Where(x => x.CuaHangId == cuaHang.Id)
            .OrderByDescending(x => x.CreationTime)
            .Skip(input.SkipCount)
            .Take(input.MaxResultCount)
            .ToList();

        var dtos = items.Select(x => new YeuCauRutTienDto
        {
            Id = x.Id,
            CuaHangId = x.CuaHangId,
            TenCuaHang = cuaHang.Ten,
            SoTien = x.SoTien,
            TenNganHang = x.TenNganHang,
            SoTaiKhoan = x.SoTaiKhoan,
            TenChuTaiKhoan = x.TenChuTaiKhoan,
            TrangThai = x.TrangThai,
            GhiChu = x.GhiChu,
            LyDoTuChoi = x.LyDoTuChoi,
            NgayXuLy = x.NgayXuLy,
            CreationTime = x.CreationTime
        }).ToList();

        return new PagedResultDto<YeuCauRutTienDto>(totalCount, dtos);
    }

    [Authorize(testtttt88Permissions.ViCuaHangs.ApprovePayout)]
    public virtual async Task<PagedResultDto<YeuCauRutTienDto>> GetAdminPayoutRequestsAsync(PagedAndSortedResultRequestDto input)
    {
        var query = await _rutTienRepository.GetQueryableAsync();
        var items = query
            .OrderByDescending(x => x.CreationTime)
            .ToList();

        var shopIds = items.Select(x => x.CuaHangId).Distinct().ToList();
        var shops = await _cuaHangRepository.GetListAsync(x => shopIds.Contains(x.Id));
        var shopDict = shops.ToDictionary(x => x.Id, x => x.Ten);

        var dtos = items.Select(x => new YeuCauRutTienDto
        {
            Id = x.Id,
            CuaHangId = x.CuaHangId,
            TenCuaHang = shopDict.TryGetValue(x.CuaHangId, out var name) ? name : "Gian hàng",
            SoTien = x.SoTien,
            TenNganHang = x.TenNganHang,
            SoTaiKhoan = x.SoTaiKhoan,
            TenChuTaiKhoan = x.TenChuTaiKhoan,
            TrangThai = x.TrangThai,
            GhiChu = x.GhiChu,
            LyDoTuChoi = x.LyDoTuChoi,
            NgayXuLy = x.NgayXuLy,
            CreationTime = x.CreationTime
        }).ToList();

        // Hợp nhất thêm các lệnh rút tiền >= 50tr của Buyer thuần trên Ví KDpay đang chờ duyệt (TrangThai == "ChoXuLy")
        var kdQuery = await _giaoDichKDpayRepository.GetQueryableAsync();
        var kdPending = kdQuery
            .Where(x => x.LoaiGiaoDich == GiaoDichKDpay.LoaiRutTien && x.TrangThai == "ChoXuLy")
            .OrderByDescending(x => x.CreationTime)
            .ToList();

        if (kdPending.Any())
        {
            var walletIds = kdPending.Select(x => x.ViKDpayId).Distinct().ToList();
            var wallets = await _viKDpayRepository.GetListAsync(x => walletIds.Contains(x.Id));
            var walletDict = wallets.ToDictionary(x => x.Id);

            foreach (var tx in kdPending)
            {
                walletDict.TryGetValue(tx.ViKDpayId, out var w);
                dtos.Add(new YeuCauRutTienDto
                {
                    Id = tx.Id,
                    CuaHangId = Guid.Empty,
                    TenCuaHang = $"Ví KDpay ({w?.MaVi ?? "Cá nhân"})",
                    SoTien = Math.Abs(tx.SoTien),
                    TenNganHang = w?.TenNganHang ?? "Ngân hàng",
                    SoTaiKhoan = w?.SoTaiKhoanNganHang ?? string.Empty,
                    TenChuTaiKhoan = w?.TenChuTaiKhoan ?? string.Empty,
                    TrangThai = YeuCauRutTien.TrangThaiChoDuyet,
                    GhiChu = tx.MoTa,
                    CreationTime = tx.CreationTime
                });
            }
        }

        var ordered = dtos.OrderByDescending(x => x.CreationTime).ToList();
        var paged = ordered.Skip(input.SkipCount).Take(input.MaxResultCount).ToList();

        return new PagedResultDto<YeuCauRutTienDto>(ordered.Count, paged);
    }

    [Authorize(testtttt88Permissions.ViCuaHangs.ApprovePayout)]
    public virtual async Task<YeuCauRutTienDto> XuLyRutTienAsync(Guid id, XuLyRutTienDto input)
    {
        var yeuCau = await _rutTienRepository.FindAsync(id);
        if (yeuCau == null)
        {
            // Kiểm tra xem có phải lệnh rút >= 50tr của Buyer thuần từ GiaoDichKDpay không
            var tx = await _giaoDichKDpayRepository.FindAsync(id);
            if (tx == null || tx.LoaiGiaoDich != GiaoDichKDpay.LoaiRutTien)
            {
                throw new UserFriendlyException("Không tìm thấy yêu cầu rút tiền!");
            }

            if (tx.TrangThai != "ChoXuLy")
            {
                throw new UserFriendlyException("Yêu cầu rút tiền này đã được xử lý trước đó!");
            }

            var wallet = await _viKDpayRepository.GetAsync(tx.ViKDpayId);
            var amount = Math.Abs(tx.SoTien);
            if (input.DongY)
            {
                wallet.GiaiPhongDongBang(amount, congLaiKhaDung: false);
                wallet.TongTienDaRut += amount;
                tx.TrangThai = "ThanhCong";
            }
            else
            {
                wallet.GiaiPhongDongBang(amount, congLaiKhaDung: true);
                tx.TrangThai = "TuChoi";
                tx.MoTa = $"{tx.MoTa} [Từ chối: {input.LyDoTuChoi ?? "Admin từ chối"}]";
            }

            await _viKDpayRepository.UpdateAsync(wallet, autoSave: true);
            await _giaoDichKDpayRepository.UpdateAsync(tx, autoSave: true);

            return new YeuCauRutTienDto
            {
                Id = tx.Id,
                CuaHangId = Guid.Empty,
                TenCuaHang = $"Ví KDpay ({wallet.MaVi})",
                SoTien = amount,
                TenNganHang = wallet.TenNganHang ?? string.Empty,
                SoTaiKhoan = wallet.SoTaiKhoanNganHang ?? string.Empty,
                TenChuTaiKhoan = wallet.TenChuTaiKhoan ?? string.Empty,
                TrangThai = input.DongY ? YeuCauRutTien.TrangThaiDaChuyenTien : YeuCauRutTien.TrangThaiTuChoi,
                GhiChu = tx.MoTa,
                LyDoTuChoi = input.DongY ? null : input.LyDoTuChoi,
                NgayXuLy = Clock.Now,
                CreationTime = tx.CreationTime
            };
        }

        if (input.DongY)
        {
            await _viCuaHangManager.PheDuyetRutTienAsync(id);
        }
        else
        {
            await _viCuaHangManager.TuChoiRutTienAsync(id, input.LyDoTuChoi ?? "Từ chối bởi Admin sàn");
        }

        yeuCau = await _rutTienRepository.GetAsync(id);
        var shop = await _cuaHangRepository.FindAsync(yeuCau.CuaHangId);

        // Đồng bộ trạng thái GiaoDichKDpay tương ứng (ChoXuLy -> ThanhCong / TuChoi)
        var shortId = id.ToString()[..8];
        var kdQuery = await _giaoDichKDpayRepository.GetQueryableAsync();
        var pendingKdTx = kdQuery
            .Where(x => x.LoaiGiaoDich == GiaoDichKDpay.LoaiRutTien && x.TrangThai == "ChoXuLy")
            .OrderByDescending(x => x.CreationTime)
            .FirstOrDefault(x => x.MoTa.Contains(shortId) || (shop != null && x.NguoiDungId == shop.ChuSoHuuId && Math.Abs(x.SoTien) == yeuCau.SoTien));

        if (pendingKdTx != null)
        {
            pendingKdTx.TrangThai = input.DongY ? "ThanhCong" : "TuChoi";
            pendingKdTx.MoTa = input.DongY
                ? pendingKdTx.MoTa.Replace("⏳ [Chờ Admin duyệt]", "✅ [Admin đã giải ngân]")
                : $"{pendingKdTx.MoTa.Replace("⏳ [Chờ Admin duyệt]", "❌ [Admin từ chối]")} ({input.LyDoTuChoi ?? "Từ chối bởi Admin sàn"})";
            await _giaoDichKDpayRepository.UpdateAsync(pendingKdTx, autoSave: true);
        }

        return new YeuCauRutTienDto
        {
            Id = yeuCau.Id,
            CuaHangId = yeuCau.CuaHangId,
            TenCuaHang = shop?.Ten,
            SoTien = yeuCau.SoTien,
            TenNganHang = yeuCau.TenNganHang,
            SoTaiKhoan = yeuCau.SoTaiKhoan,
            TenChuTaiKhoan = yeuCau.TenChuTaiKhoan,
            TrangThai = yeuCau.TrangThai,
            GhiChu = yeuCau.GhiChu,
            LyDoTuChoi = yeuCau.LyDoTuChoi,
            NgayXuLy = yeuCau.NgayXuLy,
            CreationTime = yeuCau.CreationTime
        };
    }

    [Authorize(testtttt88Permissions.CuaHangs.Manage)]
    public virtual async Task<AdminFinancialSummaryDto> GetAdminFinancialSummaryAsync()
    {
        var donHangQuery = await _donHangRepository.GetQueryableAsync();
        var completed = donHangQuery.Where(x => x.TrangThai == DonHang.TrangThaiHoanThanh);
        var tongDoanhThu = await AsyncExecuter.SumAsync(completed, x => x.TongTien);
        var tongHoaHong = await AsyncExecuter.SumAsync(completed, x => x.TienHoaHongSan);

        var viQuery = await _viRepository.GetQueryableAsync();
        var tongKhaDung = await AsyncExecuter.SumAsync(viQuery, x => x.SoDuKhaDung);
        var tongTamGiuVi = await AsyncExecuter.SumAsync(viQuery, x => x.SoDuTamGiu);
        var tongDaGiaiNgan = await AsyncExecuter.SumAsync(viQuery, x => x.TongTienDaRut);

        var rutQuery = await _rutTienRepository.GetQueryableAsync();
        var tongChoDuyet = await AsyncExecuter.SumAsync(
            rutQuery.Where(x => x.TrangThai == YeuCauRutTien.TrangThaiChoDuyet),
            x => x.SoTien);

        return new AdminFinancialSummaryDto
        {
            TongDoanhThuSan = tongDoanhThu,
            TongHoaHongSan = tongHoaHong,
            TongTienEscrowTamGiu = tongTamGiuVi,
            TongSoDuKhaDungShop = tongKhaDung,
            TongTienDaGiaiNgan = tongDaGiaiNgan,
            TongChoDuyetRut = tongChoDuyet
        };
    }
}

