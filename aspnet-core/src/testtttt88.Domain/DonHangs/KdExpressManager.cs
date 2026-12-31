using System;
using System.Linq;
using Volo.Abp;
using Volo.Abp.Data;

namespace testtttt88.DonHangs;

// These snapshots belong to the order and share its optimistic concurrency stamp.
public static class KdExpressManager
{
    public static string Stage(this DonHang d) => d.GetProperty<string>("KdeStage") ??
        (d.TrangThai == DonHang.TrangThaiHoanThanh ? "DELIVERED" :
         d.TrangThai == DonHang.TrangThaiDangGiao ? "OUT" : "READY");
    public static decimal Held(this DonHang d) => d.GetProperty<decimal?>("KdeHeld") ?? d.TongTien;
    public static decimal ParcelValue(this DonHang d) =>
        d.GetProperty<decimal?>("KdeHeld") ?? (d.TienHang > 0 ? Math.Max(0, d.TienHang - d.TienGiamVoucher) : Math.Max(0, d.TongTien - d.PhiVanChuyen));

    public static bool OfficeCustody(this DonHang d) => d.Stage() is
        "WAREHOUSE" or "OUT_WAIT" or "RETURN_STOCK" or "RETURN_OUT_WAIT";

    public static bool CarrierCleared(this DonHang d) => d.DaQuyetToan || d.GetProperty<bool>("KdeCleared");

    public static decimal CarrierFee(this DonHang d) => d.PhiVanChuyen - d.GetProperty<decimal>("KdeExpressFunding");

    public static void ClearCarrier(DonHang d, NhanVienVanChuyen office, DonHangTong master)
    {
        CheckSettlement(d, office, master);
        if (d.CarrierCleared() || d.Stage() != "DELIVERED" || d.CarrierFee() < 0 ||
            d.TongTien < 0 || d.GetProperty<string>("KdeRefund") != null || d.GetProperty<bool>("KdeReverse"))
            throw new UserFriendlyException("Vận đơn đã đối soát hoặc chưa đủ điều kiện chốt với sàn.");
        d.SetProperty("KdeCleared", true);
    }

    public static decimal Collected(this DonHang d) => d.GetProperty<decimal>("KdeReceived");
    public static string? Receipt(this DonHang d) => d.GetProperty<string>("KdeReceipt");
    public static bool IsCod(DonHangTong master) => master.PhuongThucThanhToan == "COD";

    public static bool ReleasePlatformVoucher(DonHangTong master, bool allCancelled)
    {
        if (!allCancelled || master.GetProperty<bool>("KdeVoucherReleased")) return false;
        master.SetProperty("KdeVoucherReleased", true);
        return true;
    }

    public static void AllocateSubsidy(DonHang[] orders, decimal amount, bool shipping)
    {
        decimal Basis(DonHang d) => shipping
            ? d.PhiVanChuyen - d.GetProperty<decimal>("KdeShopShipping")
            : d.TienHang - d.TienGiamVoucher;
        decimal remaining = orders.Sum(Basis);
        if (amount < 0 || amount > remaining)
            throw new UserFriendlyException("Mức tài trợ không phù hợp với đơn hàng.");
        foreach (var d in orders.OrderBy(x => x.CuaHangId))
        {
            var basis = Basis(d);
            var share = remaining == 0 ? 0 : remaining == basis ? amount : Math.Floor(amount * basis / remaining);
            d.SetProperty("KdeSubsidy", share);
            d.SetProperty("KdeFreeship", shipping);
            d.TongTien -= share;
            amount -= share;
            remaining -= basis;
        }
    }

    public static void ApplyShopShipping(DonHang d, decimal discount)
    {
        if (discount < 0 || discount > d.PhiVanChuyen || discount > d.ThucNhanCuaShop)
            throw new UserFriendlyException("Phần miễn phí giao hàng của shop vượt số tiền có thể khấu trừ.");
        d.SetProperty("KdeShopShipping", discount);
        d.TongTien -= discount;
        d.ThucNhanCuaShop -= discount;
    }

