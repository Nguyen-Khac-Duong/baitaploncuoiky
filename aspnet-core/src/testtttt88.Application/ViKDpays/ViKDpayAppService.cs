using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using testtttt88.CuaHangs;
using testtttt88.ViCuaHangs;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;
using Volo.Abp.Users;

namespace testtttt88.ViKDpays;

[Authorize]
public class ViKDpayAppService : testtttt88AppService, IViKDpayAppService
{
    private const decimal NguongOtp = 10_000_000m;
    private const decimal NguongAdminDuyet = 50_000_000m;

    private readonly ViKDpayManager _viKDpayManager;
    private readonly ViCuaHangManager _viCuaHangManager;
    private readonly IRepository<ViKDpay, Guid> _viKDpayRepository;
    private readonly IRepository<GiaoDichKDpay, Guid> _giaoDichKDpayRepository;
    private readonly IRepository<CuaHang, Guid> _cuaHangRepository;
    private readonly IRepository<ViCuaHang, Guid> _viCuaHangRepository;
    private readonly IRepository<GiaoDichVi, Guid> _giaoDichViRepository;
    private readonly IRepository<YeuCauRutTien, Guid> _yeuCauRutTienRepository;
    private readonly IdentityUserManager _userManager;
    private readonly IMemoryCache _memoryCache;
    private readonly IConfiguration _configuration;

    public ViKDpayAppService(
        ViKDpayManager viKDpayManager,
        ViCuaHangManager viCuaHangManager,
        IRepository<ViKDpay, Guid> viKDpayRepository,
        IRepository<GiaoDichKDpay, Guid> giaoDichKDpayRepository,
        IRepository<CuaHang, Guid> cuaHangRepository,
        IRepository<ViCuaHang, Guid> viCuaHangRepository,
        IRepository<GiaoDichVi, Guid> giaoDichViRepository,
        IRepository<YeuCauRutTien, Guid> yeuCauRutTienRepository,
        IdentityUserManager userManager,
        IMemoryCache memoryCache,
        IConfiguration configuration)
    {
        _viKDpayManager = viKDpayManager;
        _viCuaHangManager = viCuaHangManager;
        _viKDpayRepository = viKDpayRepository;
        _giaoDichKDpayRepository = giaoDichKDpayRepository;
        _cuaHangRepository = cuaHangRepository;
        _viCuaHangRepository = viCuaHangRepository;
        _giaoDichViRepository = giaoDichViRepository;
        _yeuCauRutTienRepository = yeuCauRutTienRepository;
        _userManager = userManager;
        _memoryCache = memoryCache;
        _configuration = configuration;
    }

    private sealed class OtpCacheEntry
    {
        public string Code { get; set; } = string.Empty;
        public int FailedAttempts { get; set; }
    }

