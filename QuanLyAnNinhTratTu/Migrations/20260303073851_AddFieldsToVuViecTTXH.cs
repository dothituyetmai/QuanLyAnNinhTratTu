using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyAnNinhTratTu.Migrations
{
    /// <inheritdoc />
    public partial class AddFieldsToVuViecTTXH : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BiSo",
                table: "VuViecTTXH",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BienPhapXuLyBanDau",
                table: "VuViecTTXH",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DonViThuLy",
                table: "VuViecTTXH",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HiemNghiChuyenAn",
                table: "VuViecTTXH",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "KhomAp",
                table: "VuViecTTXH",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "KinhDo",
                table: "VuViecTTXH",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayBaoCao",
                table: "VuViecTTXH",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "ViDo",
                table: "VuViecTTXH",
                type: "float",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BiSo",
                table: "VuViecTTXH");

            migrationBuilder.DropColumn(
                name: "BienPhapXuLyBanDau",
                table: "VuViecTTXH");

            migrationBuilder.DropColumn(
                name: "DonViThuLy",
                table: "VuViecTTXH");

            migrationBuilder.DropColumn(
                name: "HiemNghiChuyenAn",
                table: "VuViecTTXH");

            migrationBuilder.DropColumn(
                name: "KhomAp",
                table: "VuViecTTXH");

            migrationBuilder.DropColumn(
                name: "KinhDo",
                table: "VuViecTTXH");

            migrationBuilder.DropColumn(
                name: "NgayBaoCao",
                table: "VuViecTTXH");

            migrationBuilder.DropColumn(
                name: "ViDo",
                table: "VuViecTTXH");
        }
    }
}
