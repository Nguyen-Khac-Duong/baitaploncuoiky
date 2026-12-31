using System;
using Volo.Abp;
using Volo.Abp.Data;
using Xunit;
using static testtttt88.DonHangs.KdExpressManager;

namespace testtttt88.DonHangs;

public class KdExpressManagerTests
{
    private readonly NhanVienVanChuyen lead = new(Guid.NewGuid(), Guid.NewGuid(), "Lead", "lead@example.test", "KDExpress", NhanVienVanChuyen.RoleLead);
    private readonly NhanVienVanChuyen driver;
    private readonly DonHangTong master = new() { NguoiDungId = Guid.NewGuid().ToString() };
    private readonly DonHang order = new() { TongTien = 1030000, CuaHangId = Guid.NewGuid() };

    public KdExpressManagerTests()
    {
        driver = new(Guid.NewGuid(), Guid.NewGuid(), "Driver", "driver@example.test", "KDExpress", NhanVienVanChuyen.RoleShipper, lead.Id);
        order.GanVanDon("KDExpress", "KDE1", null);
        order.ShipperId = driver.NguoiDungId;
        order.SetProperty("KdeOffice", lead.Id.ToString());
    }

    [Theory]
    [InlineData("COD", "DangXuLy", true)]
    [InlineData("ChuyenKhoan", "DangXuLy", false)]
    [InlineData("ChuyenKhoan", "ChoChuyenKhoan", false)]
    [InlineData("ChuyenKhoan", "DaThanhToan", true)]
    public void CsvPaymentEligibility(string method, string state, bool expected)
    {
        master.PhuongThucThanhToan = method;
        master.TrangThai = state;
        Assert.Equal(expected, CanShip(master));
        Assert.False(CanShip(null));
    }

    [Theory]
    [InlineData("DangXuLy")]
    [InlineData("ChoChuyenKhoan")]
    public void BuyerConfirmsVietQrOnce(string state)
    {
        master.PhuongThucThanhToan = "ChuyenKhoan";
        master.TrangThai = state;
        var buyer = Guid.Parse(Assert.IsType<string>(master.NguoiDungId));
        var child = new DonHang { DonHangTongId = master.Id };
        Assert.Throws<UserFriendlyException>(() => ConfirmVietQr(master, Guid.NewGuid(), [child]));
        Assert.Throws<UserFriendlyException>(() => ConfirmVietQr(master, buyer, [order]));
        ConfirmVietQr(master, buyer, [child]);
        Assert.True(IsPrepaid(master));
        Assert.Throws<UserFriendlyException>(() => ConfirmVietQr(master, buyer, [child]));
    }

    [Fact]
    public void PrepaidParcelStaysWithOfficeUntilDriverAccepts()
    {
        master.PhuongThucThanhToan = "ChuyenKhoan";
        master.TrangThai = "DaThanhToan";
        order.SetProperty("KdeHeld", 1000000m);
        PickUp(order, driver, master, DateTime.UtcNow);
        Move(order, driver, "HAND_IN");
        Assert.Equal(1000000m, order.Liability(false));
        Move(order, lead, "IN");
        Assert.True(order.OfficeCustody());
        order.ShipperId = driver.NguoiDungId;
        Move(order, lead, "DISPATCH");
        Assert.True(order.OfficeCustody());
        Assert.Equal(0, order.Liability(false));
        Move(order, driver, "OUT");
        Assert.False(order.OfficeCustody());
        Assert.Equal(1000000m, order.Liability(false));
    }

