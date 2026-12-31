using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Shouldly;
using testtttt88.DonHangs;
using testtttt88.SanPhams;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Modularity;
using Xunit;

namespace testtttt88.DonHangs;

public abstract class DonHangManagerTests<TStartupModule> : testtttt88DomainTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{
    private readonly DonHangManager _donHangManager;
    private readonly SanPhamManager _sanPhamManager;
    private readonly IRepository<SanPham, Guid> _sanPhamRepository;

    protected DonHangManagerTests()
    {
        _donHangManager = GetRequiredService<DonHangManager>();
        _sanPhamManager = GetRequiredService<SanPhamManager>();
        _sanPhamRepository = GetRequiredService<IRepository<SanPham, Guid>>();
    }

    [Fact]
    public Task Should_Deduct_Inventory_When_Order_Created() => WithUnitOfWorkAsync(async () =>
    {
        var shopId = Guid.NewGuid();
        await GetRequiredService<IRepository<CuaHangs.CuaHang, Guid>>().InsertAsync(
            new CuaHangs.CuaHang(shopId, "Shop test", "test-" + shopId.ToString("N"), Guid.NewGuid(),
                "0912345678", "shop@example.test", "Hà Nội"));
        var product = await _sanPhamManager.CreateAsync(
            "SP_ORDER_TEST_01",
            "iPhone Test",
            20000000m,
            10,
            "Điện thoại"
        , cuaHangId: shopId);
        await GetRequiredService<Volo.Abp.Uow.IUnitOfWorkManager>().Current!.SaveChangesAsync();

        var order = await _donHangManager.CreateOrderAsync(
            "Nguyễn Văn A",
            "0912345678",
            "Hà Nội",
            new List<(Guid, int)> { (product.Id, 3) }
        );

        order.ShouldNotBeNull();
        order.CuaHangId.ShouldBe(shopId);
        order.TongTien.ShouldBe(60000000m);

        var updatedProduct = await _sanPhamRepository.GetAsync(product.Id);
        updatedProduct.SoLuongTon.ShouldBe(7);
    });

    [Fact]
    public Task Should_Throw_When_Insufficient_Stock() => WithUnitOfWorkAsync(async () =>
    {
        var shopId = Guid.NewGuid();
        await GetRequiredService<IRepository<CuaHangs.CuaHang, Guid>>().InsertAsync(
            new CuaHangs.CuaHang(shopId, "Shop test", "test-" + shopId.ToString("N"), Guid.NewGuid(),
                "0912345678", "shop@example.test", "Hà Nội"));
        var product = await _sanPhamManager.CreateAsync(
            "SP_ORDER_TEST_02",
            "Laptop Test",
            15000000m,
            2,
            "Laptop"
        , cuaHangId: shopId);
        await GetRequiredService<Volo.Abp.Uow.IUnitOfWorkManager>().Current!.SaveChangesAsync();

        var exception = await Assert.ThrowsAsync<BusinessException>(async () =>
        {
            await _donHangManager.CreateOrderAsync(
                "Trần Thị B",
                "0987654321",
                "Hồ Chí Minh",
                new List<(Guid, int)> { (product.Id, 5) }
            );
        });

        exception.Code.ShouldBe(testtttt88DomainErrorCodes.KhongDuSoLuongTon);
    });

    [Fact]
    public Task Should_Restore_Stock_When_Order_Cancelled() => WithUnitOfWorkAsync(async () =>
    {
        var shopId = Guid.NewGuid();
        await GetRequiredService<IRepository<CuaHangs.CuaHang, Guid>>().InsertAsync(
            new CuaHangs.CuaHang(shopId, "Shop test", "test-" + shopId.ToString("N"), Guid.NewGuid(),
                "0912345678", "shop@example.test", "Hà Nội"));
        var product = await _sanPhamManager.CreateAsync(
            "SP_ORDER_TEST_03",
            "Bàn phím Test",
            1000000m,
            10,
            "Phụ kiện"
        , cuaHangId: shopId);
        await GetRequiredService<Volo.Abp.Uow.IUnitOfWorkManager>().Current!.SaveChangesAsync();

        var order = await _donHangManager.CreateOrderAsync(
            "Lê Văn C",
            "0933333333",
            "Đà Nẵng",
            new List<(Guid, int)> { (product.Id, 4) }
        );

        await GetRequiredService<Volo.Abp.Uow.IUnitOfWorkManager>().Current!.SaveChangesAsync();
        var updatedOrder = await _donHangManager.ChangeStatusAsync(order.Id, DonHang.TrangThaiDaHuy);
        updatedOrder.TrangThai.ShouldBe(DonHang.TrangThaiDaHuy);

        var restoredProduct = await _sanPhamRepository.GetAsync(product.Id);
        restoredProduct.SoLuongTon.ShouldBe(10);
    });

    [Fact]
    public void Should_Block_Return_Loop_Back_To_HoanThanh_And_Direct_Skip()
    {
        var order = new DonHang(
            Guid.NewGuid(),
            "DH_TEST_BE1",
            "Khách Test",
            "0900000000",
            "Hà Nội",
            1000000m
        );

        // BE-10: Không cho nhảy cóc từ cho_xu_ly -> hoan_thanh
        Assert.Throws<BusinessException>(() => order.ChuyenTrangThai(DonHang.TrangThaiHoanThanh));

        // Luồng hợp lệ: cho_xu_ly -> dang_giao -> hoan_thanh
        order.ChuyenTrangThai(DonHang.TrangThaiDangGiao);
        order.ChuyenTrangThai(DonHang.TrangThaiHoanThanh);
        order.DanhDauDaQuyetToan();
        order.DaQuyetToan.ShouldBeTrue();

        // BE-1: Sau khi yêu cầu trả hàng hoặc từ chối trả hàng, không thể quay lại hoan_thanh
        order.GuiYeuCauTraHang("Lỗi", null, null);
        Assert.Throws<BusinessException>(() => order.ChuyenTrangThai(DonHang.TrangThaiHoanThanh));

        order.XuLyTraHang(false, "Từ chối");
        order.TrangThai.ShouldBe(DonHang.TrangThaiTuChoiTraHang);
        Assert.Throws<BusinessException>(() => order.ChuyenTrangThai(DonHang.TrangThaiHoanThanh));
    }
}

