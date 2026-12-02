using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace testtttt88.Migrations
{
    /// <inheritdoc />
    public partial class Added_Shipping_And_ShopStaff : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DonViVanChuyen",
                table: "AppDonHangs",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MaVanDon",
                table: "AppDonHangs",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NguoiXuLy",
                table: "AppDonHangs",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ThoiGianLayHang",
                table: "AppDonHangs",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AppNhanVienCuaHangs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CuaHangId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NguoiDungId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HoTen = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    VaiTro = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    DangHoatDong = table.Column<bool>(type: "bit", nullable: false),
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
                    table.PrimaryKey("PK_AppNhanVienCuaHangs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppNhanVienCuaHangs_AppCuaHangs_CuaHangId",
                        column: x => x.CuaHangId,
                        principalTable: "AppCuaHangs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AppNhanVienCuaHangs_CuaHangId",
                table: "AppNhanVienCuaHangs",
                column: "CuaHangId");

            migrationBuilder.CreateIndex(
                name: "IX_AppNhanVienCuaHangs_CuaHangId_NguoiDungId",
                table: "AppNhanVienCuaHangs",
                columns: new[] { "CuaHangId", "NguoiDungId" },
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_AppNhanVienCuaHangs_NguoiDungId",
                table: "AppNhanVienCuaHangs",
                column: "NguoiDungId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppNhanVienCuaHangs");

            migrationBuilder.DropColumn(
                name: "DonViVanChuyen",
                table: "AppDonHangs");

            migrationBuilder.DropColumn(
                name: "MaVanDon",
                table: "AppDonHangs");

            migrationBuilder.DropColumn(
                name: "NguoiXuLy",
                table: "AppDonHangs");

            migrationBuilder.DropColumn(
                name: "ThoiGianLayHang",
                table: "AppDonHangs");
        }
    }
}
