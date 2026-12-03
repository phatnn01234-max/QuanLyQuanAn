using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyQuanAn.Migrations
{
    /// <inheritdoc />
    public partial class LienKetNhanVienDonHang : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_DonHangs_MaNhanVien",
                table: "DonHangs",
                column: "MaNhanVien");

            migrationBuilder.AddForeignKey(
                name: "FK_DonHangs_NhanViens_MaNhanVien",
                table: "DonHangs",
                column: "MaNhanVien",
                principalTable: "NhanViens",
                principalColumn: "MaNV");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DonHangs_NhanViens_MaNhanVien",
                table: "DonHangs");

            migrationBuilder.DropIndex(
                name: "IX_DonHangs_MaNhanVien",
                table: "DonHangs");
        }
    }
}