    /// <summary>
    /// Lấy thông tin Ví KDpay của người dùng hiện tại (hoặc trạng thái chưa kích hoạt)
    /// </summary>
    public async Task<ViKDpayDto> GetMyWalletAsync()
    {
        if (CurrentUser.IsInRole("ShopStaff") || CurrentUser.IsInRole("CarrierLead") || CurrentUser.IsInRole("CarrierShipper"))
        {
            throw new UserFriendlyException("Tài khoản nội bộ (Nhân viên Shop / ĐVVC) không có quyền sử dụng Ví điện tử KDpay cá nhân!");
        }
        var userId = CurrentUser.GetId();
        var wallet = await _viKDpayManager.GetWalletOrNullAsync(userId);
        var shop = await _cuaHangRepository.FirstOrDefaultAsync(x => x.ChuSoHuuId == userId);

        if (wallet == null || !wallet.DaKichHoat)
        {
            decimal shopBalance = 0;
            if (shop != null)
            {
                var viCuaHang = await _viCuaHangRepository.FirstOrDefaultAsync(x => x.CuaHangId == shop.Id);
                shopBalance = viCuaHang?.SoDuKhaDung ?? 0;
            }

            return new ViKDpayDto
            {
                Id = wallet?.Id ?? Guid.Empty,
                NguoiDungId = userId,
                MaVi = wallet?.MaVi ?? "CHUA-KICH-HOAT",
                DaKichHoat = false,
                SoDuKhaDung = shopBalance,
                CoShopLienKet = shop != null,
                TenShopLienKet = shop?.Ten,
                GiaoDichGanNhat = new List<GiaoDichKDpayDto>()
            };
        }

        var recentTxs = await GetLichSuGiaoDichAsync("all");

        decimal choDuyetRut = wallet.SoDuDongBang;
        if (shop != null)
        {
            var rutQuery = await _yeuCauRutTienRepository.GetQueryableAsync();
            choDuyetRut += await AsyncExecuter.SumAsync(
                rutQuery.Where(x => x.CuaHangId == shop.Id && x.TrangThai == YeuCauRutTien.TrangThaiChoDuyet),
                x => (decimal?)x.SoTien
            ) ?? 0m;
        }

        var tongDaRutTrongNgay = await GetTongDaRutTrongNgayAsync(userId);

        return new ViKDpayDto
        {
            Id = wallet.Id,
            NguoiDungId = wallet.NguoiDungId,
            MaVi = wallet.MaVi,
            SoDuKhaDung = wallet.SoDuKhaDung,
            SoDuDongBang = wallet.SoDuDongBang,
            TienDangChoDuyetRut = choDuyetRut,
            TongDaRutTrongNgay = tongDaRutTrongNgay,
            TongTienDaNap = wallet.TongTienDaNap,
            TongTienDaRut = wallet.TongTienDaRut,
            TongTienDaChi = wallet.TongTienDaChi,
            TongTienDaNhan = wallet.TongTienDaNhan,
            SoTaiKhoanNganHang = wallet.SoTaiKhoanNganHang,
            TenNganHang = wallet.TenNganHang,
            TenChuTaiKhoan = wallet.TenChuTaiKhoan,
            DaKichHoat = true,
            DaCoPin = !string.IsNullOrWhiteSpace(wallet.MaPinHash),
            EmailLienKet = CurrentUser.Email,
            SoDienThoaiLienKet = wallet.SoDienThoaiLienKet,
            NgayKichHoat = wallet.NgayKichHoat,
            CoShopLienKet = shop != null,
            TenShopLienKet = shop?.Ten,
            GiaoDichGanNhat = recentTxs.Take(50).ToList()
        };
    }

    /// <summary>
    /// Kích hoạt Ví KDpay chính thức cho tài khoản người dùng
    /// </summary>
    public async Task<ViKDpayDto> KichHoatViAsync(KichHoatViKDpayInputDto input)
    {
        var userId = CurrentUser.GetId();
        await _viKDpayManager.KichHoatViAsync(
            userId,
            input.SoDienThoai,
            input.MaPin,
            input.TenNganHang,
            input.SoTaiKhoanNganHang,
            input.TenChuTaiKhoan
        );

        try
        {
            if (CurrentUnitOfWork != null)
            {
                await CurrentUnitOfWork.SaveChangesAsync();
            }
        }
        catch (Volo.Abp.Data.AbpDbConcurrencyException)
        {
            throw new UserFriendlyException("Giao dịch ví đang được xử lý đồng thời ở một phiên khác, vui lòng kiểm tra lại số dư!");
        }

        return await GetMyWalletAsync();
    }

    /// <summary>
    /// Nạp tiền vào Ví KDpay (VietQR hoặc mô phỏng thanh toán trực tiếp)
    /// </summary>
    public async Task<ViKDpayDto> NapTienAsync(NapTienKDpayInputDto input)
    {
        var userId = CurrentUser.GetId();
        if (input.SoTien <= 0)
        {
            throw new UserFriendlyException("Số tiền nạp tối thiểu là 10.000đ!");
        }

        await _viKDpayManager.NapTienAsync(
            userId,
            input.SoTien,
            string.IsNullOrWhiteSpace(input.MoTa) ? "Nạp tiền vào Ví KDpay" : input.MoTa
        );

        try
        {
            if (CurrentUnitOfWork != null)
            {
                await CurrentUnitOfWork.SaveChangesAsync();
            }
        }
        catch (Volo.Abp.Data.AbpDbConcurrencyException)
        {
            throw new UserFriendlyException("Giao dịch ví đang được xử lý đồng thời ở một phiên khác, vui lòng kiểm tra lại số dư!");
        }

        return await GetMyWalletAsync();
    }

