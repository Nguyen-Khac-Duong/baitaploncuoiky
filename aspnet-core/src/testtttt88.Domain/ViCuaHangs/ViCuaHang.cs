using Volo.Abp.Data;
using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace testtttt88.ViCuaHangs;

/// <summary>
/// Ví số dư của Gian Hàng (Seller Wallet & Escrow Balance)
/// </summary>
public class ViCuaHang : FullAuditedAggregateRoot<Guid>
{
    public Guid CuaHangId { get; set; }

    /// <summary>
    /// Số dư khả dụng (Đã đối soát xong sau khi đơn hoàn thành, Shop có thể rút tiền)
    /// </summary>
    public decimal SoDuKhaDung { get; set; }

    /// <summary>
    /// Số dư tạm giữ (Escrow - Tiền của các đơn hàng đang giao, chưa hoàn tất)
    /// </summary>
    public decimal SoDuTamGiu { get; set; }

    /// <summary>
    /// Tổng tiền shop đã rút thành công về tài khoản ngân hàng
    /// </summary>
    public decimal TongTienDaRut { get; set; }

    public ViCuaHang()
    {
    }

    public ViCuaHang(Guid id, Guid cuaHangId) : base(id)
    {
        CuaHangId = cuaHangId;
        SoDuKhaDung = 0;
        SoDuTamGiu = 0;
        TongTienDaRut = 0;
    }

    /// <summary>
    /// Nhận tiền đơn hàng mới vào quỹ tạm giữ (Escrow)
    /// </summary>
    public void CongTienTamGiu(decimal soTien)
    {
        if (soTien < 0) throw new BusinessException("SoTienKhongDuocAm");
        if (soTien == 0) return; // Đơn 0đ (áp voucher giảm 100%)
        SoDuTamGiu += soTien;
    }

    /// <summary>
    /// Ghi có sau khi cấn trừ phần còn nợ, giữ riêng số dư cũ chưa đối chiếu.
    /// </summary>
    public void GhiCoKhaDung(decimal amount)
    {
        if (amount < 0) throw new UserFriendlyException("Số tiền ghi có không hợp lệ.");
        var before = Math.Min(SoDuKhaDung, this.GetProperty<decimal>("KdeAvailable"));
        SoDuKhaDung += amount;
        this.SetProperty("KdeAvailable", before + amount);
    }

    public void QuyetToanDonHang(decimal tienThucNhan, decimal tienTamGiuGoc)
    {
        if (tienThucNhan < 0 || tienThucNhan > tienTamGiuGoc)
            throw new UserFriendlyException("Giá trị quyết toán không hợp lệ.");
        HuyDonTamGiu(tienTamGiuGoc);
        GhiCoKhaDung(tienThucNhan);
    }

    // Chỉ giải ngân khoản đã đối soát riêng, không chi lại số dư từng sao chép sang KDpay.
    public decimal CoTheChuyen() =>
        Math.Max(0, Math.Min(SoDuKhaDung, this.GetProperty<decimal>("KdeAvailable")));

    /// <summary>
    /// Hủy đơn hàng đang giao: Trừ quỹ tạm giữ trả lại Buyer
    /// </summary>
    public void HuyDonTamGiu(decimal soTien)
    {
        if (soTien < 0 || SoDuTamGiu < soTien)
            throw new UserFriendlyException("Tiền tạm giữ không khớp. Cần đối chiếu trước khi xử lý.");
        SoDuTamGiu -= soTien;
    }

    /// <summary>
    /// Khấu trừ số dư khả dụng khi tạo lệnh rút tiền (đóng băng số tiền chờ Admin phê duyệt)
    /// </summary>
    public void TruTienRut(decimal soTien)
    {
        if (soTien <= 0) throw new BusinessException("SoTienPhaiLonHon0");
        if (CoTheChuyen() < soTien)
            throw new UserFriendlyException("Vượt số tiền đã đối soát có thể chuyển.");
        this.SetProperty("KdeAvailable", CoTheChuyen() - soTien);

        SoDuKhaDung -= soTien;
    }

    /// <summary>
    /// Ghi nhận rút tiền thành công sau khi Admin sàn phê duyệt giải ngân thực tế
    /// </summary>
    public void XacNhanRutTienThanhCong(decimal soTien)
    {
        if (soTien <= 0) throw new BusinessException("SoTienPhaiLonHon0");
        TongTienDaRut += soTien;
    }

    /// <summary>
    /// Hoàn lại tiền vào số dư khả dụng nếu lệnh rút tiền bị Admin từ chối
    /// </summary>
    public void HoanTienRutBiTuChoi(decimal soTien, bool restoreAvailable = false)
    {
        if (restoreAvailable) this.SetProperty("KdeAvailable", CoTheChuyen() + soTien);
        SoDuKhaDung += soTien;
    }

    /// <summary>
    /// Khấu trừ số dư khả dụng khi chấp nhận hoàn tiền đơn hàng đã hoàn thành (cho phép ghi nợ âm nếu shop đã rút tiền trước đó)
    /// </summary>
    public void HoanTienDonDaQuyetToan(decimal tienThucNhan)
    {
        if (tienThucNhan <= 0) return;
        this.SetProperty("KdeAvailable", Math.Min(SoDuKhaDung, this.GetProperty<decimal>("KdeAvailable")) - tienThucNhan);
        SoDuKhaDung -= tienThucNhan;
    }
}