    public static void RequireBuyer(DonHangTong master, Guid buyer)
    {
        if (!Guid.TryParse(master.NguoiDungId, out var owner) || owner != buyer)
            throw new UserFriendlyException("Bạn không có quyền xử lý đơn hàng này.");
    }

    public static void ValidateCancellation(DonHangTong master, Guid buyer, DonHang[] children)
    {
        RequireBuyer(master, buyer);
        if (master.TrangThai == DonHangTong.TTDahuy || children.Length == 0 ||
            children.Any(d => d.DonHangTongId != master.Id || d.DaQuyetToan || d.TrangThai != DonHang.TrangThaiChoXuLy))
            throw new UserFriendlyException("Chỉ hủy được đơn tổng khi mọi kiện còn chờ xử lý.");
    }

    public static void ConfirmVietQr(DonHangTong master, Guid buyer, DonHang[] children)
    {
        RequireBuyer(master, buyer);
        if (master.PhuongThucThanhToan != "ChuyenKhoan" ||
            master.TrangThai is not ("ChoChuyenKhoan" or DonHangTong.TTDangXuLy) ||
            children.Length == 0 || children.Any(d => d.DonHangTongId != master.Id ||
                d.DaQuyetToan || d.TrangThai != DonHang.TrangThaiChoXuLy))
            throw new UserFriendlyException("Đơn không còn chờ xác nhận VietQR.");
        master.TrangThai = "DaThanhToan";
    }

    public static bool IsPrepaid(DonHangTong master) =>
        master.PhuongThucThanhToan is "KDpay" or "ChuyenKhoan" &&
        master.TrangThai is "DaThanhToan" or DonHangTong.TTHoanThanh;

    public static Guid? Office(this DonHang d) =>
        Guid.TryParse(d.GetProperty<string>("KdeOffice"), out var id) ? id : null;

    public static bool BelongsTo(DonHang d, NhanVienVanChuyen actor)
    {
        var office = actor.VaiTro == NhanVienVanChuyen.RoleLead ? actor.Id : actor.LeadId;
        return office.HasValue && (d.Office() is Guid assigned ? assigned == office :
            d.DonViVanChuyen == actor.DonViVanChuyen);
    }

    public static decimal ChargeReturn(DonHang d, NhanVienVanChuyen lead, string payer, string? reason)
    {
        RequireCarrier(d, lead, true);
        d.CheckIncident();
        var fee = d.GetProperty<decimal>("KdeReturnFee");
        if (d.Stage() != "RETURNED" || d.TrangThai is not (DonHang.TrangThaiDaHuy or DonHang.TrangThaiTraHang) ||
            fee <= 0 || payer is not ("SHOP" or "PLATFORM" or "EXPRESS") ||
            !string.IsNullOrEmpty(d.GetProperty<string>("KdeReturnPayer")) ||
            string.IsNullOrWhiteSpace(reason) || reason.Trim().Length < 5)
            throw new UserFriendlyException("Kiểm tra kiện hoàn, bên chịu phí và lý do. Mỗi kiện chỉ tính phí một lần.");
        d.SetProperty("KdeReturnPayer", payer);
        d.SetProperty("KdeReturnReason", reason.Trim());
        return fee;
    }

    public static decimal RecoverReturnFee(DonHang d)
    {
        var fee = d.GetProperty<decimal>("KdeReturnFee");
        if (d.Stage() != "RETURNED" || d.GetProperty<string>("KdeReturnPayer") != "PLATFORM" || fee <= 0)
            throw new UserFriendlyException("Chỉ thu lại phí hoàn đã do sàn chi trả một lần.");
        d.SetProperty("KdeReturnPayer", "SHOP");
        return fee;
    }

