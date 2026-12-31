using System;
using System.Threading.Tasks;
using Shouldly;
using testtttt88.SanPhams;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Modularity;
using Xunit;

namespace testtttt88.SanPhams;

public abstract class SanPhamManagerTests<TStartupModule> : testtttt88DomainTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{
    private readonly SanPhamManager _sanPhamManager;
    private readonly IRepository<SanPham, Guid> _sanPhamRepository;

    protected SanPhamManagerTests()
    {
        _sanPhamManager = GetRequiredService<SanPhamManager>();
        _sanPhamRepository = GetRequiredService<IRepository<SanPham, Guid>>();
    }

    [Fact]
    public Task Should_Create_Product_When_Valid() => WithUnitOfWorkAsync(async () =>
    {
        var shopId = Guid.NewGuid();
        await GetRequiredService<IRepository<CuaHangs.CuaHang, Guid>>().InsertAsync(
            new CuaHangs.CuaHang(shopId, "Shop test", "test-" + shopId.ToString("N"), Guid.NewGuid(),
                "0912345678", "shop@example.test", "Hà Nội"));
        var product = await _sanPhamManager.CreateAsync(
            "TEST_SP_01",
            "Sản phẩm Test 01",
            100000m,
            20,
            "Điện thoại"
        , cuaHangId: shopId);
        await GetRequiredService<Volo.Abp.Uow.IUnitOfWorkManager>().Current!.SaveChangesAsync();

        product.ShouldNotBeNull();
        product.MaSp.ShouldBe("TEST_SP_01");
        product.SoLuongTon.ShouldBe(20);
    });

    [Fact]
    public Task Should_Throw_When_Duplicate_Code() => WithUnitOfWorkAsync(async () =>
    {
        var shopId = Guid.NewGuid();
        await GetRequiredService<IRepository<CuaHangs.CuaHang, Guid>>().InsertAsync(
            new CuaHangs.CuaHang(shopId, "Shop test", "test-" + shopId.ToString("N"), Guid.NewGuid(),
                "0912345678", "shop@example.test", "Hà Nội"));
        await _sanPhamManager.CreateAsync("DUPLICATE_CODE", "SP 1", 50000m, 10, "Điện thoại", cuaHangId: shopId);
        await GetRequiredService<Volo.Abp.Uow.IUnitOfWorkManager>().Current!.SaveChangesAsync();

        var exception = await Assert.ThrowsAsync<UserFriendlyException>(async () =>
        {
            await _sanPhamManager.CreateAsync("DUPLICATE_CODE", "SP 2", 60000m, 15, "Laptop", cuaHangId: shopId);
        await GetRequiredService<Volo.Abp.Uow.IUnitOfWorkManager>().Current!.SaveChangesAsync();
        });

        exception.Code.ShouldBe(testtttt88DomainErrorCodes.SanPhamDaTonTai);
    });
}