    [Theory]
    [InlineData("COD", -1030000)]
    [InlineData("ChuyenKhoan", 0)]
    public void ClearingDoesNotPayShopOrDuplicateFreight(string method, int cash)
    {
        master.PhuongThucThanhToan = method;
        master.TrangThai = "DaThanhToan";
        order.PhiVanChuyen = 30000;
        order.ThucNhanCuaShop = 950000;
        order.TienHoaHongSan = 50000;
        Deliver();
        if (IsCod(master))
        {
            Assert.Throws<UserFriendlyException>(() => ClearCarrier(order, lead, master));
            Submit(order, driver, master, "P1");
            Receive(order, lead, master, order.TongTien, DateTime.UtcNow);
        }
        ClearCarrier(order, lead, master);
        Assert.False(order.DaQuyetToan);
        Assert.Throws<UserFriendlyException>(() => ClearCarrier(order, lead, master));
        var transfer = new ButToanVanChuyen(Guid.NewGuid(), order, lead.Id, lead.NguoiDungId, "CARRIER_CLEAR", "VC", cod:IsCod(master));
        Assert.Equal(cash, transfer.QuyCod);
        Assert.Equal(30000, transfer.Cuoc);
        Assert.Equal(0, transfer.TienShop);
        Settle(order, lead, master, "DS");
        var pay = new ButToanVanChuyen(Guid.NewGuid(), order, lead.Id, lead.NguoiDungId, "PAY", "DS", cod:IsCod(master));
        Assert.Equal(0, pay.Cuoc);
        Assert.Equal(0, pay.QuyCod);
        Assert.Equal(950000, pay.TienShop);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void FreeShippingDoesNotReduceCarrierFee(bool platform)
    {
        order.TienHang = 1000000;
        order.PhiVanChuyen = 30000;
        order.ThucNhanCuaShop = 950000;
        order.TienHoaHongSan = 50000;
        if (platform) AllocateSubsidy([order], 30000, true);
        else ApplyShopShipping(order, 30000);
        Deliver();
        Submit(order, driver, master, "P");
        Receive(order, lead, master, order.TongTien, DateTime.UtcNow);
        ClearCarrier(order, lead, master);
        var line = new ButToanVanChuyen(Guid.NewGuid(), order, lead.Id, lead.NguoiDungId, "CARRIER_CLEAR", "VC", cod:true);
        Assert.Equal(30000, line.Cuoc);
        Assert.Equal(970000, line.PlatformTransfer());
        Settle(order, lead, master, "DS");
        var pay = new ButToanVanChuyen(Guid.NewGuid(), order, lead.Id, lead.NguoiDungId, "PAY", "DS", cod:true);
        Assert.Equal(0, pay.PlatformTransfer());
        Assert.Equal(line.PlatformTransfer(), pay.TienShop + pay.HoaHong - pay.TaiTro);
    }

    [Fact]
    public void PlatformCanRecoverReturnFeeWithoutPayingCarrierTwice()
    {
        order.SetProperty("KdeStage", "RETURNED");
        order.SetProperty("KdeReturnFee", 15000m);
        Assert.Throws<UserFriendlyException>(() => RecoverReturnFee(order));
        order.SetProperty("KdeReturnPayer", "PLATFORM");
        var freight = new ButToanVanChuyen(Guid.NewGuid(), order, lead.Id, lead.NguoiDungId, "RETURN_FEE", "PH");
        var fee = RecoverReturnFee(order);
        var charge = new ButToanVanChuyen(Guid.NewGuid(), order, lead.Id, Guid.NewGuid(), "SHOP_RETURN_FEE", "PH", fee);
        Assert.Equal(0, freight.TaiTro + charge.TaiTro);
        Assert.Equal(-15000, charge.TienShop);
        Assert.Equal(-15000, freight.PlatformTransfer() + charge.PlatformTransfer());
        Assert.Throws<UserFriendlyException>(() => RecoverReturnFee(order));
    }

    private void Dispatch()
    {
        Move(order, driver, "HAND_IN");
        Move(order, lead, "IN");
        Assert.Null(order.ShipperId);
        order.ShipperId = driver.NguoiDungId;
        Move(order, lead, "DISPATCH");
        Move(order, driver, "OUT");
    }

    private void Deliver()
    {
        PickUp(order, driver, master, DateTime.UtcNow);
        Dispatch();
        Move(order, driver, "DELIVERED");
        order.ChuyenTrangThai(DonHang.TrangThaiHoanThanh);
    }

    [Fact]
    public void CashRequiresIndependentFullReceiptBeforeSingleSettlement()
    {
        Deliver();
        Assert.False(order.DaQuyetToan);
        Submit(order, driver, master, "P1");
        Assert.Throws<UserFriendlyException>(() => Submit(order, driver, master, "P2"));
        Assert.Throws<UserFriendlyException>(() => Receive(order, driver, master, 1030000, DateTime.UtcNow));
        Receive(order, lead, master, 1000000, DateTime.UtcNow);
        Assert.False(order.DaNopCod);
        Assert.Equal(30000, order.Liability(IsCod(master)));
        Assert.Throws<UserFriendlyException>(() => Settle(order, lead, master, "S1"));
        Assert.Throws<UserFriendlyException>(() => Receive(order, lead, master, 30001, DateTime.UtcNow));
        Receive(order, lead, master, 30000, DateTime.UtcNow);
        Assert.True(order.DaNopCod);
        Assert.Equal(0, order.Liability(IsCod(master)));
        Settle(order, lead, master, "S1");
        Assert.True(order.DaQuyetToan);
        Assert.Throws<UserFriendlyException>(() => Settle(order, lead, master, "S2"));
    }

    [Theory]
    [InlineData("ChuyenKhoan")]
    [InlineData("KDpay")]
    public void VerifiedPrepaidNeverCreatesCashDebt(string method)
    {
        order.PhiVanChuyen = 30000;
        order.TienHang = 1000000;
        master.PhuongThucThanhToan = method;
        Assert.Throws<UserFriendlyException>(() => PickUp(order, driver, master, DateTime.UtcNow));
        master.TrangThai = "DaThanhToan";
        Deliver();
        Assert.Throws<UserFriendlyException>(() => Submit(order, driver, master, "P1"));
        Assert.Equal(0, order.Liability(IsCod(master)));
        Settle(order, lead, master, "S1");
        Assert.True(order.DaQuyetToan);
    }

    [Fact]
    public void EnforcesCustodyAndReturnAfterThreeAttempts()
    {
        PickUp(order, driver, master, DateTime.UtcNow);
        Assert.Throws<UserFriendlyException>(() => Move(order, driver, "DELIVERED"));
        for (var i = 0; i < 3; i++)
        {
            Dispatch();
            Move(order, driver, "RETRY_DELIVERY");
        }
        Assert.Equal("RETURN", order.Stage());
        Assert.Throws<UserFriendlyException>(() => Move(order, lead, "IN"));
        Move(order, driver, "HAND_IN");
        Move(order, lead, "RETURN_IN");
        order.ShipperId = driver.NguoiDungId;
        Move(order, lead, "DISPATCH_RETURN");
        Move(order, driver, "RETURN_OUT");
        Move(order, driver, "RETURN_HANDOFF");
        Assert.Equal("RETURN_WAIT", order.Stage());
        Assert.False(order.DaQuyetToan);
    }

    [Fact]
    public void RejectsWrongOfficeEvenWithMatchingName()
    {
        driver.LeadId = Guid.NewGuid();
        Assert.Throws<UserFriendlyException>(() => PickUp(order, driver, master, DateTime.UtcNow));
    }

    [Fact]
    public void RejectsForeignOrPartiallyShippedCancellation()
    {
        var buyer = Guid.Parse(master.NguoiDungId!);
        order.DonHangTongId = master.Id;
        Assert.Throws<UserFriendlyException>(() => ValidateCancellation(master, buyer, new[] { order }));
        order.TrangThai = DonHang.TrangThaiChoXuLy;
        Assert.Throws<UserFriendlyException>(() => ValidateCancellation(master, Guid.NewGuid(), new[] { order }));
        ValidateCancellation(master, buyer, new[] { order });
        master.TrangThai = DonHangTong.TTDahuy;
        Assert.Throws<UserFriendlyException>(() => ValidateCancellation(master, buyer, new[] { order }));
    }

    [Fact]
    public void QuoteUsesHigherWeightAndRoundsUpSteps()
    {
        var sp = new SanPhams.SanPham();
        BangCuoc.Package(sp, 1001, 10, 10, 10);
        var rates = new BangCuoc();
        var items = new[] { (sp, 1) };
        var price = rates.Quote("Q1, HCM", "Q2, HCM", items, false);
        Assert.Equal(25000, price.Phi);
        BangCuoc.Package(sp, 500, 20, 25, 20);
        Assert.Equal(50000, rates.Quote("Q1, HCM", "Cầu Giấy, Hà Nội", items, true).Phi);
        Assert.Equal(25000, price.Phi);
    }

    [Fact]
    public void FeesAndFreeshipDoNotReduceMerchantCommissionBase()
    {
        var a = new DonHang { CuaHangId = Guid.NewGuid(), TienHang = 1000000, PhiVanChuyen = 30000,
            TongTien = 1030000, ThucNhanCuaShop = 950000, TienHoaHongSan = 50000 };
        AllocateSubsidy(new[] { a }, 20000, true);
        Assert.Equal(1010000, a.TongTien);
        Assert.Equal(a.TongTien + 20000, a.ThucNhanCuaShop + a.TienHoaHongSan + a.PhiVanChuyen);
    }

    [Fact]
    public void MultiShopDiscountConservesEveryDong()
    {
        var a = new DonHang { CuaHangId = Guid.NewGuid(), TongTien = 115000, TienHang = 100000, PhiVanChuyen = 15000 };
        var b = new DonHang { CuaHangId = Guid.NewGuid(), TongTien = 230000, TienHang = 200000, PhiVanChuyen = 30000 };
        AllocateSubsidy(new[] { a, b }, 20001, true);
        Assert.Equal(324999, a.TongTien + b.TongTien);
        Assert.Equal(20001, a.GetProperty<decimal>("KdeSubsidy") + b.GetProperty<decimal>("KdeSubsidy"));
    }

    [Fact]
    public void MerchantCannotSpendLegacyMirroredBalanceTwice()
    {
        var wallet = new ViCuaHangs.ViCuaHang(Guid.NewGuid(), Guid.NewGuid()) { SoDuKhaDung = 200000 };
        Assert.Equal(0, wallet.CoTheChuyen());
        Assert.Throws<UserFriendlyException>(() => wallet.QuyetToanDonHang(95000, 100000));
        wallet.CongTienTamGiu(100000);
        wallet.QuyetToanDonHang(95000, 100000);
        Assert.Equal(95000, wallet.CoTheChuyen());
        wallet.TruTienRut(95000);
        Assert.Equal(200000, wallet.SoDuKhaDung);
        Assert.Throws<UserFriendlyException>(() => wallet.TruTienRut(95000));
    }

    [Fact]
    public void PendingReturnKeepsCashDebtButBlocksPayout()
    {
        Deliver();
        order.TrangThai = DonHang.TrangThaiYeuCauTraHang;
        Submit(order, driver, master, "P1");
        var opening = new ButToanVanChuyen(Guid.NewGuid(), order, lead.Id, driver.NguoiDungId, "OPENING_COD", "P1");
        Receive(order, lead, master, order.TongTien, DateTime.UtcNow);
        var payment = new ButToanVanChuyen(Guid.NewGuid(), order, lead.Id, lead.NguoiDungId, "RECEIVE", "P1", order.TongTien);
        Assert.Equal(0m, opening.NoShipper + payment.NoShipper);
        Assert.Equal(order.TongTien, payment.QuyCod);
        Assert.Throws<UserFriendlyException>(() => CheckSettlement(order, lead, master));
    }

    [Fact]
    public void DisputedBatchMustBeVoidedBeforeReissueAndPaymentIsFinal()
    {
        var orders = new[] { order };
        var batch = new PhienDoiSoat(Guid.NewGuid(), lead.Id, orders);
        Assert.Throws<UserFriendlyException>(() => batch.Change("PAY", orders, null));
        batch.Change("DISPUTE", orders, "Sai phí");
        Assert.Throws<UserFriendlyException>(() => batch.Change("APPROVE", orders, null));
        Assert.Throws<UserFriendlyException>(() => new PhienDoiSoat(Guid.NewGuid(), lead.Id, orders));
        batch.Change("VOID", orders, "Lập lại");
        var replacement = new PhienDoiSoat(Guid.NewGuid(), lead.Id, orders);
        replacement.Change("APPROVE", orders, null);
        replacement.Change("PAY", orders, null);
        Assert.Equal("DA_TRA", replacement.TrangThai);
        Assert.Throws<UserFriendlyException>(() => replacement.Change("PAY", orders, null));
        Assert.Throws<UserFriendlyException>(() => replacement.Change("VOID", orders, "Hủy"));
    }

    [Fact]
    public void ReceiptReplayMatchesOnlyOriginalAmountActorAndOpeningBalance()
    {
        Deliver();
        Submit(order, driver, master, "P2");
        Receive(order, lead, master, 100000, DateTime.UtcNow);
        var entry = new ButToanVanChuyen(Guid.NewGuid(), order, lead.Id, lead.NguoiDungId, "RECEIVE", "P2", 100000);
        Receive(order, lead, master, 100000, DateTime.UtcNow);
        Assert.True(entry.MatchesPayment(order, lead, 0, 100000));
        Assert.False(entry.MatchesPayment(order, lead, 100000, 100000));
        Assert.False(entry.MatchesPayment(order, lead, 10000, 90000));
        Assert.Throws<UserFriendlyException>(() => entry.MatchesPayment(order, driver, 0, 100000));
        Assert.Equal(200000m, order.Collected());
    }

    [Fact]
    public void PlatformVoucherReleasedOnlyOnceAfterLastCancellation()
    {
        Assert.False(ReleasePlatformVoucher(master, false));
        Assert.True(ReleasePlatformVoucher(master, true));
        Assert.False(ReleasePlatformVoucher(master, true));
    }

    [Fact]
    public void ShiftCarriesStockAndMoneyWithoutRecountingClosedRows()
    {
        order.MaDon = "DH1";
        ButToanVanChuyen Row(string type, decimal amount = 0) =>
            new(Guid.NewGuid(), order, lead.Id, lead.NguoiDungId, type, "P", amount);
        var incoming = Row("IN");
        var first = CaBuuCuc.Preview(Guid.NewGuid(), lead.Id, [], [incoming]);
        Assert.Throws<UserFriendlyException>(() => first.Close(1, 1, 0, "", ""));
        Assert.Throws<UserFriendlyException>(() => first.Close(1, 1, 0, "DH1 dh1", ""));
        first.Close(1, 1, 0, "dh1", "");
        Deliver();
        Submit(order, driver, master, "P");
        Receive(order, lead, master, 100000, DateTime.UtcNow);
        var outgoing = Row("OUT");
        var cash = Row("RECEIVE", 100000);
        var second = CaBuuCuc.Preview(Guid.NewGuid(), lead.Id, [first], [incoming, outgoing, cash]);
        Assert.Equal(1, second.TonDau);
        Assert.Equal(1, second.Xuat);
        Assert.Equal("", second.TonKho);
        Assert.Throws<UserFriendlyException>(() => second.Close(2, 1, 100000, "", ""));
        Assert.Throws<UserFriendlyException>(() => second.Close(2, 2, 99000, "", ""));
        second.Close(2, 2, 99000, "DH2", "Thiếu tiền, thừa kiện");
        Assert.Equal("DH2", second.Thua);
        var third = CaBuuCuc.Preview(Guid.NewGuid(), lead.Id, [first, second], [cash, outgoing, incoming]);
        Assert.Equal(100000, third.DauCa);
        Assert.Equal(0, third.Thu);
        Assert.Equal(0, third.SoDong);
    }

    [Fact]
    public void ReverseWaitsForCodAndInspectionAndCanRetryAbsentShop()
    {
        Deliver();
        order.TrangThai = DonHang.TrangThaiYeuCauTraHang;
        StartReverse(order, master);
        Assert.Equal(driver.NguoiDungId, order.ShipperId);
        Assert.Throws<UserFriendlyException>(() => InspectReverse(order, true));
        Submit(order, driver, master, "R");
        Receive(order, lead, master, order.TongTien, DateTime.UtcNow);
        Assert.Null(order.ShipperId);
        Assert.Equal("REVERSE_READY", order.Stage());
        order.ShipperId = driver.NguoiDungId;
        Move(order, driver, "REVERSE_PICK");
        Move(order, driver, "HAND_IN");
        Move(order, lead, "RETURN_IN");
        order.ShipperId = driver.NguoiDungId;
        Move(order, lead, "DISPATCH_RETURN");
        Move(order, driver, "RETURN_OUT");
        Move(order, driver, "RETURN_RETRY");
        Move(order, driver, "HAND_IN");
        Move(order, lead, "RETURN_IN");
        order.ShipperId = driver.NguoiDungId;
        Move(order, lead, "DISPATCH_RETURN");
        Move(order, driver, "RETURN_OUT");
        Move(order, driver, "RETURN_HANDOFF");
        Assert.Throws<UserFriendlyException>(() => InspectReverse(order, null));
        InspectReverse(order, false);
        Assert.Equal("RETURNED", order.Stage());
        Assert.Throws<UserFriendlyException>(() => InspectReverse(order, true));
        var refund = new ButToanVanChuyen(Guid.NewGuid(), order, lead.Id, Guid.NewGuid(), "REFUND", "R", cod: true);
        Assert.Equal(0, refund.QuyCod);
        order.XuLyTraHang(true, "Kiểm định");
        Assert.Equal("CASH_PENDING", PrepareRefund(order, master));
        Assert.Throws<UserFriendlyException>(() => ConfirmRefund(order, driver));
        var state = ConfirmRefund(order, lead);
        var payment = new ButToanVanChuyen(Guid.NewGuid(), order, lead.Id, lead.NguoiDungId, state, "HT");
        Assert.Equal(-order.TongTien, payment.QuyCod);
        Assert.Throws<UserFriendlyException>(() => ConfirmRefund(order, lead));
    }

    [Fact]
    public void FreeshipBudgetReservesReleasesAndReversesSpent()
    {
        var voucher = new Vouchers.Voucher { LoaiGiamGia = "Freeship", SoLuong = 3 };
        voucher.ConfigureFunding(30000, 40);
        voucher.Reserve(20000);
        Assert.Throws<UserFriendlyException>(() => voucher.Reserve(10001));
        voucher.MoveBudget(5000, false, false);
        voucher.MoveBudget(15000, true, false);
        Assert.Equal(15000, voucher.Spent());
        Assert.Equal(0, voucher.Reserved());
        voucher.MoveBudget(15000, false, true);
        Assert.Equal(0, voucher.Spent());
        Assert.Throws<UserFriendlyException>(() => voucher.MoveBudget(1, false, true));
        voucher.CuaHangId = Guid.NewGuid();
        Assert.Throws<UserFriendlyException>(() => voucher.ConfigureFunding(0, 50));
    }

    [Fact]
    public void ExcessNeverInflatesCodAndCanOnlyBeReturnedOnce()
    {
        Deliver();
        Submit(order, driver, master, "P");
        var extra = HoldSurplus(order, lead, 1100000);
        Assert.Equal(70000, extra);
        Receive(order, lead, master, 1100000 - extra, DateTime.UtcNow);
        Assert.Equal(order.TongTien, order.Collected());
        Assert.Throws<UserFriendlyException>(() => ReleaseSurplus(order, driver, extra));
        Assert.Equal(extra, ReleaseSurplus(order, lead, extra));
        Assert.Throws<UserFriendlyException>(() => ReleaseSurplus(order, lead, extra));
    }

    [Fact]
    public void IncidentStopsMovementAndSettlementButAllowsCashCollection()
    {
        Deliver();
        Incident(order, lead, false, "Hàng hư hỏng");
        Submit(order, driver, master, "P");
        Receive(order, lead, master, order.TongTien, DateTime.UtcNow);
        Assert.Throws<UserFriendlyException>(() => CheckSettlement(order, lead, master));
        Assert.Throws<UserFriendlyException>(() => Incident(order, driver, true, "Tự bỏ giữ"));
        Incident(order, lead, true, "Đã kiểm tra biên bản");
        CheckSettlement(order, lead, master);
    }

    [Theory]
    [InlineData("SHOP", -15000, 0, 15000)]
    [InlineData("PLATFORM", 0, 15000, 15000)]
    [InlineData("EXPRESS", 0, 0, 0)]
    public void ReturnFeeHasOnePayer(string payer, int shop, int platform, int freight)
    {
        order.SetProperty("KdeReturnFee", 15000);
        order.SetProperty("KdeStage", "RETURNED");
        order.TrangThai = DonHang.TrangThaiDaHuy;
        ChargeReturn(order, lead, payer, "Biên bản kiểm định");
        var entry = new ButToanVanChuyen(Guid.NewGuid(), order, lead.Id, lead.NguoiDungId, "RETURN_FEE", "PH");
        Assert.Equal(shop, entry.TienShop);
        Assert.Equal(platform, entry.TaiTro);
        Assert.Equal(freight, entry.Cuoc);
        Assert.Throws<UserFriendlyException>(() => ChargeReturn(order, lead, payer, "Ghi lại"));
    }

    [Theory]
    [InlineData("COD", "ZERO")]
    [InlineData("KDpay", "WALLET_PAID")]
    [InlineData("ChuyenKhoan", "BANK_PENDING")]
    public void LostShipmentCompensatesGoodsOnly(string method, string expected)
    {
        master.PhuongThucThanhToan = method;
        master.TrangThai = "DaThanhToan";
        order.SetProperty("KdeHeld", 1000000m);
        PickUp(order, driver, master, DateTime.UtcNow);
        Incident(order, lead, false, "Kiện thất lạc");
        Assert.Throws<UserFriendlyException>(() => ConfirmLoss(order, driver, master, "Tự duyệt"));
        Assert.Equal(1000000, ConfirmLoss(order, lead, master, "Xác nhận mất"));
        Assert.Equal(expected, order.GetProperty<string>("KdeRefund"));
        Assert.Equal(DonHang.TrangThaiDaHuy, order.TrangThai);
        Assert.Throws<UserFriendlyException>(() => ConfirmLoss(order, lead, master, "Gửi lại"));
        if (method == "ChuyenKhoan") Assert.Equal("BANK_PAID", ConfirmRefund(order, lead));
    }

    [Fact]
    public void FixedCrewRoutesPickupDeliveryAndReturnWithoutManualAssignment()
    {
        lead.SetProperty("KdeDuty", "OFFICE");
        driver.SetProperty("KdeDuty", DeliveryDuty);
        var pickup = new NhanVienVanChuyen(Guid.NewGuid(), Guid.NewGuid(), "Pickup", "pickup@test.local",
            "KDExpress", NhanVienVanChuyen.RoleShipper, lead.Id);
        pickup.SetProperty("KdeDuty", PickupDuty);
        NhanVienVanChuyen[] staff = [driver, pickup];
        AssignDefault(order, lead, staff);
        Assert.Equal(pickup.NguoiDungId, order.ShipperId);
        Assert.Throws<UserFriendlyException>(() => PickUp(order, driver, master, DateTime.UtcNow));
        PickUp(order, pickup, master, DateTime.UtcNow);
        Assert.Throws<UserFriendlyException>(() => Move(order, lead, "IN"));
        Move(order, pickup, "HAND_IN");
        Assert.Equal(order.TongTien, order.Liability(IsCod(master)));
        Move(order, lead, "IN");
        AssignDefault(order, lead, staff);
        Assert.Equal(driver.NguoiDungId, order.ShipperId);
        Assert.Equal(0, order.Liability(IsCod(master)));
        Assert.Throws<UserFriendlyException>(() => Move(order, driver, "OUT"));
        Assert.Throws<UserFriendlyException>(() => Move(order, driver, "DISPATCH"));
        Assert.Throws<UserFriendlyException>(() => Move(order, pickup, "OUT"));
        Move(order, lead, "DISPATCH");
        Move(order, driver, "OUT");
        Move(order, driver, "DELIVERY_FAILED");
        Assert.Equal(order.TongTien, order.Liability(IsCod(master)));
        Move(order, driver, "HAND_IN");
        Move(order, lead, "RETURN_IN");
        AssignDefault(order, lead, staff);
        Assert.Equal(pickup.NguoiDungId, order.ShipperId);
        Move(order, lead, "DISPATCH_RETURN");
        Move(order, pickup, "RETURN_OUT");
        Move(order, pickup, "RETURN_HANDOFF");
        Assert.Equal("RETURN_WAIT", order.Stage());
    }

    [Fact]
    public void LiabilityFollowsParcelCashAndConfirmedLoss()
    {
        order.TongTien = 5000000;
        order.SetProperty("KdeHeld", 4900000m);
        PickUp(order, driver, master, DateTime.UtcNow);
        Assert.Equal(4900000, order.Liability(false));
        Assert.True(order.InCustody());
        Dispatch();
        Assert.Equal(4900000, order.Liability(IsCod(master)));
        Incident(order, lead, false, "Mất hàng khi giao");
        ConfirmLoss(order, lead, master, "Xác minh thất lạc");
        Assert.False(order.InCustody());
        Assert.Equal(4900000, order.Liability(IsCod(master)));
        Assert.Throws<UserFriendlyException>(() => ReceiveLoss(order, driver, 4900000));
        ReceiveLoss(order, lead, 4900000);
        Assert.Equal(0, order.Liability(IsCod(master)));
        Assert.Throws<UserFriendlyException>(() => ReceiveLoss(order, lead, 4900000));
    }

    [Fact]
    public void FiveMillionIsCountedOnceUntilOfficeReceivesCash()
    {
        order.TongTien = 5000000;
        Deliver();
        Assert.False(order.InCustody());
        Submit(order, driver, master, "P1");
        Assert.Equal(5000000, order.Liability(IsCod(master)));
        Receive(order, lead, master, 3000000, DateTime.UtcNow);
        Assert.Equal(2000000, order.Liability(IsCod(master)));
        Receive(order, lead, master, 2000000, DateTime.UtcNow);
        Assert.Equal(0, order.Liability(IsCod(master)));
    }

    [Fact]
    public void PickupFailureLeavesParcelWithShopUntilSuccessfulRetry()
    {
        Assert.Throws<UserFriendlyException>(() => ReportPickupFailure(order, lead, "Shop đóng cửa"));
        Assert.Throws<UserFriendlyException>(() => ReportPickupFailure(order, driver, "    x "));
        ReportPickupFailure(order, driver, "Shop đóng cửa");
        Assert.Throws<UserFriendlyException>(() => ReportPickupFailure(order, driver, "Shop đóng cửa"));
        Assert.Equal(0, order.Liability(true));
        Assert.Equal("READY", order.Stage());
        PickUp(order, driver, master, DateTime.UtcNow);
        Assert.Null(order.GetProperty<string>("KdePickupIssue"));
        Assert.Throws<UserFriendlyException>(() => ReportPickupFailure(order, driver, "Shop đóng cửa"));
    }

    [Fact]
    public void ThreeStoresChargeEachParcelOnceAndKeepQuotedRate()
    {
        var rates = new BangCuoc();
        var product = new SanPhams.SanPham();
        BangCuoc.Package(product, 1000, 10, 10, 10);
        DonHang From(string origin)
        {
            var quote = rates.Quote(origin, "Q1, HCM", new[] { (product, 1) }, false);
            var parcel = new DonHang(Guid.NewGuid(), "KD1", "Test", "0900000000", "Q1, HCM",
                cuaHangId: Guid.NewGuid(), phiVanChuyen: quote.Phi);
            parcel.ThemChiTiet(Guid.NewGuid(), Guid.NewGuid(), "Test", 1, 100000);
            return parcel;
        }
        var a = From("Q1, HCM");
        var b = From("Q2, HCM");
        var c = From("Ba Đình, Hà Nội");
        Assert.Equal(15000, a.PhiVanChuyen);
        Assert.Equal(20000, b.PhiVanChuyen);
        Assert.Equal(30000, c.PhiVanChuyen);
        Assert.Equal(365000, a.TongTien + b.TongTien + c.TongTien);
        BangCuoc.Package(product, 1001, 10, 10, 10);
        Assert.Equal(25000, From("Q2, HCM").PhiVanChuyen);
        rates.NoiTinh = 35000;
        Assert.Equal(20000, b.PhiVanChuyen);
        Assert.Equal(40000, From("Q2, HCM").PhiVanChuyen);
    }

    [Fact]
    public void InvalidMerchantAmountCannotBeBatched()
    {
        order.ThucNhanCuaShop = -1;
        Assert.Throws<UserFriendlyException>(() => new PhienDoiSoat(Guid.NewGuid(), lead.Id, [order]));
        Assert.Null(order.GetProperty<string>("KdeBatch"));
    }

    [Theory]
    [InlineData("COD")]
    [InlineData("KDpay")]
    public void ShopPayoutUsesOneFundingSource(string method)
    {
        order.ThucNhanCuaShop = 950000;
        order.PhiVanChuyen = 30000;
        order.TienHoaHongSan = 50000;
        master.PhuongThucThanhToan = method;
        if (!IsCod(master)) master.TrangThai = "DaThanhToan";
        Deliver();
        if (IsCod(master))
        {
            Submit(order, driver, master, "P1");
            Receive(order, lead, master, order.TongTien, DateTime.UtcNow);
        }
        Settle(order, lead, master, "S1");
        var row = new ButToanVanChuyen(Guid.NewGuid(), order, lead.Id, lead.NguoiDungId, "PAY", "S1", cod: IsCod(master));
        Assert.Equal(950000, row.TienShop);
        Assert.Equal(order.TongTien, row.TraTruoc - row.QuyCod);
        Assert.Equal(row.TienShop + row.Cuoc + row.HoaHong, row.TraTruoc - row.QuyCod);
    }

    [Fact]
    public void PrivateProofChecksFormatAndSize()
    {
        Assert.Throws<UserFriendlyException>(() => DecodeProof("https://example.test/public.jpg"));
        Assert.Throws<UserFriendlyException>(() => DecodeProof("data:image/png;base64,AAAAAAAAAAAAAAAAAAAAAAAA"));
        Assert.Throws<UserFriendlyException>(() => DecodeProof("data:image/jpeg;base64," + new string('A', 4194305)));
        Assert.Equal(".png", DecodeProof("data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mNk+A8AAQUBAScY42YAAAAASUVORK5CYII=").Extension);
    }
}
