using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace testtttt88.ViKDpays;

/// <summary>
/// Lịch sử biến động số dư Ví KDpay (Ledger Transactions)
/// </summary>
public class GiaoDichKDpay : CreationAuditedEntity<Guid>
{
    public const string LoaiNapTien = "NapTien";
    public const string LoaiThanhToanDonHang = "ThanhToanDonHang";
    public const string LoaiHoanTienHuyDon = "HoanTienHuyDon";
    public const string LoaiNhanTienBanHang = "NhanTienBanHang";
    public const string LoaiRutTien = "RutTien";
    public const string LoaiHoanTienRut = "HoanTienRut";

    public Guid ViKDpayId { get; set; }
    public Guid NguoiDungId { get; set; }
    public string MaGiaoDich { get; set; } = string.Empty;
    public string LoaiGiaoDich { get; set; } = string.Empty;

    /// <summary>
    /// Số tiền thay đổi (+ là tăng, - là giảm)
    /// </summary>
    public decimal SoTien { get; set; }

    /// <summary>
    /// Số dư ví sau khi kết thúc giao dịch
    /// </summary>
    public decimal SoDuSauGiaoDich { get; set; }

    public string MoTa { get; set; } = string.Empty;
    public string? MaDonHangLienQuan { get; set; }
    public string TrangThai { get; set; } = "ThanhCong"; // ThanhCong, ChoXuLy, ThatBai

    public GiaoDichKDpay()
    {
    }

    public GiaoDichKDpay(
        Guid id,
        Guid viKDpayId,
        Guid nguoiDungId,
        string maGiaoDich,
        string loaiGiaoDich,
        decimal soTien,
        decimal soDuSauGiaoDich,
        string moTa,
        string? maDonHangLienQuan = null,
        string trangThai = "ThanhCong")
        : base(id)
    {
        ViKDpayId = viKDpayId;
        NguoiDungId = nguoiDungId;
        MaGiaoDich = maGiaoDich;
        LoaiGiaoDich = loaiGiaoDich;
        SoTien = soTien;
        SoDuSauGiaoDich = soDuSauGiaoDich;
        MoTa = moTa;
        MaDonHangLienQuan = maDonHangLienQuan;
        TrangThai = trangThai;
    }
}
