using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace testtttt88.ViKDpays;

/// <summary>
/// Ví điện tử KDpay đa năng dùng chung cho cả Người Mua và Người Bán (Bên thứ 3 trung gian)
/// Quản lý toàn diện: nạp tiền, rút tiền, thanh toán đơn hàng, nhận tiền bán hàng, hoàn tiền hủy đơn
/// </summary>
public class ViKDpay : FullAuditedAggregateRoot<Guid>
{
    public Guid NguoiDungId { get; set; }
    public string MaVi { get; set; } = string.Empty;

    /// <summary>
    /// Số dư khả dụng có thể dùng để mua hàng ngay hoặc rút về tài khoản ngân hàng
    /// </summary>
    public decimal SoDuKhaDung { get; set; }

    /// <summary>
    /// Số dư tạm giữ / đóng băng (Tiền chờ duyệt rút hoặc tiền đơn hàng đang vận chuyển)
    /// </summary>
    public decimal SoDuDongBang { get; set; }

    /// <summary>
    /// Tổng tiền tích lũy đã nạp vào ví
    /// </summary>
    public decimal TongTienDaNap { get; set; }

    /// <summary>
    /// Tổng tiền tích lũy đã rút về ngân hàng
    /// </summary>
    public decimal TongTienDaRut { get; set; }

    /// <summary>
    /// Tổng tiền đã chi tiêu mua sắm
    /// </summary>
    public decimal TongTienDaChi { get; set; }

    /// <summary>
    /// Tổng tiền đã nhận (bán hàng thành công + hoàn tiền)
    /// </summary>
    public decimal TongTienDaNhan { get; set; }

    // Thông tin ngân hàng mặc định để rút tiền
    public string? SoTaiKhoanNganHang { get; set; }
    public string? TenNganHang { get; set; }
    public string? TenChuTaiKhoan { get; set; }

    // Trạng thái kích hoạt & bảo mật Ví KDpay
    public bool DaKichHoat { get; set; }
    public string? SoDienThoaiLienKet { get; set; }
    public string? MaPinHash { get; set; }
    public DateTime? NgayKichHoat { get; set; }

    public ViKDpay()
    {
    }

    public ViKDpay(Guid id, Guid nguoiDungId, string maVi) : base(id)
    {
        NguoiDungId = nguoiDungId;
        MaVi = maVi;
        SoDuKhaDung = 0;
        SoDuDongBang = 0;
        TongTienDaNap = 0;
        TongTienDaRut = 0;
        TongTienDaChi = 0;
        TongTienDaNhan = 0;
        DaKichHoat = false;
    }

    public void KichHoat(string soDienThoai, string? maPinHash, DateTime ngayKichHoat)
    {
        DaKichHoat = true;
        SoDienThoaiLienKet = soDienThoai;
        if (!string.IsNullOrWhiteSpace(maPinHash))
        {
            MaPinHash = maPinHash;
        }
        NgayKichHoat ??= ngayKichHoat;
    }

    public void CongTien(decimal soTien, string moTa)
    {
        if (soTien <= 0) throw new BusinessException("Số tiền nạp/hoàn phải lớn hơn 0!");
        SoDuKhaDung += soTien;
    }

    public void TruTien(decimal soTien, string moTa)
    {
        if (soTien <= 0) throw new BusinessException("Số tiền thanh toán phải lớn hơn 0!");
        if (SoDuKhaDung < soTien)
        {
            throw new UserFriendlyException($"Số dư Ví KDpay không đủ để thực hiện giao dịch (Hiện có: {SoDuKhaDung:N0}đ, Cần: {soTien:N0}đ)!");
        }
        SoDuKhaDung -= soTien;
    }

    public void DongBangTien(decimal soTien)
    {
        if (soTien <= 0) throw new BusinessException("Số tiền đóng băng phải lớn hơn 0!");
        if (SoDuKhaDung < soTien)
        {
            throw new UserFriendlyException($"Số dư khả dụng không đủ ({SoDuKhaDung:N0}đ) để đóng băng {soTien:N0}đ!");
        }
        SoDuKhaDung -= soTien;
        SoDuDongBang += soTien;
    }

    public void GiaiPhongDongBang(decimal soTien, bool congLaiKhaDung = true)
    {
        if (soTien <= 0) return;
        if (SoDuDongBang >= soTien)
        {
            SoDuDongBang -= soTien;
        }
        else
        {
            SoDuDongBang = 0;
        }

        if (congLaiKhaDung)
        {
            SoDuKhaDung += soTien;
        }
    }
}
