using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace testtttt88.CuaHangs;

/// <summary>
/// Nhật ký hoạt động & truy vết thao tác bất biến trong Gian hàng (Đơn hàng, Sản phẩm, Voucher, Nhân viên)
/// </summary>
public class NhatKyHoatDongShop : FullAuditedAggregateRoot<Guid>
{
    public const string DoiTuongDonHang = "DonHang";
    public const string DoiTuongSanPham = "SanPham";
    public const string DoiTuongVoucher = "Voucher";
    public const string DoiTuongNhanVien = "NhanVien";

    public const string VaiTroChuShop = "ChuShop";
    public const string VaiTroNhanVien = "NhanVien";
    public const string VaiTroAdmin = "Admin";
    public const string VaiTroKhachHang = "KhachHang";
    public const string VaiTroDvvc = "Dvvc";
    public const string VaiTroShipper = "Shipper";
    public const string VaiTroHeThong = "HeThong";

    public Guid CuaHangId { get; set; }
    public Guid? DonHangId { get; set; }
    public string? MaDoiTuong { get; set; }
    public string LoaiDoiTuong { get; set; } = DoiTuongDonHang;
    public string HanhDong { get; set; } = string.Empty;
    public string TieuDe { get; set; } = string.Empty;
    public string MoTa { get; set; } = string.Empty;
    public Guid? NguoiThucHienId { get; set; }
    public string TenNguoiThucHien { get; set; } = string.Empty;
    public string VaiTroNguoiThucHien { get; set; } = VaiTroHeThong;

    public NhatKyHoatDongShop()
    {
    }

    public NhatKyHoatDongShop(
        Guid id,
        Guid cuaHangId,
        string loaiDoiTuong,
        string hanhDong,
        string tieuDe,
        string moTa,
        string tenNguoiThucHien,
        string vaiTroNguoiThucHien,
        Guid? nguoiThucHienId = null,
        Guid? donHangId = null,
        string? maDoiTuong = null)
        : base(id)
    {
        CuaHangId = cuaHangId;
        DonHangId = donHangId;
        MaDoiTuong = string.IsNullOrWhiteSpace(maDoiTuong) ? null : maDoiTuong.Trim();
        LoaiDoiTuong = Check.NotNullOrWhiteSpace(loaiDoiTuong, nameof(loaiDoiTuong), maxLength: 32);
        HanhDong = Check.NotNullOrWhiteSpace(hanhDong, nameof(hanhDong), maxLength: 64);
        TieuDe = Check.NotNullOrWhiteSpace(tieuDe, nameof(tieuDe), maxLength: 256);
        MoTa = string.IsNullOrWhiteSpace(moTa) ? tieuDe : moTa.Trim();
        if (MoTa.Length > 1024) MoTa = MoTa[..1024];
        TenNguoiThucHien = Check.NotNullOrWhiteSpace(tenNguoiThucHien, nameof(tenNguoiThucHien), maxLength: 128);
        VaiTroNguoiThucHien = string.IsNullOrWhiteSpace(vaiTroNguoiThucHien) ? VaiTroHeThong : vaiTroNguoiThucHien.Trim();
        NguoiThucHienId = nguoiThucHienId;
    }
}
