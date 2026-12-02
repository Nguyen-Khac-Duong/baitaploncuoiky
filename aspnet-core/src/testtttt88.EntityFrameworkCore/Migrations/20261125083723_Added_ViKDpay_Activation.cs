using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace testtttt88.Migrations
{
    /// <inheritdoc />
    public partial class Added_ViKDpay_Activation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "DaKichHoat",
                table: "AppViKDpays",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "SoDienThoaiLienKet",
                table: "AppViKDpays",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MaPinHash",
                table: "AppViKDpays",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayKichHoat",
                table: "AppViKDpays",
                type: "datetime2",
                nullable: true);

            migrationBuilder.Sql("UPDATE AppViKDpays SET DaKichHoat = 1, NgayKichHoat = CreationTime WHERE DaKichHoat = 0;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "DaKichHoat", table: "AppViKDpays");
            migrationBuilder.DropColumn(name: "SoDienThoaiLienKet", table: "AppViKDpays");
            migrationBuilder.DropColumn(name: "MaPinHash", table: "AppViKDpays");
            migrationBuilder.DropColumn(name: "NgayKichHoat", table: "AppViKDpays");
        }
    }
}
