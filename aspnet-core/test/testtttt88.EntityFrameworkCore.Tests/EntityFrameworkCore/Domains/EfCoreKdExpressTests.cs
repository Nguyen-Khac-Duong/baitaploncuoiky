using System;
using System.Linq;
using System.Security.Claims;
using Volo.Abp.Security.Claims;
using System.Threading.Tasks;
using testtttt88.CuaHangs;
using testtttt88.DonHangs;
using testtttt88.ViCuaHangs;
using Volo.Abp.Data;
using Volo.Abp.Domain.Repositories;
using Xunit;

namespace testtttt88.EntityFrameworkCore.Domains;

[Collection(testtttt88TestConsts.CollectionDefinitionName)]
public class EfCoreKdExpressTests : testtttt88TestBase<testtttt88EntityFrameworkCoreTestModule>
{
    [Fact]
    public async Task KeepShippingAndWalletSnapshotsAcrossTransactions()
    {
        var shopId = Guid.NewGuid();
        var orderId = Guid.NewGuid();
        var walletId = Guid.NewGuid();
        var delivered = new DateTime(2026, 12, 20, 10, 30, 0, DateTimeKind.Utc);
        var orders = GetRequiredService<IRepository<DonHang, Guid>>();
        var accounts = GetRequiredService<IRepository<ViCuaHang, Guid>>();
        await WithUnitOfWorkAsync(async () =>
        {
            var shop = new CuaHang(shopId, "KD Test", "kd-test", Guid.NewGuid(), "0912345678", "test@example.test", "Hà Nội");
            await GetRequiredService<IRepository<CuaHang, Guid>>().InsertAsync(shop);
            var order = new DonHang(orderId, "KDTEST001", "Test", "0912345678", "Hà Nội", 100000, cuaHangId: shopId);
            order.SetProperty("KdeHeld", 100000m);
            order.SetProperty("KdeReceived", 95000m);
            order.SetProperty("KdeDeliveredAt", delivered);
            order.SetProperty("KdeStage", "DELIVERED");
            await orders.InsertAsync(order);
            var wallet = new ViCuaHang(walletId, shopId);
            wallet.CongTienTamGiu(100000);
            wallet.QuyetToanDonHang(95000, 100000);
            await accounts.InsertAsync(wallet);
        });
        await WithUnitOfWorkAsync(async () =>
        {
            var order = await orders.GetAsync(orderId);
            Assert.Equal(100000m, order.Held());
            Assert.Equal(95000m, order.Collected());
            Assert.Equal(delivered, order.GetProperty<DateTime?>("KdeDeliveredAt"));
            Assert.Equal("DELIVERED", order.Stage());
            Assert.Equal(95000m, (await accounts.GetAsync(walletId)).CoTheChuyen());
        });
    }

