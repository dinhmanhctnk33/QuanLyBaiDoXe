using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DemoCNPM.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ViTriDo_LoaiXes_MaLoaiXe",
                table: "ViTriDo");

            migrationBuilder.RenameColumn(
                name: "MaLoaiXe",
                table: "ViTriDo",
                newName: "LoaiXeMaLoaiXe");

            migrationBuilder.RenameIndex(
                name: "IX_ViTriDo_MaLoaiXe",
                table: "ViTriDo",
                newName: "IX_ViTriDo_LoaiXeMaLoaiXe");

            migrationBuilder.AddForeignKey(
                name: "FK_ViTriDo_LoaiXes_LoaiXeMaLoaiXe",
                table: "ViTriDo",
                column: "LoaiXeMaLoaiXe",
                principalTable: "LoaiXes",
                principalColumn: "MaLoaiXe",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ViTriDo_LoaiXes_LoaiXeMaLoaiXe",
                table: "ViTriDo");

            migrationBuilder.RenameColumn(
                name: "LoaiXeMaLoaiXe",
                table: "ViTriDo",
                newName: "MaLoaiXe");

            migrationBuilder.RenameIndex(
                name: "IX_ViTriDo_LoaiXeMaLoaiXe",
                table: "ViTriDo",
                newName: "IX_ViTriDo_MaLoaiXe");

            migrationBuilder.AddForeignKey(
                name: "FK_ViTriDo_LoaiXes_MaLoaiXe",
                table: "ViTriDo",
                column: "MaLoaiXe",
                principalTable: "LoaiXes",
                principalColumn: "MaLoaiXe",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
