using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyAnNinhTratTu.Migrations
{
    /// <inheritdoc />
    public partial class AddANCTFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Thêm trực tiếp 10 bool fields mới vào VuViecANCT
            migrationBuilder.AddColumn<bool>("CoLienQuanDatDai",               "VuViecANCT", type: "bit", nullable: false, defaultValue: false);
            migrationBuilder.AddColumn<bool>("CoLienQuanCanBoThamNhung",        "VuViecANCT", type: "bit", nullable: false, defaultValue: false);
            migrationBuilder.AddColumn<bool>("CoLienQuanTienLuong",             "VuViecANCT", type: "bit", nullable: false, defaultValue: false);
            migrationBuilder.AddColumn<bool>("CoLienQuanDoanhNghiepTrongNuoc",  "VuViecANCT", type: "bit", nullable: false, defaultValue: false);
            migrationBuilder.AddColumn<bool>("CoLienQuanDoanhNghiepNuocNgoai",  "VuViecANCT", type: "bit", nullable: false, defaultValue: false);
            migrationBuilder.AddColumn<bool>("CoLienQuanBatGiuNguoi",           "VuViecANCT", type: "bit", nullable: false, defaultValue: false);
            migrationBuilder.AddColumn<bool>("CoLienQuanDanTocThieuSo",         "VuViecANCT", type: "bit", nullable: false, defaultValue: false);
            migrationBuilder.AddColumn<bool>("CoLienQuanTonGiao",               "VuViecANCT", type: "bit", nullable: false, defaultValue: false);
            migrationBuilder.AddColumn<bool>("CoDauHieuBiKichDong",             "VuViecANCT", type: "bit", nullable: false, defaultValue: false);
            migrationBuilder.AddColumn<bool>("CoLienQuanONhiemMoiTruong",       "VuViecANCT", type: "bit", nullable: false, defaultValue: false);

            // Thêm cột DonViBaoCao
            migrationBuilder.AddColumn<string>("DonViBaoCao", "VuViecANCT", type: "nvarchar(500)", maxLength: 500, nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn("CoLienQuanDatDai",              "VuViecANCT");
            migrationBuilder.DropColumn("CoLienQuanCanBoThamNhung",       "VuViecANCT");
            migrationBuilder.DropColumn("CoLienQuanTienLuong",            "VuViecANCT");
            migrationBuilder.DropColumn("CoLienQuanDoanhNghiepTrongNuoc", "VuViecANCT");
            migrationBuilder.DropColumn("CoLienQuanDoanhNghiepNuocNgoai", "VuViecANCT");
            migrationBuilder.DropColumn("CoLienQuanBatGiuNguoi",          "VuViecANCT");
            migrationBuilder.DropColumn("CoLienQuanDanTocThieuSo",        "VuViecANCT");
            migrationBuilder.DropColumn("CoLienQuanTonGiao",              "VuViecANCT");
            migrationBuilder.DropColumn("CoDauHieuBiKichDong",            "VuViecANCT");
            migrationBuilder.DropColumn("CoLienQuanONhiemMoiTruong",      "VuViecANCT");
            migrationBuilder.DropColumn("DonViBaoCao",                    "VuViecANCT");
        }
    }
}
