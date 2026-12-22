using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DemoCNPM.Migrations
{
    /// <inheritdoc />
    public partial class InitDB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LoaiXes",
                columns: table => new
                {
                    MaLoaiXe = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLoai = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GiaLuot = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    GiaThang = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoaiXes", x => x.MaLoaiXe);
                });

            migrationBuilder.CreateTable(
                name: "NhanVien",
                columns: table => new
                {
                    MaNhanVien = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    HoTen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SoDienThoai = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    ChucVu = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NhanVien", x => x.MaNhanVien);
                });

            migrationBuilder.CreateTable(
                name: "VeThangs",
                columns: table => new
                {
                    MaVeThang = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenKhachHang = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SoDienThoai = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BienSoXe = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NgayBatDau = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayHetHan = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThaiThe = table.Column<bool>(type: "bit", nullable: false),
                    MaLoaiXe = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VeThangs", x => x.MaVeThang);
                    table.ForeignKey(
                        name: "FK_VeThangs_LoaiXes_MaLoaiXe",
                        column: x => x.MaLoaiXe,
                        principalTable: "LoaiXes",
                        principalColumn: "MaLoaiXe",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ViTriDo",
                columns: table => new
                {
                    MaKhu = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TenKhu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LoaiPhuongTien = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TongSoCho = table.Column<int>(type: "int", nullable: false),
                    SoChoDaDo = table.Column<int>(type: "int", nullable: false),
                    MaLoaiXe = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ViTriDo", x => x.MaKhu);
                    table.ForeignKey(
                        name: "FK_ViTriDo_LoaiXes_MaLoaiXe",
                        column: x => x.MaLoaiXe,
                        principalTable: "LoaiXes",
                        principalColumn: "MaLoaiXe",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TaiKhoan",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenTaiKhoan = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    MatKhau = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaNhanVien = table.Column<string>(type: "nvarchar(10)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaiKhoan", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaiKhoan_NhanVien_MaNhanVien",
                        column: x => x.MaNhanVien,
                        principalTable: "NhanVien",
                        principalColumn: "MaNhanVien",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HoaDonVeThangs",
                columns: table => new
                {
                    MaHoaDon = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NgayThanhToan = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SoTien = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SoThangGiaHan = table.Column<int>(type: "int", nullable: false),
                    MaVeThang = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HoaDonVeThangs", x => x.MaHoaDon);
                    table.ForeignKey(
                        name: "FK_HoaDonVeThangs_VeThangs_MaVeThang",
                        column: x => x.MaVeThang,
                        principalTable: "VeThangs",
                        principalColumn: "MaVeThang",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VeGuiXes",
                columns: table => new
                {
                    MaLuotGui = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BienSoVao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GioVao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GioRa = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LaVeThang = table.Column<bool>(type: "bit", nullable: false),
                    TongTien = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false),
                    MaKhu = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MaLoaiXe = table.Column<int>(type: "int", nullable: false),
                    MaNhanVien = table.Column<string>(type: "nvarchar(10)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VeGuiXes", x => x.MaLuotGui);
                    table.ForeignKey(
                        name: "FK_VeGuiXes_LoaiXes_MaLoaiXe",
                        column: x => x.MaLoaiXe,
                        principalTable: "LoaiXes",
                        principalColumn: "MaLoaiXe",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VeGuiXes_NhanVien_MaNhanVien",
                        column: x => x.MaNhanVien,
                        principalTable: "NhanVien",
                        principalColumn: "MaNhanVien",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VeGuiXes_ViTriDo_MaKhu",
                        column: x => x.MaKhu,
                        principalTable: "ViTriDo",
                        principalColumn: "MaKhu",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HoaDonVeThangs_MaVeThang",
                table: "HoaDonVeThangs",
                column: "MaVeThang");

            migrationBuilder.CreateIndex(
                name: "IX_TaiKhoan_MaNhanVien",
                table: "TaiKhoan",
                column: "MaNhanVien",
                unique: true,
                filter: "[MaNhanVien] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_TaiKhoan_TenTaiKhoan",
                table: "TaiKhoan",
                column: "TenTaiKhoan",
                unique: true,
                filter: "[TenTaiKhoan] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_VeGuiXes_MaKhu",
                table: "VeGuiXes",
                column: "MaKhu");

            migrationBuilder.CreateIndex(
                name: "IX_VeGuiXes_MaLoaiXe",
                table: "VeGuiXes",
                column: "MaLoaiXe");

            migrationBuilder.CreateIndex(
                name: "IX_VeGuiXes_MaNhanVien",
                table: "VeGuiXes",
                column: "MaNhanVien");

            migrationBuilder.CreateIndex(
                name: "IX_VeThangs_MaLoaiXe",
                table: "VeThangs",
                column: "MaLoaiXe");

            migrationBuilder.CreateIndex(
                name: "IX_ViTriDo_MaLoaiXe",
                table: "ViTriDo",
                column: "MaLoaiXe");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HoaDonVeThangs");

            migrationBuilder.DropTable(
                name: "TaiKhoan");

            migrationBuilder.DropTable(
                name: "VeGuiXes");

            migrationBuilder.DropTable(
                name: "VeThangs");

            migrationBuilder.DropTable(
                name: "NhanVien");

            migrationBuilder.DropTable(
                name: "ViTriDo");

            migrationBuilder.DropTable(
                name: "LoaiXes");
        }
    }
}