    public static decimal ConfirmLoss(DonHang d, NhanVienVanChuyen lead, DonHangTong master, string? reason)
    {
        RequireCarrier(d, lead, true);
        CheckPayment(master);
        var reverse = d.TrangThai == DonHang.TrangThaiYeuCauTraHang && d.GetProperty<bool>("KdeReverse");
        if ((!reverse && (d.TrangThai != DonHang.TrangThaiDangGiao || d.DaQuyetToan)) ||
            d.Stage() is not ("IN_WAIT" or "RETURN_IN_WAIT" or "OUT_WAIT" or "RETURN_OUT_WAIT" or "PICKED" or "WAREHOUSE" or "OUT" or "RETRY" or "RETURN" or "RETURN_STOCK" or "RETURN_OUT" or "RETURN_WAIT") ||
            string.IsNullOrWhiteSpace(d.GetProperty<string>("KdeIncident")) ||
            string.IsNullOrWhiteSpace(reason) || reason.Trim().Length < 5 ||
            d.ParcelValue() < 0 || (d.GetProperty<decimal?>("KdeHeld") == null && d.TienHang <= 0) ||
            d.GetProperty<string>("KdeRefund") != null ||
            (!d.DaQuyetToan && !string.IsNullOrEmpty(d.GetProperty<string>("KdeBatch"))))
            throw new UserFriendlyException("Cần biên bản đang mở, lý do, giá trị hàng và kiện đang do KDExpress giữ. Hủy bảng kê chưa chi trước.");
        if (reverse && IsCod(master) && !d.DaNopCod && d.TongTien > 0)
            throw new UserFriendlyException("Cần thu đủ COD trước khi hoàn tiền.");
        var value = d.ParcelValue();
        if (d.InCustody())
            d.SetProperty("KdeLossDebt", value);
        else
        {
            d.ShipperId = null;
            d.TenShipper = null;
        }
        d.SetProperty("KdeLossStage", d.Stage());
        d.SetProperty("KdeLossReason", reason.Trim());
        d.SetProperty("KdeCompensation", value);
        d.SetProperty("KdeIncident", "");
        d.SetProperty("KdeStage", "LOST");
        if (reverse) d.XuLyTraHang(true, "KDExpress xác nhận thất lạc hàng trả");
        else d.ChuyenTrangThai(DonHang.TrangThaiDaHuy);
        if (d.TongTien == 0 || (!reverse && IsCod(master))) d.SetProperty("KdeRefund", "ZERO");
        else d.SetProperty("KdeRefund", master.PhuongThucThanhToan switch
        {
            "KDpay" => "WALLET_PAID",
            "ChuyenKhoan" => "BANK_PENDING",
            _ => "CASH_PENDING"
        });
        return value;
    }

    public static void CheckIncident(this DonHang d)
    {
        if (!string.IsNullOrEmpty(d.GetProperty<string>("KdeIncident")))
            throw new UserFriendlyException("Kiện đang có biên bản ngoại lệ. Cần xử lý trước khi tiếp tục.");
    }

