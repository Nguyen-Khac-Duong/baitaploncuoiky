using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using testtttt88.CuaHangs;
using testtttt88.ViCuaHangs;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;

namespace testtttt88.ViKDpays;

public class ViKDpayManager : DomainService
{
    private readonly IRepository<ViKDpay, Guid> _viKDpayRepository;
    private readonly IRepository<GiaoDichKDpay, Guid> _giaoDichKDpayRepository;
    private readonly IRepository<CuaHang, Guid> _cuaHangRepository;
    private readonly IRepository<ViCuaHang, Guid> _viCuaHangRepository;

    public ViKDpayManager(
        IRepository<ViKDpay, Guid> viKDpayRepository,
        IRepository<GiaoDichKDpay, Guid> giaoDichKDpayRepository,
        IRepository<CuaHang, Guid> cuaHangRepository,
        IRepository<ViCuaHang, Guid> viCuaHangRepository)
    {
        _viKDpayRepository = viKDpayRepository;
        _giaoDichKDpayRepository = giaoDichKDpayRepository;
        _cuaHangRepository = cuaHangRepository;
        _viCuaHangRepository = viCuaHangRepository;
    }

    private static string HashPin(string pin)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes($"KDPAY_PIN::{pin}"));
        return Convert.ToHexString(bytes);
    }

    public static void ValidatePinFormat(string? pin)
    {
        var clean = (pin ?? string.Empty).Trim();
        if (!Regex.IsMatch(clean, @"^\d{6}$"))
        {
            throw new UserFriendlyException("Mã PIN Ví KDpay phải gồm đúng 6 chữ số!");
        }
    }

    public bool VerifyPinHash(ViKDpay wallet, string? pin)
    {
        if (string.IsNullOrWhiteSpace(wallet.MaPinHash))
        {
            return false;
        }
        var clean = (pin ?? string.Empty).Trim();
        return string.Equals(wallet.MaPinHash, HashPin(clean), StringComparison.OrdinalIgnoreCase);
    }

    public async Task<ViKDpay> ThietLapPinAsync(Guid nguoiDungId, string maPin)
    {
        ValidatePinFormat(maPin);
        var wallet = await GetOrCreateWalletAsync(nguoiDungId);
        if (!string.IsNullOrWhiteSpace(wallet.MaPinHash))
        {
            throw new UserFriendlyException("Ví đã có mã PIN! Vui lòng dùng chức năng Đổi PIN nếu muốn thay đổi.");
        }

        wallet.MaPinHash = HashPin(maPin.Trim());
        await _viKDpayRepository.UpdateAsync(wallet, autoSave: true);
        return wallet;
    }

    public async Task<ViKDpay> DoiPinAsync(Guid nguoiDungId, string maPinCu, string maPinMoi)
    {
        ValidatePinFormat(maPinMoi);
        var wallet = await GetOrCreateWalletAsync(nguoiDungId);
        if (!VerifyPinHash(wallet, maPinCu))
        {
            throw new UserFriendlyException("Mã PIN cũ không chính xác!");
        }

        wallet.MaPinHash = HashPin(maPinMoi.Trim());
        await _viKDpayRepository.UpdateAsync(wallet, autoSave: true);
        return wallet;
    }

    public async Task<ViKDpay> DatLaiPinAsync(Guid nguoiDungId, string maPinMoi)
    {
        ValidatePinFormat(maPinMoi);
        var wallet = await GetOrCreateWalletAsync(nguoiDungId);
        wallet.MaPinHash = HashPin(maPinMoi.Trim());
        await _viKDpayRepository.UpdateAsync(wallet, autoSave: true);
        return wallet;
    }

    /// <summary>
    /// Lấy Ví KDpay hiện có (trả về null nếu người dùng chưa từng kích hoạt Ví KDpay)
    /// </summary>
    public async Task<ViKDpay?> GetWalletOrNullAsync(Guid nguoiDungId)
    {
        var wallet = await _viKDpayRepository.FirstOrDefaultAsync(x => x.NguoiDungId == nguoiDungId);
        if (wallet == null)
        {
            return null;
        }

        // Tương thích ngược với các ví đã tồn tại trước khi có cờ DaKichHoat
        if (!wallet.DaKichHoat && (wallet.SoDuKhaDung > 0 || wallet.TongTienDaNap > 0 || wallet.TongTienDaNhan > 0))
        {
            wallet.DaKichHoat = true;
            wallet.NgayKichHoat ??= wallet.CreationTime;
            await _viKDpayRepository.UpdateAsync(wallet);
        }

        if (wallet.DaKichHoat)
        {
            await DongBoVoiGianHangAsync(wallet);
        }

        return wallet;
    }

    /// <summary>
    /// Kích hoạt Ví KDpay tường minh (kèm SĐT liên kết, mã PIN 6 số, và hợp nhất số dư Shop nếu đã mở gian hàng trước đó)
    /// </summary>
    public async Task<ViKDpay> KichHoatViAsync(
        Guid nguoiDungId,
        string soDienThoai,
        string? maPin,
        string? tenNganHang = null,
        string? soTaiKhoan = null,
        string? tenChuTaiKhoan = null,
        bool tuDongTuShop = false)
    {
        var cleanPhone = (soDienThoai ?? string.Empty).Trim();
        if (!tuDongTuShop && !Regex.IsMatch(cleanPhone, @"^(0|\+84)[0-9]{8,10}$"))
        {
            throw new UserFriendlyException("Số điện thoại liên kết Ví KDpay không hợp lệ (ví dụ: 0912345678)!");
        }

        string? pinHash = null;
        if (!tuDongTuShop)
        {
            var cleanPin = (maPin ?? string.Empty).Trim();
            if (!Regex.IsMatch(cleanPin, @"^\d{6}$"))
            {
                throw new UserFriendlyException("Mã PIN thanh toán Ví KDpay phải gồm đúng 6 chữ số!");
            }
            pinHash = HashPin(cleanPin);
        }

        var wallet = await _viKDpayRepository.FirstOrDefaultAsync(x => x.NguoiDungId == nguoiDungId);
        var isNew = wallet == null;
        if (wallet == null)
        {
            var shortCode = Math.Abs(nguoiDungId.GetHashCode()) % 1000000;
            var maVi = $"KDPAY{shortCode:D6}";
            wallet = new ViKDpay(GuidGenerator.Create(), nguoiDungId, maVi);
        }

        if (wallet.DaKichHoat && !tuDongTuShop)
        {
            return wallet;
        }

        wallet.KichHoat(cleanPhone, pinHash, Clock.Now);

        if (!string.IsNullOrWhiteSpace(soTaiKhoan))
        {
            wallet.SoTaiKhoanNganHang = soTaiKhoan.Trim();
        }
        if (!string.IsNullOrWhiteSpace(tenNganHang))
        {
            wallet.TenNganHang = tenNganHang.Trim();
        }
        if (!string.IsNullOrWhiteSpace(tenChuTaiKhoan))
        {
            wallet.TenChuTaiKhoan = tenChuTaiKhoan.Trim().ToUpperInvariant();
        }

        if (isNew)
        {
            await _viKDpayRepository.InsertAsync(wallet);
        }
        else
        {
            await _viKDpayRepository.UpdateAsync(wallet);
        }

        // Trường hợp (d): Nếu người dùng đã mở Gian hàng trước khi kích hoạt Ví KDpay -> Hợp nhất ngay số dư Shop vào Ví KDpay
        await DongBoVoiGianHangAsync(wallet);

        var moTaKichHoat = wallet.SoDuKhaDung > 0
            ? $"⚡ Kích hoạt Ví KDpay thành công (SĐT: {cleanPhone}) & Hợp nhất {wallet.SoDuKhaDung:N0}đ từ Gian hàng"
            : (tuDongTuShop
                ? $"⚡ Tự động kích hoạt & liên kết Ví KDpay khi mở Gian hàng (SĐT: {cleanPhone})"
                : $"⚡ Kích hoạt Ví KDpay thành công (SĐT liên kết: {cleanPhone})");

        var tx = new GiaoDichKDpay(
            GuidGenerator.Create(),
            wallet.Id,
            nguoiDungId,
            $"TXN{Clock.Now:yyMMddHHmmss}{Random.Shared.Next(100, 999)}",
            GiaoDichKDpay.LoaiNapTien,
            0m,
            wallet.SoDuKhaDung,
            moTaKichHoat,
            null
        );
        await _giaoDichKDpayRepository.InsertAsync(tx);

        return wallet;
    }

    /// <summary>
    /// Lấy Ví KDpay đã kích hoạt (ném UserFriendlyException nếu chưa kích hoạt)
    /// </summary>
    public async Task<ViKDpay> GetOrCreateWalletAsync(Guid nguoiDungId)
    {
        var wallet = await GetWalletOrNullAsync(nguoiDungId);
        if (wallet == null || !wallet.DaKichHoat)
        {
            throw new UserFriendlyException("Bạn chưa kích hoạt Ví KDpay! Vui lòng kích hoạt Ví KDpay trước khi thực hiện giao dịch này.");
        }

        return wallet;
    }

    private async Task DongBoVoiGianHangAsync(ViKDpay wallet)
    {
        var shop = await _cuaHangRepository.FirstOrDefaultAsync(x => x.ChuSoHuuId == wallet.NguoiDungId);
        if (shop != null)
        {
            var viCuaHang = await _viCuaHangRepository.FirstOrDefaultAsync(x => x.CuaHangId == shop.Id);
            if (viCuaHang != null)
            {
                // Lấy số dư lớn nhất giữa 2 bên để không làm mất tiền doanh thu bán hàng đã tích lũy của Shop
                var maxKhaDung = Math.Max(wallet.SoDuKhaDung, viCuaHang.SoDuKhaDung);
                var changed = false;

                if (wallet.SoDuKhaDung != maxKhaDung || wallet.TongTienDaRut < viCuaHang.TongTienDaRut)
                {
                    wallet.SoDuKhaDung = maxKhaDung;
                    wallet.TongTienDaRut = Math.Max(wallet.TongTienDaRut, viCuaHang.TongTienDaRut);
                    changed = true;
                }

                if (viCuaHang.SoDuKhaDung != maxKhaDung)
                {
                    viCuaHang.SoDuKhaDung = maxKhaDung;
                    await _viCuaHangRepository.UpdateAsync(viCuaHang);
                }

                if (changed)
                {
                    await _viKDpayRepository.UpdateAsync(wallet);
                }
            }
        }
    }

    private async Task DongBoSangGianHangSauBienDongAsync(ViKDpay wallet)
    {
        var shop = await _cuaHangRepository.FirstOrDefaultAsync(x => x.ChuSoHuuId == wallet.NguoiDungId);
        if (shop != null)
        {
            var viCuaHang = await _viCuaHangRepository.FirstOrDefaultAsync(x => x.CuaHangId == shop.Id);
            if (viCuaHang != null)
            {
                // Chỉ đồng bộ Số dư khả dụng & Tổng đã rút; giữ nguyên SoDuTamGiu (Escrow đơn hàng) của Shop
                viCuaHang.SoDuKhaDung = wallet.SoDuKhaDung;
                viCuaHang.TongTienDaRut = Math.Max(viCuaHang.TongTienDaRut, wallet.TongTienDaRut);
                await _viCuaHangRepository.UpdateAsync(viCuaHang);
            }
        }
    }

    /// <summary>
    /// Nạp tiền vào Ví KDpay
    /// </summary>
    public async Task<ViKDpay> NapTienAsync(Guid nguoiDungId, decimal soTien, string moTa = "Nạp tiền vào ví KDpay qua VietQR")
    {
        if (soTien <= 0) throw new UserFriendlyException("Số tiền nạp phải lớn hơn 0đ!");

        var wallet = await GetOrCreateWalletAsync(nguoiDungId);
        wallet.CongTien(soTien, moTa);
        wallet.TongTienDaNap += soTien;
        await _viKDpayRepository.UpdateAsync(wallet, autoSave: true);

        var maGiaoDich = $"TXN{Clock.Now:yyMMddHHmmss}{Random.Shared.Next(100, 999)}";
        var tx = new GiaoDichKDpay(
            GuidGenerator.Create(),
            wallet.Id,
            nguoiDungId,
            maGiaoDich,
            GiaoDichKDpay.LoaiNapTien,
            soTien,
            wallet.SoDuKhaDung,
            moTa,
            null
        );
        await _giaoDichKDpayRepository.InsertAsync(tx, autoSave: true);

        // Đồng bộ sang gian hàng
        await DongBoSangGianHangSauBienDongAsync(wallet);

        return wallet;
    }

    /// <summary>
    /// Thanh toán đơn hàng trực tiếp bằng Ví KDpay (1 chạm)
    /// </summary>
    public async Task<ViKDpay> ThanhToanDonHangAsync(Guid nguoiDungId, decimal soTien, string maDon)
    {
        if (soTien <= 0) return await GetOrCreateWalletAsync(nguoiDungId);

        var wallet = await GetOrCreateWalletAsync(nguoiDungId);
        wallet.TruTien(soTien, $"Thanh toán đơn hàng #{maDon}");
        wallet.TongTienDaChi += soTien;
        await _viKDpayRepository.UpdateAsync(wallet);

        var maGiaoDich = $"TXN{Clock.Now:yyMMddHHmmss}{Random.Shared.Next(100, 999)}";
        var tx = new GiaoDichKDpay(
            GuidGenerator.Create(),
            wallet.Id,
            nguoiDungId,
            maGiaoDich,
            GiaoDichKDpay.LoaiThanhToanDonHang,
            -soTien,
            wallet.SoDuKhaDung,
            $"Thanh toán đơn hàng #{maDon} bằng Ví KDpay",
            maDon
        );
        await _giaoDichKDpayRepository.InsertAsync(tx);

        // Đồng bộ số dư mới sang gian hàng (nếu tài khoản này sở hữu shop)
        await DongBoSangGianHangSauBienDongAsync(wallet);

        return wallet;
    }

    /// <summary>
    /// Hoàn tiền 100% về Ví KDpay khi khách hủy đơn hoặc trả hàng thành công
    /// </summary>
    public async Task<ViKDpay> HoanTienHuyDonAsync(Guid nguoiDungId, decimal soTien, string maDon, string lyDo = "Khách hàng hủy đơn")
    {
        if (soTien <= 0) return await GetOrCreateWalletAsync(nguoiDungId);

        var wallet = await GetOrCreateWalletAsync(nguoiDungId);
        wallet.CongTien(soTien, $"Hoàn tiền đơn hàng #{maDon}");
        wallet.TongTienDaNhan += soTien;
        await _viKDpayRepository.UpdateAsync(wallet);

        var maGiaoDich = $"TXN{Clock.Now:yyMMddHHmmss}{Random.Shared.Next(100, 999)}";
        var tx = new GiaoDichKDpay(
            GuidGenerator.Create(),
            wallet.Id,
            nguoiDungId,
            maGiaoDich,
            GiaoDichKDpay.LoaiHoanTienHuyDon,
            soTien,
            wallet.SoDuKhaDung,
            $"💰 Hoàn tiền {soTien:N0}đ vào Ví KDpay do hủy đơn #{maDon} ({lyDo})",
            maDon
        );
        await _giaoDichKDpayRepository.InsertAsync(tx);

        // Đồng bộ sang gian hàng
        await DongBoSangGianHangSauBienDongAsync(wallet);

        return wallet;
    }

    /// <summary>
    /// Quyết toán tiền bán hàng vào Ví KDpay của người bán (Shop Owner) sau khi khách nhận hàng thành công
    /// </summary>
    public async Task<ViKDpay?> NhanTienBanHangAsync(Guid chuShopId, decimal soTienThucNhan, string maDon)
    {
        var wallet = await GetWalletOrNullAsync(chuShopId);
        if (wallet == null || !wallet.DaKichHoat) return null;
        if (soTienThucNhan <= 0) return wallet;

        wallet.CongTien(soTienThucNhan, $"Doanh thu bán hàng #{maDon}");
        wallet.TongTienDaNhan += soTienThucNhan;
        await _viKDpayRepository.UpdateAsync(wallet);

        var maGiaoDich = $"TXN{Clock.Now:yyMMddHHmmss}{Random.Shared.Next(100, 999)}";
        var tx = new GiaoDichKDpay(
            GuidGenerator.Create(),
            wallet.Id,
            chuShopId,
            maGiaoDich,
            GiaoDichKDpay.LoaiNhanTienBanHang,
            soTienThucNhan,
            wallet.SoDuKhaDung,
            $"💵 Doanh thu bán hàng đơn #{maDon} (Khách đã nhận hàng)",
            maDon
        );
        await _giaoDichKDpayRepository.InsertAsync(tx);

        // Đồng bộ sang gian hàng
        await DongBoSangGianHangSauBienDongAsync(wallet);

        return wallet;
    }

    /// <summary>
    /// Tự động giải ngân tức thì (Cơ chế A: dưới 50.000.000đ sau khi đã xác thực PIN / OTP)
    /// </summary>
    public async Task<ViKDpay> RutTienTuDongThanhCongAsync(
        Guid nguoiDungId,
        decimal soTien,
        string soTaiKhoan,
        string tenNganHang,
        string tenChuTaiKhoan,
        string phuongThucXacThuc)
    {
        if (soTien < 50000)
        {
            throw new UserFriendlyException("Số tiền rút tối thiểu là 50.000đ!");
        }

        var wallet = await GetOrCreateWalletAsync(nguoiDungId);
        wallet.TruTien(soTien, $"Rút tiền tự động về {tenNganHang}");
        wallet.TongTienDaRut += soTien;
        wallet.SoTaiKhoanNganHang = soTaiKhoan;
        wallet.TenNganHang = tenNganHang;
        wallet.TenChuTaiKhoan = tenChuTaiKhoan.ToUpperInvariant();
        await _viKDpayRepository.UpdateAsync(wallet, autoSave: true);

        var maGiaoDich = $"TXN{Clock.Now:yyMMddHHmmss}{Random.Shared.Next(100, 999)}";
        var tx = new GiaoDichKDpay(
            GuidGenerator.Create(),
            wallet.Id,
            nguoiDungId,
            maGiaoDich,
            GiaoDichKDpay.LoaiRutTien,
            -soTien,
            wallet.SoDuKhaDung,
            $"[Giải ngân tức thì - {phuongThucXacThuc}] Rút tiền về {tenNganHang} ({soTaiKhoan} - {tenChuTaiKhoan.ToUpperInvariant()})",
            null,
            "ThanhCong"
        );
        await _giaoDichKDpayRepository.InsertAsync(tx, autoSave: true);

        await DongBoSangGianHangSauBienDongAsync(wallet);
        return wallet;
    }

    /// <summary>
    /// Rút tiền từ Ví KDpay về tài khoản ngân hàng cá nhân (Chờ Admin duyệt với lệnh >= 50.000.000đ)
    /// </summary>
    public async Task<ViKDpay> RutTienAsync(Guid nguoiDungId, decimal soTien, string soTaiKhoan, string tenNganHang, string tenChuTaiKhoan)
    {
        if (soTien < 50000)
        {
            throw new UserFriendlyException("Số tiền rút tối thiểu là 50.000đ!");
        }

        var wallet = await GetOrCreateWalletAsync(nguoiDungId);
        wallet.DongBangTien(soTien);
        wallet.SoTaiKhoanNganHang = soTaiKhoan;
        wallet.TenNganHang = tenNganHang;
        wallet.TenChuTaiKhoan = tenChuTaiKhoan;
        await _viKDpayRepository.UpdateAsync(wallet, autoSave: true);

        var maGiaoDich = $"TXN{Clock.Now:yyMMddHHmmss}{Random.Shared.Next(100, 999)}";
        var tx = new GiaoDichKDpay(
            GuidGenerator.Create(),
            wallet.Id,
            nguoiDungId,
            maGiaoDich,
            GiaoDichKDpay.LoaiRutTien,
            -soTien,
            wallet.SoDuKhaDung,
            $"Rút tiền về {tenNganHang} ({soTaiKhoan} - {tenChuTaiKhoan.ToUpper()})",
            null,
            "ChoXuLy"
        );
        await _giaoDichKDpayRepository.InsertAsync(tx, autoSave: true);

        // Đồng bộ sang gian hàng
        await DongBoSangGianHangSauBienDongAsync(wallet);

        return wallet;
    }
}
