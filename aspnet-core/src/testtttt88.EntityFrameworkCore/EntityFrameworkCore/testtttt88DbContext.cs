using Microsoft.EntityFrameworkCore;
using Volo.Abp.AuditLogging.EntityFrameworkCore;
using Volo.Abp.BackgroundJobs.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.FeatureManagement.EntityFrameworkCore;
using Volo.Abp.Identity;
using Volo.Abp.Identity.EntityFrameworkCore;
using Volo.Abp.OpenIddict.EntityFrameworkCore;
using Volo.Abp.PermissionManagement.EntityFrameworkCore;
using Volo.Abp.SettingManagement.EntityFrameworkCore;
using Volo.Abp.TenantManagement;
using Volo.Abp.TenantManagement.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.Modeling;
using testtttt88.CuaHangs;
using testtttt88.DanhGias;
using testtttt88.DanhMucs;
using testtttt88.DonHangs;
using testtttt88.SanPhams;
using testtttt88.ThongBaos;
using testtttt88.ViCuaHangs;
using testtttt88.ViKDpays;
using testtttt88.Vouchers;

namespace testtttt88.EntityFrameworkCore;

[ReplaceDbContext(typeof(IIdentityDbContext))]
[ReplaceDbContext(typeof(ITenantManagementDbContext))]
[ConnectionStringName("Default")]
public class testtttt88DbContext :
    AbpDbContext<testtttt88DbContext>,
    IIdentityDbContext,
    ITenantManagementDbContext
{
    /* Add DbSet properties for your Aggregate Roots / Entities here. */

    #region Entities from the modules

    /* Notice: We only implemented IIdentityDbContext and ITenantManagementDbContext
     * and replaced them for this DbContext. This allows you to perform JOIN
     * queries for the entities of these modules over the repositories easily. You
     * typically don't need that for other modules. But, if you need, you can
     * implement the DbContext interface of the needed module and use ReplaceDbContext
     * attribute just like IIdentityDbContext and ITenantManagementDbContext.
     *
     * More info: Replacing a DbContext of a module ensures that the related module
     * uses this DbContext on runtime. Otherwise, it will use its own DbContext class.
     */

    //Identity
    public DbSet<IdentityUser> Users { get; set; }
    public DbSet<IdentityRole> Roles { get; set; }
    public DbSet<IdentityClaimType> ClaimTypes { get; set; }
    public DbSet<OrganizationUnit> OrganizationUnits { get; set; }
    public DbSet<IdentitySecurityLog> SecurityLogs { get; set; }
    public DbSet<IdentityLinkUser> LinkUsers { get; set; }
    public DbSet<IdentityUserDelegation> UserDelegations { get; set; }
    public DbSet<IdentitySession> Sessions { get; set; }
    // Tenant Management
    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<TenantConnectionString> TenantConnectionStrings { get; set; }

    #endregion

    // Shop & Multi-vendor Entities
    public DbSet<DanhMuc> DanhMucs { get; set; }
    public DbSet<CuaHang> CuaHangs { get; set; }
    public DbSet<NhanVienCuaHang> NhanVienCuaHangs { get; set; }
    public DbSet<NhatKyHoatDongShop> NhatKyHoatDongShops { get; set; }
    public DbSet<SanPham> SanPhams { get; set; }
    public DbSet<DonHangTong> DonHangTongs { get; set; }
    public DbSet<DonHang> DonHangs { get; set; }
    public DbSet<ButToanVanChuyen> ButToanVanChuyen { get; set; }
    public DbSet<CaBuuCuc> CaBuuCuc { get; set; }
    public DbSet<PhienDoiSoat> PhienDoiSoat { get; set; }
    public DbSet<NhanVienVanChuyen> NhanVienVanChuyens { get; set; }
    public DbSet<ChiTietDonHang> ChiTietDonHangs { get; set; }
    public DbSet<ViCuaHang> ViCuaHangs { get; set; }
    public DbSet<GiaoDichVi> GiaoDichVis { get; set; }
    public DbSet<ViKDpay> ViKDpays { get; set; }
    public DbSet<GiaoDichKDpay> GiaoDichKDpays { get; set; }
    public DbSet<YeuCauRutTien> YeuCauRutTiens { get; set; }
    public DbSet<DanhGiaSanPham> DanhGiaSanPhams { get; set; }
    public DbSet<ThongBao> ThongBaos { get; set; }
    public DbSet<Voucher> Vouchers { get; set; }

    public testtttt88DbContext(DbContextOptions<testtttt88DbContext> options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        /* Include modules to your migration db context */

        builder.ConfigurePermissionManagement();
        builder.ConfigureSettingManagement();
        builder.ConfigureBackgroundJobs();
        builder.ConfigureAuditLogging();
        builder.ConfigureIdentity();
        builder.ConfigureOpenIddict();
        builder.ConfigureFeatureManagement();
        builder.ConfigureTenantManagement();

        /* Configure your own tables/entities inside here */

        builder.Entity<DanhMuc>(b =>
        {
            b.ToTable(testtttt88Consts.DbTablePrefix + "DanhMucs", testtttt88Consts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.Ten).IsRequired().HasMaxLength(256);
            b.Property(x => x.Slug).IsRequired().HasMaxLength(256);
            b.Property(x => x.Icon).HasMaxLength(128);
            b.Property(x => x.MoTa).HasMaxLength(1024);

            b.HasIndex(x => x.Slug).IsUnique().HasFilter("[IsDeleted] = 0");
            b.HasIndex(x => x.ParentId);
            b.HasIndex(x => x.TrangThai);
        });

        builder.Entity<CuaHang>(b =>
        {
            b.ToTable(testtttt88Consts.DbTablePrefix + "CuaHangs", testtttt88Consts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.Ten).IsRequired().HasMaxLength(256);
            b.Property(x => x.Slug).IsRequired().HasMaxLength(256);
            b.Property(x => x.SoDienThoai).IsRequired().HasMaxLength(32);
            b.Property(x => x.Email).IsRequired().HasMaxLength(128);
            b.Property(x => x.DiaChi).IsRequired().HasMaxLength(512);
            b.Property(x => x.Logo).HasMaxLength(1024);
            b.Property(x => x.Banner).HasMaxLength(1024);
            b.Property(x => x.MoTa).HasMaxLength(2048);
            b.Property(x => x.TrangThai).IsRequired().HasMaxLength(64);
            b.Property(x => x.PhanTramHoaHong).HasPrecision(5, 2);
            b.Property(x => x.SoTaiKhoanNganHang).HasMaxLength(64);
            b.Property(x => x.TenNganHang).HasMaxLength(128);
            b.Property(x => x.TenChuTaiKhoan).HasMaxLength(128);

            b.HasIndex(x => x.Slug).IsUnique().HasFilter("[IsDeleted] = 0");
            b.HasIndex(x => x.ChuSoHuuId);
            b.HasIndex(x => x.TrangThai);
        });

        builder.Entity<NhanVienCuaHang>(b =>
        {
            b.ToTable(testtttt88Consts.DbTablePrefix + "NhanVienCuaHangs", testtttt88Consts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.HoTen).IsRequired().HasMaxLength(128);
            b.Property(x => x.Email).IsRequired().HasMaxLength(128);
            b.Property(x => x.VaiTro).IsRequired().HasMaxLength(32);

            b.HasOne<CuaHang>().WithMany().HasForeignKey(x => x.CuaHangId).OnDelete(DeleteBehavior.Cascade);
            b.HasIndex(x => x.CuaHangId);
            b.HasIndex(x => x.NguoiDungId);
            b.HasIndex(x => new { x.CuaHangId, x.NguoiDungId }).IsUnique().HasFilter("[IsDeleted] = 0");
        });

        builder.Entity<SanPham>(b =>
        {
            b.ToTable(testtttt88Consts.DbTablePrefix + "SanPhams", testtttt88Consts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.MaSp).IsRequired().HasMaxLength(32);
            b.Property(x => x.Ten).IsRequired().HasMaxLength(256);
            b.Property(x => x.Gia).HasPrecision(18, 2);
            b.Property(x => x.DanhMuc).IsRequired().HasMaxLength(128);
            b.Property(x => x.DanhMucId);
            b.Property(x => x.HinhAnh).HasMaxLength(1024);
            b.Property(x => x.MoTa).HasMaxLength(2048);

            // Ràng buộc Khóa Ngoại (Foreign Keys)
            b.HasOne<CuaHang>().WithMany().HasForeignKey(x => x.CuaHangId).OnDelete(DeleteBehavior.Restrict);
            b.HasOne<DanhMuc>().WithMany().HasForeignKey(x => x.DanhMucId).IsRequired(false).OnDelete(DeleteBehavior.SetNull);

            // BE #17: Unique index có lọc soft delete
            b.HasIndex(x => x.MaSp).IsUnique().HasFilter("[IsDeleted] = 0");
            b.HasIndex(x => x.CuaHangId);
            b.HasIndex(x => x.DanhMucId);
        });

        builder.Entity<DonHangTong>(b =>
        {
            b.ToTable(testtttt88Consts.DbTablePrefix + "DonHangTongs", testtttt88Consts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.MaDonTong).IsRequired().HasMaxLength(32);
            b.Property(x => x.TenKhachHang).IsRequired().HasMaxLength(128);
            b.Property(x => x.SoDienThoai).IsRequired().HasMaxLength(32);
            b.Property(x => x.DiaChi).IsRequired().HasMaxLength(512);
            b.Property(x => x.GhiChu).HasMaxLength(1024);
            b.Property(x => x.TongTien).HasPrecision(18, 2);
            b.Property(x => x.MaVoucher).HasMaxLength(32);
            b.Property(x => x.TienGiamVoucher).HasPrecision(18, 2);
            b.Property(x => x.PhuongThucThanhToan).IsRequired().HasMaxLength(64);
            b.Property(x => x.TrangThai).IsRequired().HasMaxLength(64);

            b.HasMany(x => x.DonHangCons).WithOne().HasForeignKey(x => x.DonHangTongId).IsRequired(false).OnDelete(DeleteBehavior.SetNull);

            b.HasIndex(x => x.MaDonTong).IsUnique().HasFilter("[IsDeleted] = 0");
            b.HasIndex(x => x.NguoiDungId);
            b.HasIndex(x => x.TrangThai);
        });

        builder.Entity<DonHang>(b =>
        {
            b.ToTable(testtttt88Consts.DbTablePrefix + "DonHangs", testtttt88Consts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.MaDon).IsRequired().HasMaxLength(32);
            b.Property(x => x.TenKhachHang).IsRequired().HasMaxLength(128);
            b.Property(x => x.SoDienThoai).IsRequired().HasMaxLength(32);
            b.Property(x => x.DiaChi).IsRequired().HasMaxLength(512);
            b.Property(x => x.GhiChu).HasMaxLength(1024);
            b.Property(x => x.TongTien).HasPrecision(18, 2);
            b.Property(x => x.TienHang).HasPrecision(18, 2);
            b.Property(x => x.PhiVanChuyen).HasPrecision(18, 2);
            b.Property(x => x.TienHoaHongSan).HasPrecision(18, 2);
            b.Property(x => x.ThucNhanCuaShop).HasPrecision(18, 2);
            b.Property(x => x.TienGiamVoucher).HasPrecision(18, 2);
            b.Property(x => x.TrangThai).IsRequired().HasMaxLength(64);
            b.Property(x => x.LyDoTraHang).HasMaxLength(256);
            b.Property(x => x.GhiChuTraHang).HasMaxLength(1024);
            b.Property(x => x.HinhAnhTraHang).HasMaxLength(1024);
            b.Property(x => x.PhanHoiTraHang).HasMaxLength(1024);
            b.Property(x => x.DonViVanChuyen).HasMaxLength(64);
            b.Property(x => x.MaVanDon).HasMaxLength(64);
            b.Property(x => x.NguoiXuLy).HasMaxLength(128);
            b.Property(x => x.GhiChuVanChuyen).HasMaxLength(500);
            b.Property(x => x.AnhPOD).HasMaxLength(2048);
            b.Property(x => x.TenShipper).HasMaxLength(128);

            // Ràng buộc Khóa Ngoại (Foreign Keys)
            b.HasMany(x => x.ChiTiet).WithOne().HasForeignKey(x => x.DonHangId).IsRequired();
            b.HasOne<CuaHang>().WithMany().HasForeignKey(x => x.CuaHangId).OnDelete(DeleteBehavior.Restrict);

            // BE #17: Unique index có lọc soft delete
            b.HasIndex(x => x.MaDon).IsUnique().HasFilter("[IsDeleted] = 0");
            // BE #22: Index cho truy vấn Dashboard và lọc trạng thái
            b.HasIndex(x => new { x.TrangThai, x.CreationTime });
            b.HasIndex(x => x.CuaHangId);
            b.HasIndex(x => x.DonHangTongId);
        });

        builder.Entity<ChiTietDonHang>(b =>
        {
            b.ToTable(testtttt88Consts.DbTablePrefix + "ChiTietDonHangs", testtttt88Consts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.TenSanPham).IsRequired().HasMaxLength(256);
            b.Property(x => x.DonGia).HasPrecision(18, 2);
            b.Property(x => x.ThanhTien).HasPrecision(18, 2);
            b.Property(x => x.HinhAnh).HasMaxLength(1024);

            // Ràng buộc Khóa Ngoại với Sản phẩm
            b.HasOne<SanPham>().WithMany().HasForeignKey(x => x.SanPhamId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<ViCuaHang>(b =>
        {
            b.ToTable(testtttt88Consts.DbTablePrefix + "ViCuaHangs", testtttt88Consts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.SoDuKhaDung).HasPrecision(18, 2);
            b.Property(x => x.SoDuTamGiu).HasPrecision(18, 2);
            b.Property(x => x.TongTienDaRut).HasPrecision(18, 2);

            // Ràng buộc Khóa Ngoại 1-1 với Cửa Hàng
            b.HasOne<CuaHang>().WithOne().HasForeignKey<ViCuaHang>(x => x.CuaHangId).OnDelete(DeleteBehavior.Restrict);

            b.HasIndex(x => x.CuaHangId).IsUnique().HasFilter("[IsDeleted] = 0");
        });

        builder.Entity<GiaoDichVi>(b =>
        {
            b.ToTable(testtttt88Consts.DbTablePrefix + "GiaoDichVis", testtttt88Consts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.LoaiGiaoDich).IsRequired().HasMaxLength(64);
            b.Property(x => x.SoTien).HasPrecision(18, 2);
            b.Property(x => x.SoDuSauGiaoDich).HasPrecision(18, 2);
            b.Property(x => x.MoTa).IsRequired().HasMaxLength(512);
            b.Property(x => x.MaDonHangLienQuan).HasMaxLength(64);

            // Ràng buộc Khóa Ngoại
            b.HasOne<ViCuaHang>().WithMany().HasForeignKey(x => x.ViCuaHangId).OnDelete(DeleteBehavior.Cascade);
            b.HasOne<CuaHang>().WithMany().HasForeignKey(x => x.CuaHangId).OnDelete(DeleteBehavior.Restrict);

            b.HasIndex(x => x.ViCuaHangId);
            b.HasIndex(x => x.CuaHangId);
            b.HasIndex(x => x.CreationTime);
        });

        builder.Entity<YeuCauRutTien>(b =>
        {
            b.ToTable(testtttt88Consts.DbTablePrefix + "YeuCauRutTiens", testtttt88Consts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.SoTien).HasPrecision(18, 2);
            b.Property(x => x.TenNganHang).IsRequired().HasMaxLength(128);
            b.Property(x => x.SoTaiKhoan).IsRequired().HasMaxLength(64);
            b.Property(x => x.TenChuTaiKhoan).IsRequired().HasMaxLength(128);
            b.Property(x => x.TrangThai).IsRequired().HasMaxLength(64);
            b.Property(x => x.GhiChu).HasMaxLength(512);
            b.Property(x => x.LyDoTuChoi).HasMaxLength(512);

            // Ràng buộc Khóa Ngoại với Cửa Hàng
            b.HasOne<CuaHang>().WithMany().HasForeignKey(x => x.CuaHangId).OnDelete(DeleteBehavior.Restrict);

            b.HasIndex(x => x.CuaHangId);
            b.HasIndex(x => x.TrangThai);
        });

        builder.Entity<DanhGiaSanPham>(b =>
        {
            b.ToTable(testtttt88Consts.DbTablePrefix + "DanhGiaSanPhams", testtttt88Consts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.TenNguoiDung).IsRequired().HasMaxLength(128);
            b.Property(x => x.NoiDung).IsRequired().HasMaxLength(2000);
            b.Property(x => x.HinhAnh).HasMaxLength(1024);
            b.Property(x => x.AvatarNguoiDung).HasMaxLength(1024);
            b.Property(x => x.PhanHoiShop).HasMaxLength(2000);

            // Ràng buộc Khóa Ngoại nối với Sản phẩm, Đơn hàng, Cửa hàng
            b.HasOne<SanPham>().WithMany().HasForeignKey(x => x.SanPhamId).OnDelete(DeleteBehavior.Restrict);
            b.HasOne<DonHang>().WithMany().HasForeignKey(x => x.DonHangId).OnDelete(DeleteBehavior.Restrict);
            b.HasOne<CuaHang>().WithMany().HasForeignKey(x => x.CuaHangId).OnDelete(DeleteBehavior.Restrict);

            b.HasIndex(x => x.SanPhamId);
            b.HasIndex(x => x.DonHangId);
            b.HasIndex(x => x.CuaHangId);
            b.HasIndex(x => x.NguoiDungId);
            b.HasIndex(x => new { x.DonHangId, x.SanPhamId });
        });

        builder.Entity<ThongBao>(b =>
        {
            b.ToTable(testtttt88Consts.DbTablePrefix + "ThongBaos", testtttt88Consts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.TieuDe).IsRequired().HasMaxLength(256);
            b.Property(x => x.NoiDung).IsRequired().HasMaxLength(2000);
            b.Property(x => x.Loai).IsRequired().HasMaxLength(64);
            b.Property(x => x.LienKet).HasMaxLength(512);
            b.Property(x => x.DoiTuong).IsRequired().HasMaxLength(32).HasDefaultValue(ThongBao.DoiTuongBuyer);

            // Ràng buộc Khóa Ngoại với Cửa Hàng (nếu là thông báo seller)
            b.HasOne<CuaHang>().WithMany().HasForeignKey(x => x.CuaHangId).IsRequired(false).OnDelete(DeleteBehavior.SetNull);

            b.HasIndex(x => x.NguoiDungId);
            b.HasIndex(x => x.CuaHangId);
            b.HasIndex(x => x.DoiTuong);
            b.HasIndex(x => new { x.NguoiDungId, x.DaDoc });
            b.HasIndex(x => x.CreationTime);
        });

        builder.Entity<Voucher>(b =>
        {
            b.ToTable(testtttt88Consts.DbTablePrefix + "Vouchers", testtttt88Consts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.MaVoucher).IsRequired().HasMaxLength(32);
            b.Property(x => x.TieuDe).IsRequired().HasMaxLength(256);
            b.Property(x => x.MoTa).HasMaxLength(1024);
            b.Property(x => x.LoaiGiamGia).IsRequired().HasMaxLength(32);
            b.Property(x => x.GiaTriGiam).HasPrecision(18, 2);
            b.Property(x => x.GiaTriDonToiThieu).HasPrecision(18, 2);
            b.Property(x => x.GiamToiDa).HasPrecision(18, 2);

            // Ràng buộc Khóa Ngoại với Cửa Hàng (null nếu là voucher sàn)
            b.HasOne<CuaHang>().WithMany().HasForeignKey(x => x.CuaHangId).IsRequired(false).OnDelete(DeleteBehavior.SetNull);

            b.HasIndex(x => x.MaVoucher).IsUnique().HasFilter("[IsDeleted] = 0");
            b.HasIndex(x => x.CuaHangId);
            b.HasIndex(x => x.KichHoat);
        });

        builder.Entity<ViKDpay>(b =>
        {
            b.ToTable(testtttt88Consts.DbTablePrefix + "ViKDpays", testtttt88Consts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.MaVi).IsRequired().HasMaxLength(64);
            b.Property(x => x.SoDuKhaDung).HasPrecision(18, 2);
            b.Property(x => x.SoDuDongBang).HasPrecision(18, 2);
            b.Property(x => x.TongTienDaNap).HasPrecision(18, 2);
            b.Property(x => x.TongTienDaRut).HasPrecision(18, 2);
            b.Property(x => x.TongTienDaChi).HasPrecision(18, 2);
            b.Property(x => x.TongTienDaNhan).HasPrecision(18, 2);
            b.Property(x => x.SoTaiKhoanNganHang).HasMaxLength(64);
            b.Property(x => x.TenNganHang).HasMaxLength(128);
            b.Property(x => x.TenChuTaiKhoan).HasMaxLength(128);

            b.HasIndex(x => x.NguoiDungId).IsUnique().HasFilter("[IsDeleted] = 0");
            b.HasIndex(x => x.MaVi);
        });

        builder.Entity<GiaoDichKDpay>(b =>
        {
            b.ToTable(testtttt88Consts.DbTablePrefix + "GiaoDichKDpays", testtttt88Consts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.MaGiaoDich).IsRequired().HasMaxLength(64);
            b.Property(x => x.LoaiGiaoDich).IsRequired().HasMaxLength(64);
            b.Property(x => x.SoTien).HasPrecision(18, 2);
            b.Property(x => x.SoDuSauGiaoDich).HasPrecision(18, 2);
            b.Property(x => x.MoTa).IsRequired().HasMaxLength(512);
            b.Property(x => x.MaDonHangLienQuan).HasMaxLength(64);
            b.Property(x => x.TrangThai).HasMaxLength(32);

            b.HasIndex(x => x.NguoiDungId);
            b.HasIndex(x => x.ViKDpayId);
            b.HasIndex(x => x.MaGiaoDich);
            b.HasIndex(x => x.LoaiGiaoDich);
            b.HasIndex(x => x.CreationTime);
        });

        builder.Entity<ButToanVanChuyen>(b =>
        {
            b.ToTable(testtttt88Consts.DbTablePrefix + "ButToanVanChuyen", testtttt88Consts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.MaDon).HasMaxLength(64).IsRequired();
            b.Property(x => x.Loai).HasMaxLength(32).IsRequired();
            b.Property(x => x.ChungTu).HasMaxLength(100).IsRequired();
            b.Property(x => x.Khoa).HasMaxLength(150).IsRequired();
            foreach (var field in new[] { "NoShipper", "QuyCod", "TraTruoc", "TienShop", "HoaHong", "TaiTro", "Cuoc" })
                b.Property<decimal>(field).HasPrecision(18, 2);
            b.HasOne<DonHang>().WithMany().HasForeignKey(x => x.DonHangId).OnDelete(DeleteBehavior.Restrict);
            b.HasIndex(x => new { x.DonHangId, x.Khoa }).IsUnique();
            b.HasIndex(x => new { x.BuuCucId, x.CreationTime });
            b.HasIndex(x => new { x.CuaHangId, x.ChungTu });
        });

        builder.Entity<CaBuuCuc>(b =>
        {
            b.ToTable(testtttt88Consts.DbTablePrefix + "CaBuuCuc", testtttt88Consts.DbSchema);
            b.ConfigureByConvention();
            b.HasIndex(x => new { x.BuuCucId, x.SoCa }).IsUnique();
            foreach (var name in new[] { "DauCa", "Thu", "Chi", "CuoiCa", "ThucDem" })
                b.Property<decimal>(name).HasPrecision(18, 2);
        });

        builder.Entity<PhienDoiSoat>(b =>
        {
            b.ToTable(testtttt88Consts.DbTablePrefix + "PhienDoiSoat", testtttt88Consts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.TrangThai).HasMaxLength(32).IsRequired();
            b.Property(x => x.LyDo).HasMaxLength(500);
            b.Property(x => x.TienShop).HasPrecision(18, 2);
            b.HasIndex(x => new { x.CuaHangId, x.TrangThai });
            b.HasIndex(x => new { x.BuuCucId, x.CreationTime });
        });

        builder.Entity<NhanVienVanChuyen>(b =>
        {
            b.ToTable(testtttt88Consts.DbTablePrefix + "NhanVienVanChuyens", testtttt88Consts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.HoTen).IsRequired().HasMaxLength(128);
            b.Property(x => x.Email).IsRequired().HasMaxLength(128);
            b.Property(x => x.DonViVanChuyen).IsRequired().HasMaxLength(64);
            b.Property(x => x.VaiTro).IsRequired().HasMaxLength(32);
            b.Property(x => x.MatKhauMaHoa).HasMaxLength(512);
            b.HasIndex(x => x.NguoiDungId);
            b.HasIndex(x => x.LeadId);
        });

        builder.Entity<NhatKyHoatDongShop>(b =>
        {
            b.ToTable(testtttt88Consts.DbTablePrefix + "NhatKyHoatDongShops", testtttt88Consts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.MaDoiTuong).HasMaxLength(128);
            b.Property(x => x.LoaiDoiTuong).IsRequired().HasMaxLength(32);
            b.Property(x => x.HanhDong).IsRequired().HasMaxLength(64);
            b.Property(x => x.TieuDe).IsRequired().HasMaxLength(256);
            b.Property(x => x.MoTa).IsRequired().HasMaxLength(1024);
            b.Property(x => x.TenNguoiThucHien).IsRequired().HasMaxLength(128);
            b.Property(x => x.VaiTroNguoiThucHien).IsRequired().HasMaxLength(32);

            b.HasIndex(x => x.CuaHangId);
            b.HasIndex(x => x.DonHangId);
            b.HasIndex(x => x.NguoiThucHienId);
            b.HasIndex(x => x.LoaiDoiTuong);
            b.HasIndex(x => x.CreationTime);
        });
    }
}
