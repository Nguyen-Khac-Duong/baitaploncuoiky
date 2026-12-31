using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace testtttt88.DonHangs;

public class DonHangDto : FullAuditedEntityDto<Guid>
{
    public Guid CuaHangId { get; set; }
    public string? TenCuaHang { get; set; }
    public Guid? DonHangTongId { get; set; }
    public string? MaDonTong { get; set; }
    public string MaDon { get; set; } = string.Empty;
    public string? NguoiDungId { get; set; }
    public string TenKhachHang { get; set; } = string.Empty;
    public string SoDienThoai { get; set; } = string.Empty;
    public string DiaChi { get; set; } = string.Empty;
    public string? GhiChu { get; set; }
    public decimal TienHang { get; set; }
    public decimal PhiVanChuyen { get; set; }
    public decimal TienHoaHongSan { get; set; }
    public decimal ThucNhanCuaShop { get; set; }
    public decimal TongTien { get; set; }
    public string? MaVoucherShop { get; set; }
    public decimal TienGiamVoucher { get; set; }
    public string TrangThai { get; set; } = string.Empty;
    public DateTime NgayTao { get; set; }
    public List<ChiTietDonHangDto> ChiTiet { get; set; } = new();

    // Phương thức & Trạng thái thanh toán
    public string PhuongThucThanhToan { get; set; } = "COD";
    public bool DaThanhToan { get; set; } = false;
    public string TrangThaiThanhToan { get; set; } = "ChuaThanhToan";

    // Thông tin tài khoản ngân hàng của Shop thụ hưởng
    public string? SoTaiKhoanNganHang { get; set; }
    public string? TenNganHang { get; set; }
    public string? TenChuTaiKhoan { get; set; }

    // Thông tin Vận đơn ĐVVC & Truy vết nhân viên xử lý (RM-015, RM-016)
    public string? DonViVanChuyen { get; set; }
    public string? MaVanDon { get; set; }
    public DateTime? ThoiGianLayHang { get; set; }
    public string? NguoiXuLy { get; set; }
    public string? GhiChuVanChuyen { get; set; }
    public string? DiaChiShop { get; set; }
    public string? SoDienThoaiShop { get; set; }
    [Volo.Abp.Auditing.DisableAuditing]
    public string? AnhPOD { get; set; }
    public bool DaQuyetToan { get; set; }
    public DateTime? ThoiGianGiao { get; set; }
    public bool KhachDaNhan { get; set; }
    public string? TrangThaiHoanTien { get; set; }
    public string? BenChiuPhiHoan { get; set; }
    public decimal PhiHoan { get; set; }
    public decimal? BoiThuong { get; set; }
    public string? NgoaiLeKho { get; set; }
    public DateTime? DuKienGiao { get; set; }
    public DateTime? NhapKhoLuc { get; set; }
    public decimal TienThua { get; set; }
    public bool DangThuHoi { get; set; }
    public decimal TrachNhiem { get; set; }
    public bool DaChotVanChuyen { get; set; }
    public decimal GiaTriDangGiu { get; set; }
    public string? DiaChiNhanHoan { get; set; }
    public string? NganHangHoan { get; set; }
    public bool CoAnhLay { get; set; }
    public bool CoAnhGiao { get; set; }
    public bool DuocXemTaiChinhShop { get; set; }
    public string? LyDoLayThatBai { get; set; }
    public string ChangVanChuyen { get; set; } = "";
    public string? PhieuCod { get; set; }
    public string? TinhTrangDoiSoat { get; set; }
    public string? PhienDoiSoat { get; set; }
    public decimal CodDaNhan { get; set; }
    public decimal TaiTroExpress { get; set; }
    public decimal TaiTroSan { get; set; }
    public bool DaNopCod { get; set; }
    public DateTime? ThoiGianNopCod { get; set; }
    public Guid? ShipperId { get; set; }
    public string? TenShipper { get; set; }

    // Thông tin Trả hàng & Hoàn tiền
    public string? LyDoTraHang { get; set; }
    public string? GhiChuTraHang { get; set; }
    public string? HinhAnhTraHang { get; set; }
    public DateTime? ThoiGianYeuCauTraHang { get; set; }
    public string? PhanHoiTraHang { get; set; }
    public DateTime? ThoiGianXuLyTraHang { get; set; }
}

public class DonHangTongDto : FullAuditedEntityDto<Guid>
{
    public string MaDonTong { get; set; } = string.Empty;
    public string? NguoiDungId { get; set; }
    public string TenKhachHang { get; set; } = string.Empty;
    public string SoDienThoai { get; set; } = string.Empty;
    public string DiaChi { get; set; } = string.Empty;
    public string? GhiChu { get; set; }
    public decimal TongTien { get; set; }
    public string? MaVoucher { get; set; }
    public decimal TienGiamVoucher { get; set; }
    public string? MaVoucherSan { get; set; }
    public decimal TienGiamVoucherSan { get; set; }
    public string? MaVoucherShop { get; set; }
    public decimal TienGiamVoucherShop { get; set; }
    public string PhuongThucThanhToan { get; set; } = string.Empty;
    public string TrangThai { get; set; } = string.Empty;
    public List<DonHangDto> DonHangCons { get; set; } = new();
}

