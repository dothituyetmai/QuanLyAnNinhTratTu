using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyAnNinhTratTu.Migrations
{
    /// <inheritdoc />
    public partial class AddAuditLogAndIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AuditLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    HoTen = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    DonVi = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    HanhDong = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DoiTuong = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DoiTuongId = table.Column<int>(type: "int", nullable: true),
                    ChiTiet = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    DiaChiIP = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    UserAgent = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ThoiGian = table.Column<DateTime>(type: "datetime2", nullable: false),
                    KetQua = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    LyDoThatBai = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogs", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_VuViecTTXH_DonViXuLy",
                table: "VuViecTTXH",
                column: "DonViXuLy");

            migrationBuilder.CreateIndex(
                name: "IX_VuViecTTXH_ThoiGianXayRa",
                table: "VuViecTTXH",
                column: "ThoiGianXayRa");

            migrationBuilder.CreateIndex(
                name: "IX_VuViecTTXH_TrangThai",
                table: "VuViecTTXH",
                column: "trang_thai");

            migrationBuilder.CreateIndex(
                name: "IX_VuViecANCT_DonViXuLy",
                table: "VuViecANCT",
                column: "DonViXuLy");

            migrationBuilder.CreateIndex(
                name: "IX_VuViecANCT_ThoiGianXayRa",
                table: "VuViecANCT",
                column: "ThoiGianXayRa");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLog_HanhDong",
                table: "AuditLogs",
                column: "HanhDong");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLog_ThoiGian",
                table: "AuditLogs",
                column: "ThoiGian");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLog_UserId",
                table: "AuditLogs",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuditLogs");

            migrationBuilder.DropIndex(
                name: "IX_VuViecTTXH_DonViXuLy",
                table: "VuViecTTXH");

            migrationBuilder.DropIndex(
                name: "IX_VuViecTTXH_ThoiGianXayRa",
                table: "VuViecTTXH");

            migrationBuilder.DropIndex(
                name: "IX_VuViecTTXH_TrangThai",
                table: "VuViecTTXH");

            migrationBuilder.DropIndex(
                name: "IX_VuViecANCT_DonViXuLy",
                table: "VuViecANCT");

            migrationBuilder.DropIndex(
                name: "IX_VuViecANCT_ThoiGianXayRa",
                table: "VuViecANCT");
        }
    }
}