    public async Task<ViKDpayDto> ThietLapPinAsync(ThietLapPinKDpayInputDto input)
    {
        var userId = CurrentUser.GetId();
        await _viKDpayManager.ThietLapPinAsync(userId, input.MaPin);
        try
        {
            if (CurrentUnitOfWork != null)
            {
                await CurrentUnitOfWork.SaveChangesAsync();
            }
        }
        catch (Volo.Abp.Data.AbpDbConcurrencyException)
        {
            throw new UserFriendlyException("Giao dịch ví đang được xử lý đồng thời ở một phiên khác, vui lòng kiểm tra lại số dư!");
        }

        return await GetMyWalletAsync();
    }

    public async Task<ViKDpayDto> DoiPinAsync(DoiPinKDpayInputDto input)
    {
        var userId = CurrentUser.GetId();
        await _viKDpayManager.DoiPinAsync(userId, input.MaPinCu, input.MaPinMoi);
        try
        {
            if (CurrentUnitOfWork != null)
            {
                await CurrentUnitOfWork.SaveChangesAsync();
            }
        }
        catch (Volo.Abp.Data.AbpDbConcurrencyException)
        {
            throw new UserFriendlyException("Giao dịch ví đang được xử lý đồng thời ở một phiên khác, vui lòng kiểm tra lại số dư!");
        }

        return await GetMyWalletAsync();
    }

    public async Task<ViKDpayDto> DatLaiPinBangMatKhauAsync(DatLaiPinBangMatKhauInputDto input)
    {
        var userId = CurrentUser.GetId();
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
        {
            throw new UserFriendlyException("Không tìm thấy tài khoản người dùng!");
        }

        if (string.IsNullOrWhiteSpace(input.MatKhauDangNhap) || !await _userManager.CheckPasswordAsync(user, input.MatKhauDangNhap))
        {
            throw new UserFriendlyException("Mật khẩu đăng nhập không chính xác!");
        }

        await _viKDpayManager.DatLaiPinAsync(userId, input.MaPinMoi);
        _memoryCache.Remove($"KDPAY_PIN_FAIL_{userId}");
        try
        {
            if (CurrentUnitOfWork != null)
            {
                await CurrentUnitOfWork.SaveChangesAsync();
            }
        }
        catch (Volo.Abp.Data.AbpDbConcurrencyException)
        {
            throw new UserFriendlyException("Giao dịch ví đang được xử lý đồng thời ở một phiên khác, vui lòng kiểm tra lại số dư!");
        }

        return await GetMyWalletAsync();
    }

    private async Task<decimal> GetTongDaRutTrongNgayAsync(Guid userId)
    {
        var todayStart = Clock.Now.Date;
        var kdQuery = await _giaoDichKDpayRepository.GetQueryableAsync();
        // Chỉ cộng dồn các lệnh tự động giải ngân trong ngày (không tính các lệnh >= 50tr đã qua Admin duyệt)
        return await AsyncExecuter.SumAsync(
            kdQuery.Where(x =>
                x.NguoiDungId == userId &&
                x.LoaiGiaoDich == GiaoDichKDpay.LoaiRutTien &&
                x.TrangThai == "ThanhCong" &&
                x.MoTa.Contains("Giải ngân tức thì") &&
                x.CreationTime >= todayStart),
            x => (decimal?)Math.Abs(x.SoTien)
        ) ?? 0m;
    }