public class CreateDonHangDto
{
    public bool GiaoNhanh { get; set; }
    public int? PhienBanCuoc { get; set; }
    public decimal? TongDuKien { get; set; }
    public string? NguoiDungId { get; set; }

    [Required]
    [MaxLength(128)]
    public string TenKhachHang { get; set; } = string.Empty;

    [Required]
    [MaxLength(32)]
    public string SoDienThoai { get; set; } = string.Empty;

    [Required]
    [MaxLength(512)]
    public string DiaChi { get; set; } = string.Empty;

    [MaxLength(1024)]
    public string? GhiChu { get; set; }

    public string? MaVoucher { get; set; }
    public decimal TienGiamVoucher { get; set; }
    public string? MaVoucherSan { get; set; }
    public decimal TienGiamVoucherSan { get; set; }
    public string? MaVoucherShop { get; set; }
    public decimal TienGiamVoucherShop { get; set; }
    public string PhuongThucThanhToan { get; set; } = "COD"; // COD hoặc ChuyenKhoan
    public bool DaThanhToan { get; set; } = false;
    public string? TrangThai { get; set; }

    [Required]
    [MinLength(1, ErrorMessage = "Đơn hàng phải có ít nhất một sản phẩm.")]
    public List<CreateChiTietDonHangDto> ChiTiet { get; set; } = new();
}

public class DoiTrangThaiDonHangDto
{
    [Required]
    public string TrangThai { get; set; } = string.Empty;
}

public class GetDonHangListFilterDto : PagedAndSortedResultRequestDto
{
    public Guid? CuaHangId { get; set; }
    public string? Filter { get; set; }
    public string? TrangThai { get; set; }
}

public class ThongKeDashboardDto
{
    public int TongSanPham { get; set; }
    public int TongDonHang { get; set; }
    public decimal TongDoanhThu { get; set; }
    public int SanPhamHetHang { get; set; }
    public int SanPhamSapHet { get; set; }
    public int DonChoXacNhan { get; set; }
    public int DonYeuCauTraHang { get; set; }
}

public class TaoVanDonHangLoatDto
{
    public List<Guid> DonHangIds { get; set; } = new();
    public string DonViVanChuyen { get; set; } = "J&T Express";
}

public class WebhookVanChuyenDto
{
    public string MaVanDon { get; set; } = string.Empty;
    public string SuKien { get; set; } = string.Empty; // PICKED_UP | DELIVERED | DELIVERY_FAILED
    public string? GhiChu { get; set; }
    [Volo.Abp.Auditing.DisableAuditing]
    public string? AnhPOD { get; set; }
}

public class QuetLayHangDto
{
    [Volo.Abp.Auditing.DisableAuditing]
    public string? AnhLay { get; set; }
    [Required]
    [MaxLength(64)]
    public string MaVanDon { get; set; } = string.Empty;

    [MaxLength(128)]
    public string? ShipperId { get; set; }
}

public class NopTienCodDto
{
    [Required]
    public List<Guid> DonHangIds { get; set; } = new();

    [MaxLength(128)]
    public string? ShipperId { get; set; }
}

public class TaoVanDonTuMaDonDto
{
    [Required]
    public List<string> MaDons { get; set; } = new();

    [MaxLength(64)]
    public string DonViVanChuyen { get; set; } = "J&T Express";
}

public class YeuCauTraHangDto
{
    [Required(ErrorMessage = "Vui lòng chọn hoặc nhập lý do yêu cầu trả hàng.")]
    public string LyDoTraHang { get; set; } = string.Empty;

    public string? GhiChuTraHang { get; set; }

    public string? HinhAnhTraHang { get; set; }
}

public class XuLyTraHangDto
{
    public bool? BanLai { get; set; }
    public bool DongY { get; set; }

    public string? PhanHoi { get; set; }
}

public class HuyDonHangInputDto
{
    public string? LyDoHuy { get; set; }
    /// <summary>
    /// "KDpay" (mặc định nếu đã có ví) hoặc "NganHang" (hoàn tiền trực tiếp về STK khi chưa đăng ký ví KDpay)
    /// </summary>
    public string? PhuongThucHoanTien { get; set; }
    public string? TenNganHangHoan { get; set; }
    public string? SoTaiKhoanHoan { get; set; }
    public string? TenChuTaiKhoanHoan { get; set; }
}
