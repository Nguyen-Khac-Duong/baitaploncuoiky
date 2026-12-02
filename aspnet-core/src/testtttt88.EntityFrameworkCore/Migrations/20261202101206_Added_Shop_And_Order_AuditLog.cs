using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace testtttt88.Migrations
{
    /// <inheritdoc />
    public partial class Added_Shop_And_Order_AuditLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AppNhatKyHoatDongShops",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CuaHangId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DonHangId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    MaDoiTuong = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    LoaiDoiTuong = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    HanhDong = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    TieuDe = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: false),
                    NguoiThucHienId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TenNguoiThucHien = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    VaiTroNguoiThucHien = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    ExtraProperties = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeleterId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppNhatKyHoatDongShops", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AppNhatKyHoatDongShops_CreationTime",
                table: "AppNhatKyHoatDongShops",
                column: "CreationTime");

            migrationBuilder.CreateIndex(
                name: "IX_AppNhatKyHoatDongShops_CuaHangId",
                table: "AppNhatKyHoatDongShops",
                column: "CuaHangId");

            migrationBuilder.CreateIndex(
                name: "IX_AppNhatKyHoatDongShops_DonHangId",
                table: "AppNhatKyHoatDongShops",
                column: "DonHangId");

            migrationBuilder.CreateIndex(
                name: "IX_AppNhatKyHoatDongShops_LoaiDoiTuong",
                table: "AppNhatKyHoatDongShops",
                column: "LoaiDoiTuong");

            migrationBuilder.CreateIndex(
                name: "IX_AppNhatKyHoatDongShops_NguoiThucHienId",
                table: "AppNhatKyHoatDongShops",
                column: "NguoiThucHienId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppNhatKyHoatDongShops");
        }
    }
}
