using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace testtttt88.Migrations
{
    /// <inheritdoc />
    public partial class Added_DonHang_DaQuyetToan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "DaQuyetToan",
                table: "AppDonHangs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.Sql("UPDATE AppDonHangs SET DaQuyetToan = 1 WHERE TrangThai IN ('hoan_thanh', 'yeu_cau_tra_hang', 'tu_choi_tra_hang', 'tra_hang');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DaQuyetToan",
                table: "AppDonHangs");
        }
    }
}