    public async Task<KetQuaGuiOtpDto> GuiOtpRutTienAsync(decimal soTien)
    {
        var userId = CurrentUser.GetId();
        var wallet = await _viKDpayManager.GetOrCreateWalletAsync(userId);
        var tongDaRutTrongNgay = await GetTongDaRutTrongNgayAsync(userId);
        if (tongDaRutTrongNgay + soTien < NguongOtp)
        {
            throw new UserFriendlyException("Tổng rút trong ngày dưới 10.000.000đ chỉ cần mã PIN, không cần Email OTP!");
        }
        if (soTien > wallet.SoDuKhaDung)
        {
            throw new UserFriendlyException($"Số dư khả dụng ({wallet.SoDuKhaDung:N0}đ) không đủ để rút {soTien:N0}đ!");
        }

        var user = await _userManager.FindByIdAsync(userId.ToString());
        var email = user?.Email?.Trim();
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
        {
            throw new UserFriendlyException("Tài khoản của bạn chưa có Email hợp lệ để nhận mã OTP!");
        }

        var smtpHost = _configuration["SmtpSettings:Host"] ?? "smtp.gmail.com";
        var smtpPort = int.TryParse(_configuration["SmtpSettings:Port"], out var p) ? p : 587;
        var enableSsl = !bool.TryParse(_configuration["SmtpSettings:EnableSsl"], out var ssl) || ssl;
        var smtpUser = _configuration["SmtpSettings:UserName"]?.Trim();
        var smtpPass = _configuration["SmtpSettings:Password"]?.Trim();
        var fromName = _configuration["SmtpSettings:FromName"] ?? "KDpay Security";

        if (string.IsNullOrWhiteSpace(smtpUser) || string.IsNullOrWhiteSpace(smtpPass))
        {
            throw new UserFriendlyException("Hệ thống chưa cấu hình Gmail SMTP (SmtpSettings:UserName / Password trong appsettings.json). Vui lòng điền Email và App Password 16 ký tự để gửi OTP thật!");
        }

        var otp = Random.Shared.Next(100000, 999999).ToString();
        var cacheKey = $"KDPAY_OTP_WITHDRAW_{userId}";
        _memoryCache.Set(cacheKey, new OtpCacheEntry { Code = otp, FailedAttempts = 0 }, TimeSpan.FromMinutes(5));

        try
        {
            using var client = new SmtpClient(smtpHost, smtpPort)
            {
                EnableSsl = enableSsl,
                Credentials = new NetworkCredential(smtpUser, smtpPass)
            };

            using var mail = new MailMessage
            {
                From = new MailAddress(smtpUser, fromName),
                Subject = $"[KDpay] Mã OTP xác nhận rút {soTien:N0}đ",
                IsBodyHtml = true,
                Body = $@"
                    <div style=""font-family: Arial, sans-serif; max-width: 520px; margin: 0 auto; padding: 24px; border: 1px solid #e2e8f0; border-radius: 12px;"">
                        <h2 style=""color: #4f46e5; margin-top: 0;"">🔐 Xác thực giao dịch rút tiền KDpay</h2>
                        <p>Bạn đang thực hiện lệnh rút tiền trị giá <strong style=""color: #dc2626;"">{soTien:N0} VNĐ</strong> từ Ví KDpay.</p>
                        <p>Mã xác thực OTP của bạn là:</p>
                        <div style=""font-size: 32px; font-weight: bold; letter-spacing: 8px; color: #0f172a; background: #f1f5f9; padding: 16px; text-align: center; border-radius: 8px; margin: 16px 0;"">{otp}</div>
                        <p style=""color: #64748b; font-size: 13px;"">Mã OTP có hiệu lực trong <strong>5 phút</strong>. Tuyệt đối không chia sẻ mã này cho bất kỳ ai.</p>
                    </div>"
            };
            mail.To.Add(email);
            await client.SendMailAsync(mail);
        }
        catch (Exception ex)
        {
            throw new UserFriendlyException($"Không thể gửi Email OTP tới {email}. Vui lòng kiểm tra lại cấu hình Gmail SMTP/App Password ({ex.Message})!");
        }

        return new KetQuaGuiOtpDto
        {
            ThanhCong = true,
            ThongBao = $"Đã gửi mã OTP 6 số tới email {MaskEmail(email)}. Vui lòng kiểm tra hộp thư!",
            EmailNhan = MaskEmail(email),
            HetHanSauGiay = 300
        };
    }