    public static void Incident(DonHang d, NhanVienVanChuyen lead, bool resolve, string? reason)
    {
        RequireCarrier(d, lead, true);
        if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length < 5 ||
            d.TrangThai is DonHang.TrangThaiDaHuy or DonHang.TrangThaiTraHang ||
            resolve != !string.IsNullOrEmpty(d.GetProperty<string>("KdeIncident")))
            throw new UserFriendlyException("Kiểm tra trạng thái ngoại lệ và nhập lý do từ 5 ký tự.");
        d.SetProperty("KdeIncident", resolve ? "" : reason.Trim());
    }

    public const string PickupDuty = "PICKUP";
    public const string DeliveryDuty = "DELIVERY";
    public static string? Duty(this NhanVienVanChuyen employee) => employee.GetProperty<string>("KdeDuty");

    public static void AssignDefault(DonHang order, NhanVienVanChuyen office, NhanVienVanChuyen[] staff)
    {
        if (office.Duty() != "OFFICE") return;
        var duty = order.Stage() switch
        {
            "READY" or "REVERSE_READY" or "RETURN_STOCK" => PickupDuty,
            "WAREHOUSE" => DeliveryDuty,
            _ => throw new UserFriendlyException("Chưa đến chặng phân công.")
        };
        RequireCarrier(order, office, true);
        var people = staff.Where(x => x.LeadId == office.Id && x.DangHoatDong &&
            x.VaiTro == NhanVienVanChuyen.RoleShipper && x.Duty() == duty).ToArray();
        if (people.Length != 1)
            throw new UserFriendlyException(duty == PickupDuty ? "Kiểm tra tài khoản COD lấy." : "Kiểm tra tài khoản COD giao.");
        order.ShipperId = people[0].NguoiDungId;
        order.TenShipper = people[0].HoTen;
    }

    public static void RequireCarrier(DonHang d, NhanVienVanChuyen actor, bool lead)
    {
        if (!lead && actor.Duty() is string duty && d.Stage() != "RETURN")
        {
            var required = d.Stage() is "READY" or "PICKED" or "REVERSE_READY" or "RETURN_STOCK" or "RETURN_OUT_WAIT" or "RETURN_OUT" or "RETURN_WAIT"
                ? PickupDuty : DeliveryDuty;
            if (duty != required) throw new UserFriendlyException("Nhiệm vụ không thuộc tài khoản COD này.");
        }
        if (!actor.DangHoatDong || string.IsNullOrWhiteSpace(d.MaVanDon) ||
            !BelongsTo(d, actor) ||
            (lead ? actor.VaiTro != NhanVienVanChuyen.RoleLead :
                actor.VaiTro != NhanVienVanChuyen.RoleShipper || actor.NguoiDungId != d.ShipperId))
            throw new UserFriendlyException("Bạn không được phân công xử lý vận đơn này.");
    }

    public static bool CanShip(DonHangTong? master) =>
        master != null && master.TrangThai != DonHangTong.TTDahuy && (IsCod(master) || IsPrepaid(master));

    public static void CheckPayment(DonHangTong master)
    {
        if (!CanShip(master))
            throw new UserFriendlyException("Đơn trả trước chưa được xác nhận thanh toán.");
    }

    public static (byte[] Data, string Extension) DecodeProof(string data)
    {
        const string png = "data:image/png;base64,";
        const string jpeg = "data:image/jpeg;base64,";
        var prefix = data.StartsWith(png, StringComparison.Ordinal) ? png : jpeg;
        if (data.Length > 4194304 + prefix.Length || !data.StartsWith(prefix, StringComparison.Ordinal))
            throw new UserFriendlyException("Chọn ảnh JPG hoặc PNG tối đa 3 MB.");
        var bytes = new byte[(data.Length - prefix.Length) * 3 / 4];
        if (!Convert.TryFromBase64String(data[prefix.Length..], bytes, out var size) || size < 16 ||
            !(prefix == png ? bytes.AsSpan().StartsWith(new byte[] {137,80,78,71,13,10,26,10})
                : bytes.AsSpan().StartsWith(new byte[] {255,216,255})))
            throw new UserFriendlyException("Ảnh không hợp lệ.");
        return (bytes[..size], prefix == png ? ".png" : ".jpg");
    }

    public static string ReportPickupFailure(DonHang d, NhanVienVanChuyen actor, string? reason)
    {
        RequireCarrier(d, actor, false);
        d.CheckIncident();
        var note = reason?.Trim();
        if (d.TrangThai != DonHang.TrangThaiChoLayHang || d.Stage() != "READY" ||
            note is not { Length: >= 5 and <= 500 })
            throw new UserFriendlyException("Chỉ báo lỗi khi chờ lấy hàng, lý do từ 5 đến 500 ký tự.");
        if (note == d.GetProperty<string>("KdePickupIssue"))
            throw new UserFriendlyException("Đã ghi nhận lý do này.");
        d.SetProperty("KdePickupIssue", note);
        return note;
    }

    public static void PickUp(DonHang d, NhanVienVanChuyen actor, DonHangTong master, DateTime now)
    {
        RequireCarrier(d, actor, false);
        CheckPayment(master);
        d.CheckIncident();
        if (d.TrangThai != DonHang.TrangThaiChoLayHang || d.Stage() != "READY")
            throw new UserFriendlyException("Kiện hàng chưa sẵn sàng hoặc đã lấy.");
        d.DanhDauDaLayHang(now);
        d.RemoveProperty("KdePickupIssue");
        d.SetProperty("KdeStage", "PICKED");
    }

    public static void StartReverse(DonHang d, DonHangTong master)
    {
        CheckPayment(master);
        d.CheckIncident();
        if (d.TrangThai != DonHang.TrangThaiYeuCauTraHang || d.Stage() != "DELIVERED" ||
            d.GetProperty<bool>("KdeReverse") || string.IsNullOrWhiteSpace(d.MaVanDon))
            throw new UserFriendlyException("Đơn chưa sẵn sàng thu hồi hoặc đã được duyệt.");
        d.SetProperty("KdeReverse", true);
        if (!IsCod(master) || d.TongTien == 0 || d.DaNopCod) PrepareReverse(d);
    }

    private static void PrepareReverse(DonHang d)
    {
        d.SetProperty("KdeStage", "REVERSE_READY");
        d.ShipperId = null;
        d.TenShipper = null;
    }

    public static void MarkCancellationRefund(DonHang d, bool bank)
    {
        if (d.TrangThai != DonHang.TrangThaiDaHuy || d.GetProperty<string>("KdeRefund") != null)
            throw new UserFriendlyException("Đơn chưa hủy hoặc đã có chứng từ hoàn.");
        d.SetProperty("KdeRefund", d.TongTien == 0 ? "ZERO" : bank ? "CANCEL_BANK_PENDING" : "WALLET_PAID");
    }

    public static void ConfirmCancellationRefund(DonHang d, decimal amount, Guid actor)
    {
        if (d.TrangThai != DonHang.TrangThaiDaHuy || d.GetProperty<string>("KdeRefund") != "CANCEL_BANK_PENDING" ||
            amount <= 0 || d.TongTien != amount || d.NguoiDungId == actor.ToString())
            throw new UserFriendlyException("Kiểm tra quyền, số tiền và trạng thái hoàn đơn hủy.");
        d.SetProperty("KdeRefund", "BANK_PAID");
    }

    public static string PrepareRefund(DonHang d, DonHangTong master)
    {
        CheckPayment(master);
        if (d.TrangThai != DonHang.TrangThaiTraHang || d.Stage() != "RETURNED" ||
            d.GetProperty<string>("KdeRefund") != null || (IsCod(master) && !d.DaNopCod && d.TongTien > 0))
            throw new UserFriendlyException("Đơn chưa đủ điều kiện hoặc đã có chứng từ hoàn.");
        var state = d.TongTien == 0 ? "ZERO" : master.PhuongThucThanhToan switch
        {
            "COD" => "CASH_PENDING",
            "ChuyenKhoan" => "BANK_PENDING",
            "KDpay" => "WALLET_PAID",
            _ => throw new UserFriendlyException("Không xác định được nguồn thanh toán.")
        };
        d.SetProperty("KdeRefund", state);
        return state;
    }

    public static string ConfirmRefund(DonHang d, NhanVienVanChuyen lead)
    {
        RequireCarrier(d, lead, true);
        if (d.TrangThai != DonHang.TrangThaiTraHang &&
            !(d.TrangThai == DonHang.TrangThaiDaHuy && d.Stage() == "LOST"))
            throw new UserFriendlyException("Đơn chưa hoàn tất kiểm định.");
        var state = d.GetProperty<string>("KdeRefund") switch
        {
            "CASH_PENDING" => "CASH_PAID",
            "BANK_PENDING" => "BANK_PAID",
            _ => throw new UserFriendlyException("Không có khoản chờ hoàn.")
        };
        d.SetProperty("KdeRefund", state);
        return state;
    }

    public static void InspectReverse(DonHang d, bool? resalable)
    {
        d.CheckIncident();
        if (d.TrangThai != DonHang.TrangThaiYeuCauTraHang || d.Stage() != "RETURN_WAIT" ||
            !d.GetProperty<bool>("KdeReverse") || !resalable.HasValue)
            throw new UserFriendlyException("Cần nhận lại hàng và ghi kết quả kiểm định trước khi hoàn tiền.");
        d.SetProperty("KdeResalable", resalable.Value);
        d.SetProperty("KdeStage", "RETURNED");
    }

    public static bool InCustody(this DonHang d) => d.ShipperId.HasValue && d.Stage() is
        "PICKED" or "IN_WAIT" or "OUT" or "RETRY" or "RETURN" or "RETURN_IN_WAIT" or "RETURN_OUT" or "RETURN_WAIT";

    public static decimal Liability(this DonHang d, bool cod)
    {
        if (!d.ShipperId.HasValue) return 0;
        if (d.Stage() == "LOST") return d.GetProperty<decimal>("KdeLossDebt");
        if (d.InCustody()) return d.ParcelValue();
        if (!cod) return 0;
        if (d.Stage() == "DELIVERED") return d.DaNopCod ? 0 : Math.Max(0, d.TongTien - d.Collected());
        return 0;
    }

    public static void ReceiveLoss(DonHang d, NhanVienVanChuyen lead, decimal amount)
    {
        RequireCarrier(d, lead, true);
        if (d.Stage() != "LOST" || amount <= 0 || amount != d.Liability(false))
            throw new UserFriendlyException("Khoản thu bồi thường phải khớp toàn bộ nợ của kiện.");
        d.SetProperty("KdeLossDebt", 0m);
    }

    public static string Move(DonHang d, NhanVienVanChuyen actor, string action)
    {
        d.CheckIncident();
        RequireCarrier(d, actor, action is "IN" or "RETURN_IN" or "DISPATCH" or "DISPATCH_RETURN");
        if (action is "DISPATCH" or "DISPATCH_RETURN" && !d.ShipperId.HasValue)
            throw new UserFriendlyException("Chưa phân công nhân viên nhận hàng.");
        if (d.TrangThai != DonHang.TrangThaiDangGiao &&
            !(d.TrangThai == DonHang.TrangThaiYeuCauTraHang && d.GetProperty<bool>("KdeReverse")))
            throw new UserFriendlyException("Đơn không còn trong quá trình vận chuyển.");
        var (next, title) = (d.Stage(), action) switch
        {
            ("PICKED" or "RETRY", "HAND_IN") => ("IN_WAIT", "Nhân viên đã bàn giao, chờ nhập kho"),
            ("RETURN", "HAND_IN") => ("RETURN_IN_WAIT", "Chờ bưu cục nhận hàng hoàn"),
            ("IN_WAIT", "IN") => ("WAREHOUSE", "Bưu cục đã nhập kho"),
            ("WAREHOUSE", "DISPATCH") => ("OUT_WAIT", "Bưu cục bàn giao, chờ COD giao nhận"),
            ("OUT_WAIT", "OUT") => ("OUT", "Đã xuất kho, nhân viên đang giao hàng"),
            ("OUT", "DELIVERED") => ("DELIVERED", "Đã giao hàng"),
            ("OUT", "RETRY_DELIVERY") => ("RETRY", "Giao chưa thành công, chờ giao lại"),
            ("OUT", "DELIVERY_FAILED") => ("RETURN", "Giao thất bại, chờ chuyển hoàn"),
            ("REVERSE_READY", "REVERSE_PICK") => ("RETURN", "Đã nhận hàng trả từ khách"),
            ("RETURN_OUT", "RETURN_RETRY") => ("RETURN", "Không bàn giao được, chờ nhập lại kho hoàn"),
            ("RETURN_IN_WAIT", "RETURN_IN") => ("RETURN_STOCK", "Bưu cục đã nhập kho hoàn"),
            ("RETURN_STOCK", "DISPATCH_RETURN") => ("RETURN_OUT_WAIT", "Bưu cục bàn giao, chờ COD lấy nhận hoàn"),
            ("RETURN_OUT_WAIT", "RETURN_OUT") => ("RETURN_OUT", "Đang trả hàng về shop"),
            ("RETURN_OUT", "RETURN_HANDOFF") => ("RETURN_WAIT", "Chờ shop xác nhận nhận hàng hoàn"),
            _ => throw new UserFriendlyException("Thao tác không hợp lệ với chặng hiện tại.")
        };
        if (next is "WAREHOUSE" or "RETURN_STOCK")
        {
            d.ShipperId = null;
            d.TenShipper = null;
        }
        if (action is "RETRY_DELIVERY" or "DELIVERY_FAILED")
        {
            var failures = d.GetProperty<int>("KdeFailures") + 1;
            d.SetProperty("KdeFailures", failures);
            if (failures >= (d.GetProperty<int?>("KdeLimit") ?? 3))
            {
                next = "RETURN";
                title = $"Đã giao thất bại {failures} lần, chờ chuyển hoàn";
            }
        }
        d.SetProperty("KdeStage", next);
        return title;
    }

    public static void Submit(DonHang d, NhanVienVanChuyen actor, DonHangTong master, string receipt)
    {
        RequireCarrier(d, actor, false);
        CheckPayment(master);
        if (!IsCod(master) || d.Stage() != "DELIVERED" || d.DaNopCod ||
            d.Receipt() != null || d.TongTien <= 0)
            throw new UserFriendlyException("Đơn không đủ điều kiện lập phiếu COD.");
        d.SetProperty("KdeReceipt", receipt);
    }

    public static decimal HoldSurplus(DonHang d, NhanVienVanChuyen actor, decimal counted)
    {
        RequireCarrier(d, actor, true);
        var excess = counted - (d.TongTien - d.Collected());
        if (excess <= 0 || d.DaNopCod || counted != decimal.Truncate(counted) ||
            d.GetProperty<decimal>("KdeExcess") != 0 || d.ShipperId == null || d.Receipt() == null)
            throw new UserFriendlyException("Kiểm tra tiền thừa và phiếu nộp.");
        d.SetProperty("KdeExcess", excess);
        d.SetProperty("KdeDepositor", d.ShipperId.Value.ToString());
        return excess;
    }

    public static decimal ReleaseSurplus(DonHang d, NhanVienVanChuyen actor, decimal amount)
    {
        RequireCarrier(d, actor, true);
        if (!d.DaNopCod || amount <= 0 || d.GetProperty<decimal>("KdeExcess") != amount)
            throw new UserFriendlyException("Khoản treo đã thay đổi hoặc đã hoàn.");
        d.SetProperty("KdeExcess", 0m);
        return amount;
    }

    public static void Receive(DonHang d, NhanVienVanChuyen actor, DonHangTong master, decimal amount, DateTime now)
    {
        RequireCarrier(d, actor, true);
        CheckPayment(master);
        if (actor.NguoiDungId == d.ShipperId || !IsCod(master) || d.Receipt() == null ||
            d.DaNopCod || d.Stage() != "DELIVERED" ||
            amount <= 0 || amount != decimal.Truncate(amount) || d.Collected() + amount > d.TongTien)
            throw new UserFriendlyException("Kiểm tra phiếu và số tiền còn phải nộp.");
        var total = d.Collected() + amount;
        d.SetProperty("KdeReceived", total);
        if (total == d.TongTien)
        {
            d.DaNopCod = true;
            d.ThoiGianNopCod = now;
            if (d.GetProperty<bool>("KdeReverse")) PrepareReverse(d);
        }
    }

    public static void CheckSettlement(DonHang d, NhanVienVanChuyen actor, DonHangTong master)
    {
        RequireCarrier(d, actor, true);
        CheckPayment(master);
        d.CheckIncident();
        if (d.TrangThai is not (DonHang.TrangThaiHoanThanh or DonHang.TrangThaiTuChoiTraHang) || d.DaQuyetToan ||
            d.CuaHangId == Guid.Empty || (IsCod(master) && d.TongTien > 0 && !d.DaNopCod))
            throw new UserFriendlyException("Đơn đã quyết toán hoặc chưa thu đủ tiền.");
    }

    public static void Settle(DonHang d, NhanVienVanChuyen actor, DonHangTong master, string batch)
    {
        CheckSettlement(d, actor, master);
        d.DanhDauDaQuyetToan();
        d.SetProperty("KdeBatch", batch);
    }
}
