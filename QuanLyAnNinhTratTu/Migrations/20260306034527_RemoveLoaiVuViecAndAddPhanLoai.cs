using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyAnNinhTratTu.Migrations
{
    /// <inheritdoc />
    public partial class RemoveLoaiVuViecAndAddPhanLoai : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "dmLoaiVuViec");

            migrationBuilder.DropColumn(
                name: "LoaiVuViecId",
                table: "VuViec");

            migrationBuilder.DropColumn(
                name: "LoaiVuViecId",
                table: "TinBao");

            migrationBuilder.AddColumn<string>(
                name: "PhanLoai",
                table: "dmNhomVuViec",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PhanLoai",
                table: "dmNhomVuViec");

            migrationBuilder.AddColumn<int>(
                name: "LoaiVuViecId",
                table: "VuViec",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LoaiVuViecId",
                table: "TinBao",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "dmLoaiVuViec",
                columns: table => new
                {
                    LoaiVuViecId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NhomVuViecId = table.Column<int>(type: "int", nullable: true),
                    TenLoaiVuViec = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    nguoi_sua = table.Column<int>(type: "int", nullable: true),
                    nguoi_tao = table.Column<int>(type: "int", nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dmLoaiVuViec", x => x.LoaiVuViecId);
                });
        }
    }
}