    private static string MaskEmail(string email)
    {
        var parts = email.Split('@');
        if (parts.Length != 2 || parts[0].Length <= 2) return email;
        return $"{parts[0][..2]}***@{parts[1]}";
    }

    private void VerifyPinWithLockout(Guid userId, ViKDpay wallet, string? maPin)
    {
        if (string.IsNullOrWhiteSpace(wallet.MaPinHash))
        {
            throw new UserFriendlyException("Ví của bạn chưa thiết lập mã PIN 6 số! Vui lòng thiết lập mã PIN trước khi rút tiền.");
        }

        var failKey = $"KDPAY_PIN_FAIL_{userId}";
        var fails = _memoryCache.Get<int>(failKey);
        if (fails >= 5)
        {
            throw new UserFriendlyException("Bạn đã nhập sai mã PIN quá 5 lần. Vui lòng thử lại sau 5 phút hoặc dùng chức năng Quên PIN!");
        }

        if (!_viKDpayManager.VerifyPinHash(wallet, maPin))
        {
            fails++;
            _memoryCache.Set(failKey, fails, TimeSpan.FromMinutes(5));
            throw new UserFriendlyException($"Mã PIN không chính xác! (Còn {Math.Max(0, 5 - fails)} lần thử)");
        }

        _memoryCache.Remove(failKey);
    }

    private void VerifyWithdrawOtp(Guid userId, string? maOtp)
    {
        var cacheKey = $"KDPAY_OTP_WITHDRAW_{userId}";
        if (!_memoryCache.TryGetValue<OtpCacheEntry>(cacheKey, out var entry) || entry == null)
        {
            throw new UserFriendlyException("Mã Email OTP chưa được gửi hoặc đã hết hạn (5 phút). Vui lòng bấm gửi lại mã OTP!");
        }

        var cleanOtp = (maOtp ?? string.Empty).Trim();
        if (!string.Equals(entry.Code, cleanOtp, StringComparison.Ordinal))
        {
            entry.FailedAttempts++;
            if (entry.FailedAttempts >= 5)
            {
                _memoryCache.Remove(cacheKey);
                throw new UserFriendlyException("Bạn đã nhập sai mã OTP 5 lần. Vui lòng bấm gửi lại mã OTP mới!");
            }
            _memoryCache.Set(cacheKey, entry, TimeSpan.FromMinutes(5));
            throw new UserFriendlyException($"Mã Email OTP không chính xác! (Còn {5 - entry.FailedAttempts} lần thử)");
        }

        _memoryCache.Remove(cacheKey);
    }

