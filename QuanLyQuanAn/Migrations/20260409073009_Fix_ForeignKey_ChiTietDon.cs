using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyQuanAn.Migrations
{
    /// <inheritdoc />
    public partial class Fix_ForeignKey_ChiTietDon : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChiTietDons_DonHangs_DonHangMaDon",
                table: "ChiTietDons");

            migrationBuilder.DropForeignKey(
                name: "FK_ChiTietDons_MonAns_MonAnMaMon",
                table: "ChiTietDons");

            migrationBuilder.DropIndex(
                name: "IX_ChiTietDons_DonHangMaDon",
                table: "ChiTietDons");

            migrationBuilder.DropIndex(
                name: "IX_ChiTietDons_MonAnMaMon",
                table: "ChiTietDons");

            migrationBuilder.DropColumn(
                name: "DonHangMaDon",
                table: "ChiTietDons");

            migrationBuilder.DropColumn(
                name: "MonAnMaMon",
                table: "ChiTietDons");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietDons_MaDon",
                table: "ChiTietDons",
                column: "MaDon");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietDons_MaMon",
                table: "ChiTietDons",
                column: "MaMon");

            migrationBuilder.AddForeignKey(
                name: "FK_ChiTietDons_DonHangs_MaDon",
                table: "ChiTietDons",
                column: "MaDon",
                principalTable: "DonHangs",
                principalColumn: "MaDon",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ChiTietDons_MonAns_MaMon",
                table: "ChiTietDons",
                column: "MaMon",
                principalTable: "MonAns",
                principalColumn: "MaMon",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChiTietDons_DonHangs_MaDon",
                table: "ChiTietDons");

            migrationBuilder.DropForeignKey(
                name: "FK_ChiTietDons_MonAns_MaMon",
                table: "ChiTietDons");

            migrationBuilder.DropIndex(
                name: "IX_ChiTietDons_MaDon",
                table: "ChiTietDons");

            migrationBuilder.DropIndex(
                name: "IX_ChiTietDons_MaMon",
                table: "ChiTietDons");

            migrationBuilder.AddColumn<int>(
                name: "DonHangMaDon",
                table: "ChiTietDons",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MonAnMaMon",
                table: "ChiTietDons",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietDons_DonHangMaDon",
                table: "ChiTietDons",
                column: "DonHangMaDon");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietDons_MonAnMaMon",
                table: "ChiTietDons",
                column: "MonAnMaMon");

            migrationBuilder.AddForeignKey(
                name: "FK_ChiTietDons_DonHangs_DonHangMaDon",
                table: "ChiTietDons",
                column: "DonHangMaDon",
                principalTable: "DonHangs",
                principalColumn: "MaDon",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ChiTietDons_MonAns_MonAnMaMon",
                table: "ChiTietDons",
                column: "MonAnMaMon",
                principalTable: "MonAns",
                principalColumn: "MaMon",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
