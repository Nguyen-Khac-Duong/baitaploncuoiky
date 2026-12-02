using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace testtttt88.Migrations
{
    /// <inheritdoc />
    public partial class Added_ShipperPOD_And_CODSettlement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AnhPOD",
                table: "AppDonHangs",
                type: "nvarchar(2048)",
                maxLength: 2048,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "DaNopCod",
                table: "AppDonHangs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ThoiGianNopCod",
                table: "AppDonHangs",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AnhPOD",
                table: "AppDonHangs");

            migrationBuilder.DropColumn(
                name: "DaNopCod",
                table: "AppDonHangs");

            migrationBuilder.DropColumn(
                name: "ThoiGianNopCod",
                table: "AppDonHangs");
        }
    }
}