    /// <summary>
    /// Tạo yêu cầu rút tiền từ Ví KDpay theo Cơ chế A (3 tầng bảo mật):
    /// - Dưới 10tr: PIN 6 số -> Giải ngân tức thì
    /// - Từ 10tr đến dưới 50tr: PIN + Email OTP -> Giải ngân tức thì
    /// - Từ 50tr trở lên: PIN + Email OTP -> Đóng băng chờ Admin duyệt
    /// </summary>
    public async Task<ViKDpayDto> RutTienAsync(RutTienKDpayInputDto input)
    {
        var userId = CurrentUser.GetId();
        if (input.SoTien < 50000)
        {
            throw new UserFriendlyException("Số tiền rút tối thiểu là 50.000đ!");
        }

        if (string.IsNullOrWhiteSpace(input.SoTaiKhoan) || string.IsNullOrWhiteSpace(input.TenNganHang) || string.IsNullOrWhiteSpace(input.TenChuTaiKhoan))
        {
            throw new UserFriendlyException("Vui lòng nhập đầy đủ thông tin tài khoản ngân hàng nhận tiền!");
        }

        var wallet = await _viKDpayManager.GetOrCreateWalletAsync(userId);
        VerifyPinWithLockout(userId, wallet, input.MaPin);

        var tongDaRutTrongNgay = await GetTongDaRutTrongNgayAsync(userId);
        var tongCongDonNgay = tongDaRutTrongNgay + input.SoTien;

        if (tongCongDonNgay >= NguongOtp)
        {
            VerifyWithdrawOtp(userId, input.MaOtp);
        }

        var cleanStk = input.SoTaiKhoan.Trim();
        var cleanBank = input.TenNganHang.Trim();
        var cleanOwner = input.TenChuTaiKhoan.Trim().ToUpperInvariant();
        var shop = await _cuaHangRepository.FirstOrDefaultAsync(x => x.ChuSoHuuId == userId);

        if (tongCongDonNgay < NguongAdminDuyet)
        {
            var phuongThuc = tongCongDonNgay >= NguongOtp ? "PIN + Email OTP" : "PIN 6 số";
            var updatedWallet = await _viKDpayManager.RutTienTuDongThanhCongAsync(
                userId,
                input.SoTien,
                cleanStk,
                cleanBank,
                cleanOwner,
                phuongThuc
            );

            if (shop != null)
            {
                var viCuaHang = await _viCuaHangRepository.FirstOrDefaultAsync(x => x.CuaHangId == shop.Id);
                if (viCuaHang != null)
                {
                    await _giaoDichViRepository.InsertAsync(new GiaoDichVi(
                        GuidGenerator.Create(),
                        viCuaHang.Id,
                        shop.Id,
                        GiaoDichVi.LoaiRutTien,
                        -input.SoTien,
                        updatedWallet.SoDuKhaDung,
                        $"[KDpay Giải ngân tức thì - {phuongThuc}] Rút về {cleanBank} ({cleanStk} - {cleanOwner})"
                    ));
                }

                var yeuCauAuto = new YeuCauRutTien(
                    GuidGenerator.Create(),
                    shop.Id,
                    input.SoTien,
                    cleanBank,
                    cleanStk,
                    cleanOwner,
                    $"[Tự động giải ngân KDpay - {phuongThuc}]"
                );
                yeuCauAuto.PheDuyet();
                await _yeuCauRutTienRepository.InsertAsync(yeuCauAuto);
            }
        }
        else
        {
            if (shop != null)
            {
                var yeuCau = await _viCuaHangManager.TaoYeuCauRutTienAsync(
                    shop.Id,
                    input.SoTien,
                    cleanBank,
                    cleanStk,
                    cleanOwner,
                    "Rút tiền từ Ví KDpay (>= 50tr - Đã xác thực PIN + Email OTP)"
                );

                wallet.SoTaiKhoanNganHang = cleanStk;
                wallet.TenNganHang = cleanBank;
                wallet.TenChuTaiKhoan = cleanOwner;
                await _viKDpayRepository.UpdateAsync(wallet);

                await _giaoDichKDpayRepository.InsertAsync(new GiaoDichKDpay(
                    GuidGenerator.Create(),
                    wallet.Id,
                    userId,
                    $"TXN{Clock.Now:yyMMddHHmmss}{Random.Shared.Next(100, 999)}",
                    GiaoDichKDpay.LoaiRutTien,
                    -input.SoTien,
                    wallet.SoDuKhaDung,
                    $"⏳ [Chờ Admin duyệt] Rút tiền về {cleanBank} ({cleanStk} - {cleanOwner}) [#{yeuCau.Id.ToString()[..8]}]",
                    null,
                    "ChoXuLy"
                ), autoSave: true);
            }
            else
            {
                await _viKDpayManager.RutTienAsync(
                    userId,
                    input.SoTien,
                    cleanStk,
                    cleanBank,
                    cleanOwner
                );
            }
        }

        try
        {
            if (CurrentUnitOfWork != null)
            {
                await CurrentUnitOfWork.SaveChangesAsync();
            }
        }
        catch (Volo.Abp.Data.AbpDbConcurrencyException)
        {
            throw new UserFriendlyException("Giao dịch ví đang được xử lý đồng thời ở một phiên khác, vui lòng kiểm tra lại số dư!");
        }

        return await GetMyWalletAsync();
    }

