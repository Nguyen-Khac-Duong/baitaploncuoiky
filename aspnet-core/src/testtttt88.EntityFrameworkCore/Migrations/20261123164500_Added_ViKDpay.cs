using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace testtttt88.Migrations
{
    /// <inheritdoc />
    public partial class Added_ViKDpay : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AppViKDpays",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NguoiDungId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MaVi = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    SoDuKhaDung = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    SoDuDongBang = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TongTienDaNap = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TongTienDaRut = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TongTienDaChi = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TongTienDaNhan = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    SoTaiKhoanNganHang = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    TenNganHang = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    TenChuTaiKhoan = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    ExtraProperties = table.Column<string>(type: "nvarchar(max)", nullable: false, defaultValue: ""),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false, defaultValue: ""),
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
                    table.PrimaryKey("PK_AppViKDpays", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AppGiaoDichKDpays",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ViKDpayId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NguoiDungId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MaGiaoDich = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    LoaiGiaoDich = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    SoTien = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    SoDuSauGiaoDich = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false),
                    MaDonHangLienQuan = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false, defaultValue: "ThanhCong"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppGiaoDichKDpays", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AppViKDpays_NguoiDungId",
                table: "AppViKDpays",
                column: "NguoiDungId");

            migrationBuilder.CreateIndex(
                name: "IX_AppViKDpays_MaVi",
                table: "AppViKDpays",
                column: "MaVi");

            migrationBuilder.CreateIndex(
                name: "IX_AppGiaoDichKDpays_NguoiDungId",
                table: "AppGiaoDichKDpays",
                column: "NguoiDungId");

            migrationBuilder.CreateIndex(
                name: "IX_AppGiaoDichKDpays_ViKDpayId",
                table: "AppGiaoDichKDpays",
                column: "ViKDpayId");

            migrationBuilder.CreateIndex(
                name: "IX_AppGiaoDichKDpays_MaGiaoDich",
                table: "AppGiaoDichKDpays",
                column: "MaGiaoDich");

            migrationBuilder.CreateIndex(
                name: "IX_AppGiaoDichKDpays_LoaiGiaoDich",
                table: "AppGiaoDichKDpays",
                column: "LoaiGiaoDich");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "AppGiaoDichKDpays");
            migrationBuilder.DropTable(name: "AppViKDpays");
        }
    }
}
