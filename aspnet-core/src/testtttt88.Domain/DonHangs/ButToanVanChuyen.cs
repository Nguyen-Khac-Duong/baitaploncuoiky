using System;
using Volo.Abp;
using Volo.Abp.Data;
using Volo.Abp.Domain.Entities.Auditing;

namespace testtttt88.DonHangs;

// Append-only. Corrections are new entries referencing the original document.
public class ButToanVanChuyen : FullAuditedAggregateRoot<Guid>
{
    public Guid DonHangId { get; private set; }
    public Guid CuaHangId { get; private set; }
    public Guid BuuCucId { get; private set; }
    public Guid? ShipperId { get; private set; }
    public Guid NguoiThucHienId { get; private set; }
    public string MaDon { get; private set; } = "";
    public string Loai { get; private set; } = "";
    public string ChungTu { get; private set; } = "";
    public string Khoa { get; private set; } = "";
    public decimal NoShipper { get; private set; }
    public decimal QuyCod { get; private set; }
    public decimal TraTruoc { get; private set; }
    public decimal TienShop { get; private set; }
    public decimal HoaHong { get; private set; }
    public decimal TaiTro { get; private set; }
    public decimal Cuoc { get; private set; }

    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    public decimal ThuBoiThuong => this.GetProperty<decimal>("KdeLossReceived");

    // Dương: bưu cục chuyển sàn. Âm: sàn trả KDExpress. PAY cũ gộp cả hai bước.
    public decimal PlatformTransfer() => Loai switch
    {
        "CARRIER_CLEAR" or "PAY" => -QuyCod - Cuoc,
        "REFUND" or "RETURN_FEE" => -Cuoc,
        _ => 0
    };

    public static string ReceiptKey(decimal total) => FormattableString.Invariant($"RECEIVE:{total:0.##}");

    public bool MatchesPayment(DonHang order, NhanVienVanChuyen actor, decimal before, decimal amount)
    {
        KdExpressManager.RequireCarrier(order, actor, true);
        return Loai == "RECEIVE" && DonHangId == order.Id && BuuCucId == actor.Id &&
            NguoiThucHienId == actor.NguoiDungId && ChungTu == order.Receipt() &&
            before >= 0 && before == decimal.Truncate(before) && amount == QuyCod &&
            before <= order.Collected() - amount && Khoa == ReceiptKey(before + amount);
    }

    protected ButToanVanChuyen() { }