    /// <summary>
    /// Lấy lịch sử giao dịch Ví KDpay có lọc (Hợp nhất cả giao dịch cá nhân và gian hàng nếu có)
    /// </summary>
    public async Task<List<GiaoDichKDpayDto>> GetLichSuGiaoDichAsync(string? loai = null)
    {
        var userId = CurrentUser.GetId();
        var query = await _giaoDichKDpayRepository.GetQueryableAsync();
        query = query.Where(x => x.NguoiDungId == userId);

        if (!string.IsNullOrWhiteSpace(loai) && loai != "all")
        {
            query = query.Where(x => x.LoaiGiaoDich == loai);
        }

        var list = await AsyncExecuter.ToListAsync(query.OrderByDescending(x => x.CreationTime).Take(100));
        var result = list.Select(t => new GiaoDichKDpayDto
        {
            Id = t.Id,
            ViKDpayId = t.ViKDpayId,
            NguoiDungId = t.NguoiDungId,
            MaGiaoDich = t.MaGiaoDich,
            LoaiGiaoDich = t.LoaiGiaoDich,
            SoTien = t.SoTien,
            SoDuSauGiaoDich = t.SoDuSauGiaoDich,
            MoTa = t.MoTa,
            MaDonHangLienQuan = t.MaDonHangLienQuan,
            TrangThai = t.TrangThai,
            CreationTime = t.CreationTime
        }).ToList();

        // Nếu người dùng sở hữu shop, hợp nhất thêm các giao dịch quyết toán / hoàn tiền từ gian hàng
        var shop = await _cuaHangRepository.FirstOrDefaultAsync(x => x.ChuSoHuuId == userId);
        if (shop != null)
        {
            var queryVi = await _giaoDichViRepository.GetQueryableAsync();
            var gdViList = await AsyncExecuter.ToListAsync(
                queryVi.Where(x => x.CuaHangId == shop.Id)
                       .OrderByDescending(x => x.CreationTime)
                       .Take(50)
            );

            foreach (var gd in gdViList)
            {
                // Tránh trùng lặp nếu đã có ghi nhận mã đơn hoặc đã ghi nhận GiaoDichKDpay cùng loại rút tiền
                if (!string.IsNullOrEmpty(gd.MaDonHangLienQuan) &&
                    result.Any(r => r.MaDonHangLienQuan == gd.MaDonHangLienQuan && Math.Abs(r.SoTien) == Math.Abs(gd.SoTien)))
                {
                    continue;
                }
                if (gd.LoaiGiaoDich == GiaoDichVi.LoaiRutTien &&
                    result.Any(r => r.LoaiGiaoDich == GiaoDichKDpay.LoaiRutTien && Math.Abs(r.SoTien) == Math.Abs(gd.SoTien) && Math.Abs((r.CreationTime - gd.CreationTime).TotalMinutes) < 2))
                {
                    continue;
                }

                var loaiKd = gd.LoaiGiaoDich switch
                {
                    GiaoDichVi.LoaiQuyetToan => GiaoDichKDpay.LoaiNhanTienBanHang,
                    GiaoDichVi.LoaiRutTien => GiaoDichKDpay.LoaiRutTien,
                    GiaoDichVi.LoaiTruTamGiuHuyDon => GiaoDichKDpay.LoaiHoanTienHuyDon,
                    _ => gd.LoaiGiaoDich
                };

                if (!string.IsNullOrWhiteSpace(loai) && loai != "all" && loaiKd != loai)
                {
                    continue;
                }

                result.Add(new GiaoDichKDpayDto
                {
                    Id = gd.Id,
                    ViKDpayId = Guid.Empty,
                    NguoiDungId = userId,
                    MaGiaoDich = $"SHOP{gd.CreationTime:yyMMddHHmmss}",
                    LoaiGiaoDich = loaiKd,
                    SoTien = gd.SoTien,
                    SoDuSauGiaoDich = gd.SoDuSauGiaoDich,
                    MoTa = gd.MoTa,
                    MaDonHangLienQuan = gd.MaDonHangLienQuan,
                    TrangThai = "ThanhCong",
                    CreationTime = gd.CreationTime
                });
            }
        }

        return result.OrderByDescending(x => x.CreationTime).Take(100).ToList();
    }
}
