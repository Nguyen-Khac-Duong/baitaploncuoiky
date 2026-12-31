using System;
using System.Collections.Generic;
using System.Linq;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace testtttt88.DonHangs;

public class CaBuuCuc : FullAuditedAggregateRoot<Guid>
{
    public Guid BuuCucId { get; private set; }
    public int SoCa { get; private set; }
    public int SoDong { get; private set; }
    public decimal DauCa { get; private set; }
    public decimal Thu { get; private set; }
    public decimal Chi { get; private set; }
    public decimal CuoiCa { get; private set; }
    public decimal ThucDem { get; private set; }
    public int TonDau { get; private set; }
    public int Nhap { get; private set; }
    public int Xuat { get; private set; }
    public string TonKho { get; private set; } = "";
    public string Thieu { get; private set; } = "";
    public string Thua { get; private set; } = "";
    public string GhiChu { get; private set; } = "";
    public string DongSo { get; private set; } = "";
    protected CaBuuCuc() { }

    public static CaBuuCuc Preview(Guid id, Guid office, List<CaBuuCuc> history, List<ButToanVanChuyen> ledger)
    {
        var prior = history.OrderByDescending(x => x.SoCa).FirstOrDefault();
        var closed = history.SelectMany(x => x.DongSo.Split(',', StringSplitOptions.RemoveEmptyEntries))
            .Select(Guid.Parse).ToHashSet();
        var rows = ledger.Where(x => x.BuuCucId == office && !closed.Contains(x.Id)).ToList();
        var stock = ledger.Where(x => x.BuuCucId == office).GroupBy(x => x.DonHangId)
            .Where(g => g.Sum(Movement) == 1).Select(g => g.First().MaDon).OrderBy(x => x).ToArray();
        var shift = new CaBuuCuc
        {
            Id = id, BuuCucId = office, SoCa = (prior?.SoCa ?? 0) + 1,
            SoDong = rows.Count, DongSo = string.Join(",", rows.Select(x => x.Id)),
            DauCa = prior?.CuoiCa ?? 0,
            Thu = rows.Where(x => x.QuyCod > 0).Sum(x => x.QuyCod),
            Chi = -rows.Where(x => x.QuyCod < 0).Sum(x => x.QuyCod),
            TonDau = prior?.TonKho.Split('\n', StringSplitOptions.RemoveEmptyEntries).Length ?? 0,
            Nhap = rows.Count(x => Movement(x) == 1), Xuat = rows.Count(x => Movement(x) == -1),
            TonKho = string.Join("\n", stock)
        };
        shift.CuoiCa = shift.DauCa + shift.Thu - shift.Chi;
        if (shift.TonDau + shift.Nhap - shift.Xuat != stock.Length)
            throw new UserFriendlyException("Sổ nhập xuất lệch. Kiểm tra kiện thiếu chứng từ trước khi khóa ca.");
        return shift;
    }

    private static int Movement(ButToanVanChuyen row) => row.Loai switch
    {
        "IN" or "RETURN_IN" => 1,
        "OUT" or "RETURN_OUT" or "LOSS_STOCK" => -1,
        _ => 0
    };

    public void Close(int number, int count, decimal actual, string scanned, string note)
    {
        if (SoCa != number || SoDong != count || count == 0)
            throw new UserFriendlyException("Ca trống hoặc sổ đã thay đổi. Tải lại trước khi chốt.");
        if (actual < 0 || decimal.Truncate(actual) != actual)
            throw new UserFriendlyException("Tiền kiểm đếm phải là số nguyên không âm.");
        var codes = scanned.ToUpperInvariant().Split(new[] { '\n', '\r', ',', ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
        if (codes.Length != codes.Distinct().Count())
            throw new UserFriendlyException("Danh sách kiểm kê trùng mã đơn.");
        var expected = TonKho.ToUpperInvariant().Split('\n', StringSplitOptions.RemoveEmptyEntries);
        Thieu = string.Join(", ", expected.Except(codes));
        Thua = string.Join(", ", codes.Except(expected));
        if ((actual != CuoiCa || Thieu.Length + Thua.Length > 0) && string.IsNullOrWhiteSpace(note))
            throw new UserFriendlyException("Có chênh lệch tiền hoặc kiện. Cần lập biên bản trong phần ghi chú.");
        ThucDem = actual;
        GhiChu = note.Trim();
    }
}
