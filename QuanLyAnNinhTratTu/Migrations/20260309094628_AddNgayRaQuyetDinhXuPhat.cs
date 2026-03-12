using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyAnNinhTratTu.Migrations
{
    /// <inheritdoc />
    public partial class AddNgayRaQuyetDinhXuPhat : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "NgayRaQuyetDinhXuPhat",
                table: "VuViecTTXH",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NgayRaQuyetDinhXuPhat",
                table: "VuViecTTXH");
        }
    }
}
