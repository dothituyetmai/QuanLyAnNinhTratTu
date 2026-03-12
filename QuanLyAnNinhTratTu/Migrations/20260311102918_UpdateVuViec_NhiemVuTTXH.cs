using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyAnNinhTratTu.Migrations
{
    /// <inheritdoc />
    public partial class UpdateVuViec_NhiemVuTTXH : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {


            migrationBuilder.CreateIndex(
                name: "IX_ThuHoi_VuViecId",
                table: "ThuHoi",
                column: "VuViecId");

            migrationBuilder.CreateIndex(
                name: "IX_ThietHaiVeNguoi_VuViecId",
                table: "ThietHaiVeNguoi",
                column: "VuViecId");

            migrationBuilder.AddForeignKey(
                name: "FK_ThietHaiVeNguoi_VuViecTTXH_VuViecId",
                table: "ThietHaiVeNguoi",
                column: "VuViecId",
                principalTable: "VuViecTTXH",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ThuHoi_VuViecTTXH_VuViecId",
                table: "ThuHoi",
                column: "VuViecId",
                principalTable: "VuViecTTXH",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ThietHaiVeNguoi_VuViecTTXH_VuViecId",
                table: "ThietHaiVeNguoi");

            migrationBuilder.DropForeignKey(
                name: "FK_ThuHoi_VuViecTTXH_VuViecId",
                table: "ThuHoi");

            migrationBuilder.DropIndex(
                name: "IX_ThuHoi_VuViecId",
                table: "ThuHoi");

            migrationBuilder.DropIndex(
                name: "IX_ThietHaiVeNguoi_VuViecId",
                table: "ThietHaiVeNguoi");

            migrationBuilder.CreateTable(
                name: "CongKhaiMatPhuc",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Cap = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    DonViTotGiac = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    KetQua = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    NgayBaoCao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTaoId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NoiDung = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CongKhaiMatPhuc", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CongTacATGT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Cap = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    NgayBaoCao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTaoId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SoGiayPhepGiuLai = table.Column<int>(type: "int", nullable: false),
                    SoTienPhat = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SoTienPhatNongDoCon = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SoTienPhatViPham = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SoTruongHopPhatTaiCho = table.Column<int>(type: "int", nullable: false),
                    SoTruongHopViPhamNongDoCon = table.Column<int>(type: "int", nullable: false),
                    SoTruongHopViPhamPhatHien = table.Column<int>(type: "int", nullable: false),
                    SoXeGiuLai = table.Column<int>(type: "int", nullable: false),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CongTacATGT", x => x.Id);
                });
        }
    }
}
