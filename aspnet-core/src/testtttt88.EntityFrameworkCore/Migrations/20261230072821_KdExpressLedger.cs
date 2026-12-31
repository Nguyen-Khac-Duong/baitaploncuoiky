using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace testtttt88.Migrations
{
    /// <inheritdoc />
    public partial class KdExpressLedger : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AppButToanVanChuyen",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DonHangId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CuaHangId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BuuCucId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ShipperId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    NguoiThucHienId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MaDon = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Loai = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    ChungTu = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Khoa = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    NoShipper = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    QuyCod = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TraTruoc = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TienShop = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    HoaHong = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TaiTro = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Cuoc = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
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
                    table.PrimaryKey("PK_AppButToanVanChuyen", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppButToanVanChuyen_AppDonHangs_DonHangId",
                        column: x => x.DonHangId,
                        principalTable: "AppDonHangs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AppPhienDoiSoat",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BuuCucId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CuaHangId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    LyDo = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SoDon = table.Column<int>(type: "int", nullable: false),
                    TienShop = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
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
                    table.PrimaryKey("PK_AppPhienDoiSoat", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AppButToanVanChuyen_BuuCucId_CreationTime",
                table: "AppButToanVanChuyen",
                columns: new[] { "BuuCucId", "CreationTime" });

            migrationBuilder.CreateIndex(
                name: "IX_AppButToanVanChuyen_CuaHangId_ChungTu",
                table: "AppButToanVanChuyen",
                columns: new[] { "CuaHangId", "ChungTu" });

            migrationBuilder.CreateIndex(
                name: "IX_AppButToanVanChuyen_DonHangId_Khoa",
                table: "AppButToanVanChuyen",
                columns: new[] { "DonHangId", "Khoa" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AppPhienDoiSoat_BuuCucId_CreationTime",
                table: "AppPhienDoiSoat",
                columns: new[] { "BuuCucId", "CreationTime" });

            migrationBuilder.CreateIndex(
                name: "IX_AppPhienDoiSoat_CuaHangId_TrangThai",
                table: "AppPhienDoiSoat",
                columns: new[] { "CuaHangId", "TrangThai" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppButToanVanChuyen");

            migrationBuilder.DropTable(
                name: "AppPhienDoiSoat");
        }
    }
}
