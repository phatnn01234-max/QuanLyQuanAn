using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyQuanAn.Migrations
{
    /// <inheritdoc />
    public partial class FixKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DonHangs_Bans_BanMaBan",
                table: "DonHangs");

            migrationBuilder.DropIndex(
                name: "IX_DonHangs_BanMaBan",
                table: "DonHangs");

            migrationBuilder.DropColumn(
                name: "BanMaBan",
                table: "DonHangs");

            migrationBuilder.CreateIndex(
                name: "IX_DonHangs_MaBan",
                table: "DonHangs",
                column: "MaBan");

            migrationBuilder.AddForeignKey(
                name: "FK_DonHangs_Bans_MaBan",
                table: "DonHangs",
                column: "MaBan",
                principalTable: "Bans",
                principalColumn: "MaBan",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DonHangs_Bans_MaBan",
                table: "DonHangs");

            migrationBuilder.DropIndex(
                name: "IX_DonHangs_MaBan",
                table: "DonHangs");

            migrationBuilder.AddColumn<int>(
                name: "BanMaBan",
                table: "DonHangs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_DonHangs_BanMaBan",
                table: "DonHangs",
                column: "BanMaBan");

            migrationBuilder.AddForeignKey(
                name: "FK_DonHangs_Bans_BanMaBan",
                table: "DonHangs",
                column: "BanMaBan",
                principalTable: "Bans",
                principalColumn: "MaBan",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
