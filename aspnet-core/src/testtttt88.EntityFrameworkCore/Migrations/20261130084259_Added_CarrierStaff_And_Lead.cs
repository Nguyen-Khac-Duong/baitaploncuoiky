using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace testtttt88.Migrations
{
    /// <inheritdoc />
    public partial class Added_CarrierStaff_And_Lead : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ShipperId",
                table: "AppDonHangs",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TenShipper",
                table: "AppDonHangs",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AppNhanVienVanChuyens",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NguoiDungId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LeadId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    HoTen = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    DonViVanChuyen = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    VaiTro = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    DangHoatDong = table.Column<bool>(type: "bit", nullable: false),
                    MatKhauMaHoa = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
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
                    table.PrimaryKey("PK_AppNhanVienVanChuyens", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AppNhanVienVanChuyens_LeadId",
                table: "AppNhanVienVanChuyens",
                column: "LeadId");

            migrationBuilder.CreateIndex(
                name: "IX_AppNhanVienVanChuyens_NguoiDungId",
                table: "AppNhanVienVanChuyens",
                column: "NguoiDungId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppNhanVienVanChuyens");

            migrationBuilder.DropColumn(
                name: "ShipperId",
                table: "AppDonHangs");

            migrationBuilder.DropColumn(
                name: "TenShipper",
                table: "AppDonHangs");
        }
    }
}
