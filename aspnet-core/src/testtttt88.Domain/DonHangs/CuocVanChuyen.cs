using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using testtttt88.SanPhams;
using Volo.Abp;
using Volo.Abp.Data;

namespace testtttt88.DonHangs;

public sealed class BangCuoc
{
    public int PhienBan { get; set; } = 1;
    public int NoiThanh { get; set; } = 15000;
    public int NoiTinh { get; set; } = 20000;
    public int LienTinh { get; set; } = 30000;
    public int VungXa { get; set; } = 40000;
    public int Buoc500G { get; set; } = 5000;
    public int GiaoNhanh { get; set; } = 10000;
    public int CongKenh { get; set; } = 15000;
    public int PhiHoan { get; set; } = 15000;
    public int GioiHanGiao { get; set; } = 3;
    public string KhuVucXa { get; set; } = "";
    public DateTime? HieuLuc { get; set; }

    public static BangCuoc Read(NhanVienVanChuyen lead) =>
        lead.GetProperty<string>("KdeRates") is string json
            ? JsonSerializer.Deserialize<BangCuoc>(json) ?? throw new UserFriendlyException("Bảng cước lỗi.")
            : new BangCuoc();

    public void Publish(NhanVienVanChuyen lead, DateTime now)
    {
        if (GioiHanGiao is < 1 or > 10)
            throw new UserFriendlyException("Giới hạn giao từ 1 đến 10 lần.");
        var old = Read(lead);
        if (old.PhienBan != PhienBan || !lead.DangHoatDong || lead.VaiTro != NhanVienVanChuyen.RoleLead)
            throw new UserFriendlyException("Cần quyền trưởng bưu cục và phiên bản bảng giá mới nhất.");
        if (new[] { NoiThanh, NoiTinh, LienTinh, VungXa, Buoc500G, GiaoNhanh, CongKenh, PhiHoan }
                .Any(n => n < 0 || n > 10000000) || KhuVucXa == null || KhuVucXa.Length > 512)
            throw new UserFriendlyException("Cước phải từ 0 đến 10 triệu đồng, danh sách vùng xa tối đa 512 ký tự.");
        lead.SetProperty($"KdeRates_{PhienBan}", JsonSerializer.Serialize(old));
        PhienBan++;
        HieuLuc = now;
        lead.SetProperty("KdeRates", JsonSerializer.Serialize(this));
    }

    private static string[] Parts(string address) => address.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
        .Select(part => Regex.Replace(part.ToLowerInvariant(), @"^(tỉnh|thành phố|tp\.?|quận|huyện|phường|xã)\s+", ""))
        .Where(part => part != "việt nam").ToArray();

    public CuocKien Quote(string origin, string destination, IEnumerable<(SanPham sp, int qty)> items, bool express)
    {
        var from = Parts(origin);
        var to = Parts(destination);
        var approximate = from.Length < 2 || to.Length < 2;
        var remote = KhuVucXa.Split(';', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Any(zone => to.Contains(Parts(zone).FirstOrDefault(), StringComparer.OrdinalIgnoreCase));
        var (name, basic) = remote ? ("Vùng xa", VungXa)
            : approximate || from[^1] != to[^1] ? ("Liên tỉnh", LienTinh)
            : from[^2] == to[^2] ? ("Nội thành", NoiThanh) : ("Nội tỉnh", NoiTinh);
        decimal actual = 0, volume = 0;
        var bulky = false;
        foreach (var (sp, qty) in items)
        {
            if (qty <= 0) throw new UserFriendlyException("Số lượng phải lớn hơn 0.");
            var g = sp.GetProperty<int>("Gram");
            var l = sp.GetProperty<int>("DaiCm");
            var w = sp.GetProperty<int>("RongCm");
            var h = sp.GetProperty<int>("CaoCm");
            approximate |= g == 0 || l * w * h == 0;
            actual += (decimal)(g > 0 ? g : 500) * qty;
            volume += (decimal)l * w * h * qty / 5m;
            bulky |= Math.Max(l, Math.Max(w, h)) > 100;
        }
        var weight = decimal.Ceiling(Math.Max(actual, volume));
        var extra = decimal.Ceiling(Math.Max(0, weight - 1000) / 500) * Buoc500G;
        return new CuocKien(name, weight, basic, extra, bulky ? CongKenh : 0, express ? GiaoNhanh : 0, approximate);
    }

    public static void Package(SanPham sp, int gram, int dai, int rong, int cao)
    {
        if (gram is < 1 or > 1000000 || new[] { dai, rong, cao }.Any(n => n is < 1 or > 1000))
            throw new UserFriendlyException("Kiểm tra khối lượng gram và kích thước 1–1000 cm.");
        sp.SetProperty("Gram", gram);
        sp.SetProperty("DaiCm", dai);
        sp.SetProperty("RongCm", rong);
        sp.SetProperty("CaoCm", cao);
    }
}

public record CuocKien(string Vung, decimal Gram, decimal CoBan, decimal VuotCan, decimal CongKenh,
    decimal GiaoNhanh, bool UocTinh)
{
    public decimal Phi => CoBan + VuotCan + CongKenh + GiaoNhanh;
}