    [Fact]
    public async Task LedgerRejectsDuplicateDeliveryAcrossTransactions()
    {
        var office = Guid.NewGuid();
        var actor = Guid.NewGuid();
        var order = new DonHang(Guid.NewGuid(), "KDCOD1", "Test", "0912345678", "Hà Nội", 100000, cuaHangId: Guid.NewGuid());
        var entries = GetRequiredService<IRepository<ButToanVanChuyen, Guid>>();
        var batches = GetRequiredService<IRepository<PhienDoiSoat, Guid>>();
        var batch = new PhienDoiSoat(Guid.NewGuid(), office, new[] { order });
        ButToanVanChuyen Delivery() => new(Guid.NewGuid(), order, office, actor, "DELIVERED", "KDCOD1", cod: true);
        var entry = Delivery();
        await WithUnitOfWorkAsync(async () =>
        {
            var shop = new CuaHang(order.CuaHangId, "COD Test", "kd-cod", Guid.NewGuid(), "0912345678", "cod@example.test", "Hà Nội");
            await GetRequiredService<IRepository<CuaHang, Guid>>().InsertAsync(shop);
            await GetRequiredService<IRepository<DonHang, Guid>>().InsertAsync(order);
            await entries.InsertAsync(entry);
            await batches.InsertAsync(batch);
        });
        await WithUnitOfWorkAsync(async () =>
        {
            Assert.Equal(order.TongTien, (await entries.GetAsync(entry.Id)).NoShipper);
            Assert.Equal("CHO_XAC_NHAN", (await batches.GetAsync(batch.Id)).TrangThai);
        });
        var error = await Assert.ThrowsAnyAsync<Exception>(() => WithUnitOfWorkAsync(async () =>
        {
            await entries.InsertAsync(Delivery(), autoSave: true);
        }));
        Assert.Contains("UNIQUE constraint failed", error.GetBaseException().Message);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public async Task CodReceiptToApprovedPayoutAndShift(bool lostAtWarehouse, bool lostOnReturn)
    {
        var api = GetRequiredService<IDonHangAppService>();
        var principal = GetRequiredService<ICurrentPrincipalAccessor>();
        IDisposable Login(Guid user) => principal.Change(new ClaimsPrincipal(new ClaimsIdentity(
            new[] { new Claim(AbpClaimTypes.UserId, user.ToString()), new Claim(AbpClaimTypes.UserName, "KD") }, "test")));
        var lead = new NhanVienVanChuyen(Guid.NewGuid(), Guid.NewGuid(), "Lead", "lead@test.local", "KDExpress", NhanVienVanChuyen.RoleLead);
        var driver = new NhanVienVanChuyen(Guid.NewGuid(), Guid.NewGuid(), "Driver", "driver@test.local", "KDExpress", NhanVienVanChuyen.RoleShipper, lead.Id);
        var owner = Guid.NewGuid();
        var shop = new CuaHang(Guid.NewGuid(), "Shop COD", "shopcod", owner, "0912345678", "cod@test.local", "Hà Nội");
        var master = new DonHangTong(Guid.NewGuid(), "M1", "Buyer", "0912345678", "Hà Nội", 1030000, Guid.NewGuid().ToString());
        var order = new DonHang(Guid.NewGuid(), "KD1", "Buyer", "0912345678", "Hà Nội", 1030000,
            master.NguoiDungId, cuaHangId: shop.Id, donHangTongId: master.Id, phiVanChuyen: 30000);
        order.TienHang = 1000000;
        order.TienHoaHongSan = 50000;
        order.ThucNhanCuaShop = 950000;
        order.GanVanDon("KDExpress", "K1", null);
        order.ShipperId = driver.NguoiDungId;
        order.SetProperty("KdeOffice", lead.Id.ToString());
        order.SetProperty("KdeStage", "DELIVERED");
        order.SetProperty("KdeHeld", 1000000m);
        order.TrangThai = DonHang.TrangThaiHoanThanh;
        if (lostAtWarehouse)
        {
            order.TrangThai = DonHang.TrangThaiDangGiao;
            order.SetProperty("KdeStage", "WAREHOUSE");
            order.ShipperId = null;
        }
        var account = new ViCuaHang(Guid.NewGuid(), shop.Id);
        account.CongTienTamGiu(1000000);
        await WithUnitOfWorkAsync(async () =>
        {
            await GetRequiredService<IRepository<CuaHang, Guid>>().InsertAsync(shop);
            await GetRequiredService<IRepository<NhanVienVanChuyen, Guid>>().InsertManyAsync([lead, driver]);
            await GetRequiredService<IRepository<DonHangTong, Guid>>().InsertAsync(master);
            await GetRequiredService<IRepository<DonHang, Guid>>().InsertAsync(order);
            await GetRequiredService<IRepository<ViCuaHang, Guid>>().InsertAsync(account);
            await GetRequiredService<IRepository<ButToanVanChuyen, Guid>>().InsertAsync(
                new ButToanVanChuyen(Guid.NewGuid(), order, lead.Id, driver.NguoiDungId, lostAtWarehouse ? "IN" : "DELIVERED", "K1", cod: true));
        });
        if (lostAtWarehouse)
        {
            Task<int> Report(string action) => api.DieuPhoiAsync(new DieuPhoiDto
                { DonHangIds = [order.Id], ThaoTac = action, LyDo = "Kiểm kê thiếu kiện" });
            using (Login(lead.NguoiDungId))
            {
                await Assert.ThrowsAsync<Volo.Abp.UserFriendlyException>(() => Report("LOSS"));
                await Report("HOLD");
                await Report("LOSS");
                await Assert.ThrowsAsync<Volo.Abp.UserFriendlyException>(() => Report("LOSS"));
                var ledger = await api.GetSoVanChuyenAsync();
                Assert.Single(ledger, x => x.Loai == "LOSS_STOCK");
                Assert.Equal(1000000, ledger.Sum(x => x.TienShop));
                Assert.Equal(0, ledger.Sum(x => x.QuyCod + x.HoaHong + x.Cuoc));
            }
            await WithUnitOfWorkAsync(async () =>
            {
                var wallet = await GetRequiredService<IRepository<ViCuaHang, Guid>>().GetAsync(account.Id);
                Assert.Equal(1000000, wallet.CoTheChuyen());
                Assert.Equal(0, wallet.SoDuTamGiu);
                var saved = await GetRequiredService<IRepository<DonHang, Guid>>().GetAsync(order.Id);
                Assert.Equal("LOST", saved.Stage());
                Assert.Equal("ZERO", saved.GetProperty<string>("KdeRefund"));
            });
            return;
        }
        string receipt;
        using (Login(driver.NguoiDungId))
        {
            Assert.Equal(1, await api.NopTienCodAsync(new NopTienCodDto { DonHangIds = [order.Id] }));
            receipt = (await api.GetBienNhanCodAsync(order.Id)).Single().ChungTu;
        }
        Task<int> Act(string action, string? batch = null, decimal amount = 0, decimal before = 0) =>
            api.DieuPhoiAsync(new DieuPhoiDto { ThaoTac = action, Phien = batch, DonHangIds = [order.Id],
                PhieuCod = receipt, SoTien = amount, DaNhan = before });
        string code;
        using (Login(lead.NguoiDungId))
        {
            Assert.Equal(1, await Act("RECEIVE", amount: 1000000));
            Assert.Equal(0, await Act("RECEIVE", amount: 1000000));
            await Assert.ThrowsAsync<Volo.Abp.UserFriendlyException>(() => Act("DRAFT"));
            Assert.Equal(1, await Act("RECEIVE", amount: 30000, before: 1000000));
            await Act("CARRIER_CLEAR");
            await Assert.ThrowsAsync<Volo.Abp.UserFriendlyException>(() => Act("CARRIER_CLEAR"));
            await Assert.ThrowsAsync<Volo.Abp.UserFriendlyException>(() => Act("DRAFT"));
        }
        using (Login(owner))
        {
            await Act("DRAFT");
            code = (await api.GetMyStoreOrdersAsync(new GetDonHangListFilterDto())).Items.Single().PhienDoiSoat!;
        }
        var staffId = Guid.NewGuid();
        await WithUnitOfWorkAsync(async () =>
        {
            await GetRequiredService<IRepository<NhanVienCuaHang, Guid>>().InsertAsync(
                new NhanVienCuaHang(Guid.NewGuid(), shop.Id, staffId, "Staff", "staff@test.local"));
        });
        using (Login(staffId))
        {
            await Assert.ThrowsAsync<Volo.Abp.UserFriendlyException>(() => api.GetBangKeAsync(code));
            await Assert.ThrowsAsync<Volo.Abp.UserFriendlyException>(() => api.GetSoDoiSoatShopAsync());
            var staffOrder = (await api.GetMyStoreOrdersAsync(new GetDonHangListFilterDto())).Items.Single();
            Assert.Null(staffOrder.PhienDoiSoat);
            Assert.False(staffOrder.DuocXemTaiChinhShop);
            Assert.Equal(0, staffOrder.ThucNhanCuaShop);
            Assert.DoesNotContain(await api.GetNhatKyDonHangAsync(order.Id), x => x.HanhDong == "DRAFT");
            await Assert.ThrowsAsync<Volo.Abp.UserFriendlyException>(() => api.GetExcelBangKeAsync(code));
            await Assert.ThrowsAsync<Volo.Abp.UserFriendlyException>(() => Act("APPROVE", code));
        }
        using (Login(owner))
        {
            Assert.Empty(await api.GetSoDoiSoatShopAsync());
            await Act("APPROVE", code);
            using var file = await api.GetExcelBangKeAsync(code);
            using var zip = new System.IO.Compression.ZipArchive(file.GetStream());
            using var sheet = zip.GetEntry("xl/worksheets/sheet1.xml")!.Open();
            var xml = System.Xml.Linq.XDocument.Load(sheet);
            var cells = xml.Descendants().Where(x => x.Name.LocalName == "v").ToArray();
            Assert.Equal(7, cells.Length);
            Assert.Equal(950000m, (decimal)cells[1]);
        }
        using (Login(lead.NguoiDungId))
        {
            await Assert.ThrowsAsync<Volo.Abp.UserFriendlyException>(() => api.GetBangKeAsync(code));
            await Assert.ThrowsAsync<Volo.Abp.UserFriendlyException>(() => Act("PAY", code));
            var paid = (await api.GetSoVanChuyenAsync()).Single(x => x.Loai == "CARRIER_CLEAR");
            Assert.Equal(1000000m, paid.ChuyenSan);
            Assert.Equal(0, paid.TienShop);
            Assert.Equal(0, paid.HoaHong);
            Assert.Equal(shop.Id, paid.CuaHangId);
            Assert.Equal(shop.Ten, paid.TenShop);
            var summary = await GetRequiredService<IViCuaHangAppService>().GetAdminFinancialSummaryAsync();
            Assert.Equal(50000m, summary.TongHoaHongSan);
            Assert.Equal(0m, summary.HoaHongChoDoiSoat);
        }
        using (Login(owner))
        {
            var paid = Assert.Single(await api.GetSoDoiSoatShopAsync());
            Assert.Equal(950000m, paid.TienShop);
            Assert.Equal(code, paid.ChungTu);
            Assert.Null(paid.ShipperId);
            Assert.Equal(0m, paid.QuyCod);
        }
        await WithUnitOfWorkAsync(async () =>
        {
            var wallet = await GetRequiredService<IRepository<ViCuaHang, Guid>>().GetAsync(account.Id);
            Assert.Equal(950000m, wallet.CoTheChuyen());
        });
    
        var dispatch = GetRequiredService<INhanVienVanChuyenAppService>();
        var assign = new GanShipperDonHangDto { DonHangId = order.Id, ShipperNhanVienId = driver.Id };
        using (Login(Guid.Parse(master.NguoiDungId!)))
        {
            var publicOrder = await api.GetAsync(order.Id);
            Assert.Null(publicOrder.PhieuCod);
            Assert.Null(publicOrder.PhienDoiSoat);
            Assert.Equal(0, publicOrder.CodDaNhan);
            Assert.Equal(0, publicOrder.ThucNhanCuaShop);
            await api.YeuCauTraHangAsync(order.Id, new YeuCauTraHangDto { LyDoTraHang = "Hàng bị lỗi" });
        }
        using (Login(owner))
        {
            var approval = await api.XuLyTraHangAsync(order.Id, new XuLyTraHangDto { DongY = true });
            Assert.True(approval.DangThuHoi);
            Assert.Equal("REVERSE_READY", approval.ChangVanChuyen);
            await Assert.ThrowsAsync<Volo.Abp.UserFriendlyException>(() =>
                api.XuLyTraHangAsync(order.Id, new XuLyTraHangDto { DongY = true, BanLai = true }));
        }
        using (Login(lead.NguoiDungId)) await dispatch.GanShipperChoDonAsync(assign);
        using (Login(driver.NguoiDungId)) { await Act("REVERSE_PICK"); await Act("HAND_IN"); }
        using (Login(lead.NguoiDungId))
        {
            await Act("RETURN_IN");
            await dispatch.GanShipperChoDonAsync(assign);
            await Act("DISPATCH_RETURN");
        }
        using (Login(driver.NguoiDungId))
        {
            await Act("RETURN_OUT");
            if (!lostOnReturn) await Act("RETURN_HANDOFF");
        }
        if (lostOnReturn)
        {
            using var current = Login(lead.NguoiDungId);
            foreach (var action in new[] { "HOLD", "LOSS" })
                await api.DieuPhoiAsync(new DieuPhoiDto { DonHangIds = [order.Id], ThaoTac = action, LyDo = "Mất trên đường trả" });
            var entries = await api.GetSoVanChuyenAsync();
            Assert.Single(entries, x => x.Loai == "LOSS");
            Assert.Single(entries, x => x.Loai == "REFUND");
            Assert.Equal(0, entries.Sum(x => x.HoaHong + x.Cuoc));
        }
        else using (Login(owner))
        {
            var result = await api.XuLyTraHangAsync(order.Id, new XuLyTraHangDto { DongY = true, BanLai = false });
            Assert.Equal("CASH_PENDING", result.TrangThaiHoanTien);
        }
        using (Login(lead.NguoiDungId))
        {
            await Act("REFUND_CONFIRM");
            await Assert.ThrowsAsync<Volo.Abp.UserFriendlyException>(() => Act("REFUND_CONFIRM"));
            var rows = await api.GetSoVanChuyenAsync();
            Assert.Equal(lostOnReturn ? 1000000 : 0, rows.Sum(x => x.TienShop + x.HoaHong + x.Cuoc));
            Assert.Equal(0, rows.Sum(x => x.QuyCod));
            Assert.Single(rows, x => x.Loai == "CASH_PAID");
        }
        await WithUnitOfWorkAsync(async () =>
        {
            var wallet = await GetRequiredService<IRepository<ViCuaHang, Guid>>().GetAsync(account.Id);
            Assert.Equal(lostOnReturn ? 1000000m : 0m, wallet.CoTheChuyen());
        });
    }

    [Theory]
    [InlineData("KDpay")]
    [InlineData("COD")]
    [InlineData("ChuyenKhoan")]
    public async Task CheckoutThreeShopsKeepsQuoteAndChargesOnce(string method)
    {
        var buyer = Guid.NewGuid();
        using var session = GetRequiredService<ICurrentPrincipalAccessor>().Change(new ClaimsPrincipal(
            new ClaimsIdentity([new Claim(AbpClaimTypes.UserId, buyer.ToString()),
                new Claim(AbpClaimTypes.UserName, "Buyer")], "test")));
        var api = GetRequiredService<IDonHangAppService>();
        var initialBalance = method == "ChuyenKhoan" ? 0m : 500000m;
        var wallet = new ViKDpays.ViKDpay(Guid.NewGuid(), buyer, "KD123456789") { SoDuKhaDung = initialBalance, DaKichHoat = method != "ChuyenKhoan" };
        var wallets = GetRequiredService<IRepository<ViKDpays.ViKDpay, Guid>>();
        var input = new CreateDonHangDto { TenKhachHang = "Buyer", DiaChi = "12 Test, Q1, HCM",
            SoDienThoai = "0900000000", PhuongThucThanhToan = method, PhienBanCuoc = 1, TongDuKien = 365000 };
        await WithUnitOfWorkAsync(async () =>
        {
            await wallets.InsertAsync(wallet);
            var office = new NhanVienVanChuyen(Guid.NewGuid(), Guid.NewGuid(), "Lead", "office@test.local", "KDExpress", NhanVienVanChuyen.RoleLead);
            await GetRequiredService<IRepository<NhanVienVanChuyen, Guid>>().InsertAsync(office);
            foreach (var address in new[] { "Q1, HCM", "Q2, HCM", "Ba Đình, Hà Nội" })
            {
                var name = "shop" + input.ChiTiet.Count;
                var store = new CuaHang(Guid.NewGuid(), name, name, Guid.NewGuid(), "0900000000",
                    name + "@test.local", address, trangThai: "HoatDong");
                await GetRequiredService<IRepository<CuaHang, Guid>>().InsertAsync(store);
                var item = new SanPhams.SanPham(Guid.NewGuid(), name, name, 100000, 2, "Test", cuaHangId: store.Id);
                BangCuoc.Package(item, 1000, 10, 10, 10);
                await GetRequiredService<IRepository<SanPhams.SanPham, Guid>>().InsertAsync(item);
                input.ChiTiet.Add(new CreateChiTietDonHangDto { SanPhamId = item.Id, SoLuong = 1 });
            }
        });
        input.PhienBanCuoc = 999;
        await Assert.ThrowsAsync<Volo.Abp.UserFriendlyException>(() => api.TaoDonHangTongAsync(input));
        input.PhienBanCuoc = 1;
        var result = await api.TaoDonHangTongAsync(input);
        Assert.Equal(365000, result.TongTien);
        Assert.Equal(new decimal[] { 15000, 20000, 30000 }, result.DonHangCons.Select(x => x.PhiVanChuyen).OrderBy(x => x));
        Assert.Equal(result.TongTien, result.DonHangCons.Sum(x => x.TongTien));
        await WithUnitOfWorkAsync(async () =>
        {
            Assert.Equal(method == "KDpay" ? 135000m : initialBalance, (await wallets.GetAsync(wallet.Id)).SoDuKhaDung);
            var items = await GetRequiredService<IRepository<SanPhams.SanPham, Guid>>().GetListAsync();
            foreach (var line in input.ChiTiet)
                Assert.Equal(1, items.Single(x => x.Id == line.SanPhamId).SoLuongTon);
        });
        if (method == "ChuyenKhoan")
        {
            await api.XacNhanThanhToanVietQrAsync(result.Id);
            await Assert.ThrowsAsync<Volo.Abp.UserFriendlyException>(() => api.XacNhanThanhToanVietQrAsync(result.Id));
        }
        Assert.True(await api.HuyDonHangTongAsync(result.Id));
        await Assert.ThrowsAsync<Volo.Abp.UserFriendlyException>(() => api.HuyDonHangTongAsync(result.Id));
        await WithUnitOfWorkAsync(async () =>
        {
            Assert.Equal(initialBalance, (await wallets.GetAsync(wallet.Id)).SoDuKhaDung);
            var products = GetRequiredService<IRepository<SanPhams.SanPham, Guid>>();
            foreach (var line in input.ChiTiet)
                Assert.Equal(2, (await products.GetAsync(line.SanPhamId)).SoLuongTon);
            foreach (var parcel in result.DonHangCons)
            {
                var child = await GetRequiredService<IRepository<DonHang, Guid>>().GetAsync(parcel.Id);
                Assert.Equal(method switch { "KDpay" => "WALLET_PAID", "ChuyenKhoan" => "CANCEL_BANK_PENDING", _ => null },
                    child.GetProperty<string>("KdeRefund"));
            }
        });
        if (method == "ChuyenKhoan")
        {
            var parcel = result.DonHangCons.First();
            var confirm = new DieuPhoiDto { DonHangIds = [parcel.Id], ThaoTac = "CANCEL_REFUND", SoTien = parcel.TongTien };
            await Assert.ThrowsAsync<Volo.Abp.UserFriendlyException>(() => api.DieuPhoiAsync(confirm));
            using var admin = GetRequiredService<ICurrentPrincipalAccessor>().Change(new ClaimsPrincipal(
                new ClaimsIdentity([new Claim(AbpClaimTypes.UserId, Guid.NewGuid().ToString()),
                    new Claim(AbpClaimTypes.Role, "admin")], "test", AbpClaimTypes.UserName, AbpClaimTypes.Role)));
            Assert.Equal(1, await api.DieuPhoiAsync(confirm));
            await Assert.ThrowsAsync<Volo.Abp.UserFriendlyException>(() => api.DieuPhoiAsync(confirm));
        }
    }

    [Fact]
    public async Task StaleReceiptCannotOverwritePaymentAndFailedPostingRollsBack()
    {
        var shopId = Guid.NewGuid();
        var orderId = Guid.NewGuid();
        var walletId = Guid.NewGuid();
        var orders = GetRequiredService<IRepository<DonHang, Guid>>();
        var accounts = GetRequiredService<IRepository<ViCuaHang, Guid>>();
        var ledger = GetRequiredService<IRepository<ButToanVanChuyen, Guid>>();
        var db = GetRequiredService<Volo.Abp.EntityFrameworkCore.IDbContextProvider<testtttt88DbContext>>();
        var office = Guid.NewGuid();
        var actor = Guid.NewGuid();
        await WithUnitOfWorkAsync(async () =>
        {
            await GetRequiredService<IRepository<CuaHang, Guid>>().InsertAsync(new CuaHang(shopId,
                "Test", "test-conflict", Guid.NewGuid(), "0900000000", "conflict@test.local", "Test"));
            var order = new DonHang(orderId, "KDRACE", "Test", "0900000000", "Test", 100000, cuaHangId: shopId);
            order.SetProperty("KdeReceipt", "P1");
            await orders.InsertAsync(order);
            var account = new ViCuaHang(walletId, shopId);
            account.CongTienTamGiu(100000);
            await accounts.InsertAsync(account);
        });
        DonHang? stale = null;
        await WithUnitOfWorkAsync(async () => { stale = await orders.GetAsync(orderId); });
        await WithUnitOfWorkAsync(async () =>
        {
            var order = await orders.GetAsync(orderId);
            order.SetProperty("KdeReceived", 60000m);
            await orders.UpdateAsync(order);
            await ledger.InsertAsync(new ButToanVanChuyen(Guid.NewGuid(), order, office, actor, "RECEIVE", "P1", 60000));
        });
        await Assert.ThrowsAsync<AbpDbConcurrencyException>(() => WithUnitOfWorkAsync(async () =>
        {
            stale!.SetProperty("KdeReceived", 80000m);
            await orders.UpdateAsync(stale!, autoSave: true);
        }));
        var error = await Assert.ThrowsAnyAsync<Exception>(() => WithUnitOfWorkAsync(async () =>
        {
            var context = await db.GetDbContextAsync();
            await using var transaction = await context.Database.BeginTransactionAsync();
            var account = await accounts.GetAsync(walletId);
            account.QuyetToanDonHang(95000, 100000);
            await accounts.UpdateAsync(account, autoSave: true);
            var order = await orders.GetAsync(orderId);
            await ledger.InsertAsync(new ButToanVanChuyen(Guid.NewGuid(), order, office, actor, "RECEIVE", "P1", 60000), autoSave: true);
            await transaction.CommitAsync();
        }));
        Assert.Contains("UNIQUE constraint failed", error.GetBaseException().Message);
        await WithUnitOfWorkAsync(async () =>
        {
            var account = await accounts.GetAsync(walletId);
            Assert.Equal(100000m, account.SoDuTamGiu);
            Assert.Equal(0m, account.SoDuKhaDung);
            Assert.Equal(60000m, (await orders.GetAsync(orderId)).Collected());
            Assert.Single(await ledger.GetListAsync(x => x.DonHangId == orderId));
        });
    }

    [Fact]
    public async Task PickupProofIsPrivateToAssignedCarrierOfficeAndOwner()
    {
        var principal = GetRequiredService<ICurrentPrincipalAccessor>();
        IDisposable Login(Guid user) => principal.Change(new ClaimsPrincipal(new ClaimsIdentity(
            new[] { new Claim(AbpClaimTypes.UserId, user.ToString()), new Claim(AbpClaimTypes.UserName, "KD") }, "test")));
        var owner = Guid.NewGuid();
        var lead = new NhanVienVanChuyen(Guid.NewGuid(), Guid.NewGuid(), "Lead", "office@test.local", "KDExpress", NhanVienVanChuyen.RoleLead);
        var pickup = new NhanVienVanChuyen(Guid.NewGuid(), Guid.NewGuid(), "COD", "pickup@test.local", "KDExpress", NhanVienVanChuyen.RoleShipper, lead.Id);
        var shop = new CuaHang(Guid.NewGuid(), "Store", "store", owner, "0900000000", "shop@test.local", "HCM");
        var orderId = Guid.NewGuid();
        const string png = "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mNk+A8AAQUBAScY42YAAAAASUVORK5CYII=";
        var api = GetRequiredService<IDonHangAppService>();
        await WithUnitOfWorkAsync(async () =>
        {
            var carriers = GetRequiredService<IRepository<NhanVienVanChuyen, Guid>>();
            await carriers.InsertAsync(lead);
            await carriers.InsertAsync(pickup);
            await GetRequiredService<IRepository<CuaHang, Guid>>().InsertAsync(shop);
            var master = new DonHangTong(Guid.NewGuid(), "PROOFT", "Test", "0900000000", "HCM", 100000);
            await GetRequiredService<IRepository<DonHangTong, Guid>>().InsertAsync(master);
            var order = new DonHang(orderId, "PROOF1", "Test", "0900000000", "HCM", 100000, cuaHangId: shop.Id, donHangTongId: master.Id);
            order.GanVanDon("KDExpress", "KDEPROOF", null);
            order.SetProperty("KdeOffice", lead.Id.ToString());
            order.ShipperId = pickup.NguoiDungId;
            await GetRequiredService<IRepository<DonHang, Guid>>().InsertAsync(order);
        });
        using (Login(pickup.NguoiDungId))
        {
            var result = await api.QuetLayHangAsync(new QuetLayHangDto { MaVanDon = "KDEPROOF", AnhLay = "data:image/png;base64," + png });
            Assert.True(result.CoAnhLay);
        }
        using (Login(Guid.NewGuid()))
            await Assert.ThrowsAsync<Volo.Abp.UserFriendlyException>(() => api.GetAnhKienAsync(orderId, true));
        foreach (var id in new[] { lead.NguoiDungId, owner, pickup.NguoiDungId })
        {
            using var login = Login(id);
            using var image = await api.GetAnhKienAsync(orderId, true);
            using var buffer = new System.IO.MemoryStream();
            await image.GetStream().CopyToAsync(buffer);
            Assert.Equal(png, Convert.ToBase64String(buffer.ToArray()));
        }
    }
}