    public ButToanVanChuyen(Guid id, DonHang d, Guid office, Guid actor, string type,
        string reference, decimal received = 0, bool cod = false, Guid? driver = null) : base(id)
    {
        DonHangId = d.Id;
        CuaHangId = d.CuaHangId;
        ShipperId = driver ?? d.ShipperId;
        MaDon = d.MaDon;
        BuuCucId = office;
        NguoiThucHienId = actor;
        Loai = type;
        ChungTu = reference;
        Khoa = $"{type}:{reference}";
        switch (type)
        {
            case "OPENING_COD":
                Khoa = "OPENING_COD";
                NoShipper = d.TongTien - d.Collected();
                break;
            case "DELIVERED":
                NoShipper = cod ? d.TongTien : 0;
                Khoa = type;
                break;
            case "RECEIVE":
                if (received <= 0 || received > d.Collected() || reference != d.Receipt())
                    throw new UserFriendlyException("Không khớp phiếu nộp tiền.");
                Khoa = ReceiptKey(d.Collected());
                QuyCod = received;
                NoShipper = -received;
                break;
            case "LOSS":
            case "LOSS_STOCK":
                Khoa = "LOSS";
                if (d.Stage() != "LOST" || d.GetProperty<decimal?>("KdeCompensation") is not decimal compensation)
                    throw new UserFriendlyException("Chưa xác nhận giá trị bồi thường.");
                TienShop = compensation;
                break;
            case "RETURN_FEE":
                Khoa = type;
                var payer = d.GetProperty<string>("KdeReturnPayer");
                var fee = d.GetProperty<decimal>("KdeReturnFee");
                if (payer is not ("SHOP" or "PLATFORM" or "EXPRESS") || fee <= 0)
                    throw new UserFriendlyException("Thiếu quyết định phí hoàn.");
                Cuoc = payer == "EXPRESS" ? 0 : fee;
                TienShop = payer == "SHOP" ? -fee : 0;
                TaiTro = payer == "PLATFORM" ? fee : 0;
                this.SetProperty("KdeReturnPayer", payer);
                this.SetProperty("KdeReturnFee", fee);
                break;
            case "SHOP_RETURN_FEE":
                if (d.GetProperty<string>("KdeReturnPayer") != "SHOP" || received <= 0 ||
                    received != d.GetProperty<decimal>("KdeReturnFee"))
                    throw new UserFriendlyException("Phí hoàn không khớp chứng từ của sàn.");
                Khoa = type;
                TaiTro = TienShop = -received;
                break;
            case "LOSS_RECEIVE":
                Khoa = type;
                this.SetProperty("KdeLossReceived", received);
                break;
            case "EXCESS":
            case "EXCESS_RETURN":
                if (received <= 0 || reference != d.Receipt())
                    throw new UserFriendlyException("Khoản treo không khớp phiếu.");
                Khoa = type;
                QuyCod = type == "EXCESS" ? received : -received;
                break;
            case "CASH_PAID":
            case "BANK_PAID":
                Khoa = "REFUND_PAID";
                if (d.GetProperty<string>("KdeRefund") != type)
                    throw new UserFriendlyException("Chưa xác nhận chi hoàn.");
                if (type == "CASH_PAID" && !d.CarrierCleared()) QuyCod = -d.TongTien;
                this.SetProperty("KdeRefundAmount", d.TongTien);
                break;
            case "REFUND":
                Khoa = type;
                this.SetProperty("KdeRefundAmount", d.TongTien);
                this.SetProperty("KdeOriginalBatch", d.GetProperty<string>("KdeBatch") ?? "");
                if (d.DaQuyetToan)
                {
                    TienShop = -d.ThucNhanCuaShop;
                    HoaHong = -d.TienHoaHongSan;
                    TaiTro = -d.GetProperty<decimal>("KdeSubsidy") + d.GetProperty<decimal>("KdeExpressFunding");
                }
                if (d.CarrierCleared()) Cuoc = -d.CarrierFee();
                break;
            case "CARRIER_CLEAR":
                if (!d.GetProperty<bool>("KdeCleared") || d.DaQuyetToan ||
                    (cod && d.TongTien > 0 && !d.DaNopCod))
                    throw new UserFriendlyException("Thiếu xác nhận đối soát với sàn.");
                Khoa = type;
                QuyCod = cod ? -d.TongTien : 0;
                Cuoc = d.CarrierFee();
                break;
            case "PAY":
                if (!d.DaQuyetToan || (cod && d.TongTien > 0 && !d.DaNopCod))
                    throw new UserFriendlyException("Chưa đủ điều kiện ghi sổ.");
                Khoa = type;
                QuyCod = cod ? -d.TongTien : 0;
                TraTruoc = cod ? 0 : d.TongTien;
                TienShop = d.ThucNhanCuaShop;
                HoaHong = d.TienHoaHongSan;
                TaiTro = d.GetProperty<decimal>("KdeSubsidy") - d.GetProperty<decimal>("KdeExpressFunding");
                Cuoc = d.PhiVanChuyen - d.GetProperty<decimal>("KdeExpressFunding");
                if (TraTruoc - QuyCod + TaiTro != TienShop + HoaHong + Cuoc)
                    throw new UserFriendlyException($"Đơn {MaDon} lệch số tiền phân bổ. Cần đối chiếu trước khi chốt.");
                // Phần vận chuyển đã được ghi riêng khi bưu cục chốt với sàn.
                if (d.GetProperty<bool>("KdeCleared"))
                {
                    QuyCod = 0;
                    Cuoc = 0;
                }
                break;
        }
    }
}
