using System;
using System.Linq;
using Volo.Abp;
using Volo.Abp.Data;
using Volo.Abp.Domain.Entities.Auditing;

namespace testtttt88.DonHangs;

public class PhienDoiSoat : FullAuditedAggregateRoot<Guid>
{
    public Guid BuuCucId { get; private set; }
    public Guid CuaHangId { get; private set; }
    public string TrangThai { get; private set; } = "CHO_XAC_NHAN";
    public string? LyDo { get; private set; }
    public int SoDon { get; private set; }
    public decimal TienShop { get; private set; }
    public string Ma() => $"DS-{Id:N}";

    protected PhienDoiSoat() { }

    public PhienDoiSoat(Guid id, Guid office, DonHang[] orders) : base(id)
    {
        if (orders.Length == 0 || orders.Select(x => x.CuaHangId).Distinct().Count() != 1 ||
            orders.Select(x => x.Id).Distinct().Count() != orders.Length)
            throw new UserFriendlyException("Mỗi bảng kê chỉ gồm các đơn khác nhau của một shop.");
        if (orders.Any(x => x.ThucNhanCuaShop < 0 || x.ThucNhanCuaShop > x.Held()))
            throw new UserFriendlyException("Kiểm tra tiền shop nhận và số đang tạm giữ trước khi lập bảng kê.");
        BuuCucId = office;
        CuaHangId = orders[0].CuaHangId;
        SoDon = orders.Length;
        TienShop = orders.Sum(x => x.ThucNhanCuaShop);
        foreach (var order in orders)
        {
            if (!string.IsNullOrEmpty(order.GetProperty<string>("KdeBatch")))
                throw new UserFriendlyException("Đơn đã nằm trong một bảng kê.");
            order.SetProperty("KdeBatch", Ma());
            order.SetProperty("KdeStatus", TrangThai);
        }
    }

    public void Change(string action, DonHang[] orders, string? reason)
    {
        if (orders.Length != SoDon || orders.Select(x => x.Id).Distinct().Count() != SoDon ||
            orders.Any(x => x.CuaHangId != CuaHangId || x.GetProperty<string>("KdeBatch") != Ma()) ||
            orders.Sum(x => x.ThucNhanCuaShop) != TienShop)
            throw new UserFriendlyException("Danh sách đơn không khớp phiên.");
        TrangThai = (TrangThai, action) switch
        {
            ("CHO_XAC_NHAN", "APPROVE") => "DA_CHOT",
            ("CHO_XAC_NHAN", "DISPUTE") when !string.IsNullOrWhiteSpace(reason) => "KHIEU_NAI",
            ("DA_CHOT", "PAY") => "DA_TRA",
            ("KHIEU_NAI" or "CHO_XAC_NHAN" or "DA_CHOT", "VOID") when !string.IsNullOrWhiteSpace(reason) => "DA_HUY",
            _ => throw new UserFriendlyException("Trạng thái phiên hoặc lý do không hợp lệ.")
        };
        LyDo = reason;
        foreach (var order in orders)
        {
            order.SetProperty("KdeStatus", TrangThai);
            if (action == "VOID") order.SetProperty("KdeBatch", "");
        }
    }
}
