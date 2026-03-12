using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyAnNinhTratTu.Migrations
{
    /// <inheritdoc />
    public partial class AddVuViecTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DeXuatSuaVuViec_VuViecANCT_VuViecANCTId",
                table: "DeXuatSuaVuViec");

            migrationBuilder.DropForeignKey(
                name: "FK_DeXuatSuaVuViec_VuViecTTXH_VuViecTTXHId",
                table: "DeXuatSuaVuViec");

            migrationBuilder.DropForeignKey(
                name: "FK_DoiTuongCaNhan_VuViecTTXH_VuViecTTXHId",
                table: "DoiTuongCaNhan");

            migrationBuilder.DropForeignKey(
                name: "FK_ThietHaiTaiSan_VuViecTTXH_VuViecTTXHId",
                table: "ThietHaiTaiSan");

            migrationBuilder.DropForeignKey(
                name: "FK_TuLieu_TinBao_TinBaoId",
                table: "TuLieu");

            migrationBuilder.DropForeignKey(
                name: "FK_TuLieu_VuViecANCT_VuViecANCTId",
                table: "TuLieu");

            migrationBuilder.DropForeignKey(
                name: "FK_TuLieu_VuViecTTXH_VuViecTTXHId",
                table: "TuLieu");

            migrationBuilder.DropTable(
                name: "DoiTuongToChuc");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TuLieu",
                table: "TuLieu");

            migrationBuilder.DropIndex(
                name: "IX_TuLieu_TinBaoId",
                table: "TuLieu");

            migrationBuilder.DropIndex(
                name: "IX_TuLieu_VuViecANCTId",
                table: "TuLieu");

            migrationBuilder.DropIndex(
                name: "IX_TuLieu_VuViecTTXHId",
                table: "TuLieu");

            migrationBuilder.DropIndex(
                name: "IX_DoiTuongCaNhan_VuViecTTXHId",
                table: "DoiTuongCaNhan");

            migrationBuilder.DropIndex(
                name: "IX_DeXuatSuaVuViec_VuViecTTXHId",
                table: "DeXuatSuaVuViec");

            migrationBuilder.DropColumn(
                name: "BiSo",
                table: "VuViecTTXH");

            migrationBuilder.DropColumn(
                name: "BienPhapXuLyBanDau",
                table: "VuViecTTXH");

            migrationBuilder.DropColumn(
                name: "HiemNghiChuyenAn",
                table: "VuViecTTXH");

            migrationBuilder.DropColumn(
                name: "LaVuViecChinh",
                table: "VuViecTTXH");

            migrationBuilder.DropColumn(
                name: "DauHieuBiKichDong",
                table: "VuViecANCT");

            migrationBuilder.DropColumn(
                name: "DonViBaoCao",
                table: "VuViecANCT");

            migrationBuilder.DropColumn(
                name: "LienQuanBatGiuTraiPhapLuat",
                table: "VuViecANCT");

            migrationBuilder.DropColumn(
                name: "LienQuanCanBoThamNhung",
                table: "VuViecANCT");

            migrationBuilder.DropColumn(
                name: "LienQuanDanTocThieuSo",
                table: "VuViecANCT");

            migrationBuilder.DropColumn(
                name: "LienQuanDatDai",
                table: "VuViecANCT");

            migrationBuilder.DropColumn(
                name: "LienQuanDnNuocNgoai",
                table: "VuViecANCT");

            migrationBuilder.DropColumn(
                name: "LienQuanDnTrongNuoc",
                table: "VuViecANCT");

            migrationBuilder.DropColumn(
                name: "LienQuanONhiemMoiTruong",
                table: "VuViecANCT");

            migrationBuilder.DropColumn(
                name: "LienQuanTienLuong",
                table: "VuViecANCT");

            migrationBuilder.DropColumn(
                name: "LienQuanTonGiao",
                table: "VuViecANCT");

            migrationBuilder.DropColumn(
                name: "DuongDanFile",
                table: "TuLieu");

            migrationBuilder.DropColumn(
                name: "KichThuocFile",
                table: "TuLieu");

            migrationBuilder.DropColumn(
                name: "LoaiTuLieu",
                table: "TuLieu");

            migrationBuilder.DropColumn(
                name: "NguoiTaoId",
                table: "TuLieu");

            migrationBuilder.DropColumn(
                name: "TenFileGoc",
                table: "TuLieu");

            migrationBuilder.DropColumn(
                name: "DiaChiNguoiToGiac",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "DonViXacMinh",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "LyDoDinhChi",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "NguonTin",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "NoiXayRa",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "SoCCCD",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "SoQuyetDinh",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "ThuDoan",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "Tinh",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "ToiDanh",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "Xa",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "PhanLoai",
                table: "ThietHaiTaiSan");

            migrationBuilder.DropColumn(
                name: "BienPhapNganChan",
                table: "DoiTuongCaNhan");

            migrationBuilder.DropColumn(
                name: "DoanThe",
                table: "DoiTuongCaNhan");

            migrationBuilder.DropColumn(
                name: "KetQuaXuLy",
                table: "DoiTuongCaNhan");

            migrationBuilder.DropColumn(
                name: "NgayCap",
                table: "DoiTuongCaNhan");

            migrationBuilder.DropColumn(
                name: "NgheNghiep",
                table: "DoiTuongCaNhan");

            migrationBuilder.DropColumn(
                name: "NoiCap",
                table: "DoiTuongCaNhan");

            migrationBuilder.DropColumn(
                name: "NoiThuongTruDiaChi",
                table: "DoiTuongCaNhan");

            migrationBuilder.DropColumn(
                name: "NoiThuongTruTinh",
                table: "DoiTuongCaNhan");

            migrationBuilder.DropColumn(
                name: "NoiThuongTruXa",
                table: "DoiTuongCaNhan");

            migrationBuilder.DropColumn(
                name: "QueQuanTinh",
                table: "DoiTuongCaNhan");

            migrationBuilder.DropColumn(
                name: "QueQuanXa",
                table: "DoiTuongCaNhan");

            migrationBuilder.DropColumn(
                name: "QuocTich",
                table: "DoiTuongCaNhan");

            migrationBuilder.DropColumn(
                name: "SoCCCD",
                table: "DoiTuongCaNhan");

            migrationBuilder.DropColumn(
                name: "VienKiemSatPheChuan",
                table: "DoiTuongCaNhan");

            migrationBuilder.DropColumn(
                name: "NgaySuaXong",
                table: "DeXuatSuaVuViec");

            migrationBuilder.DropColumn(
                name: "VuViecTTXHId",
                table: "DeXuatSuaVuViec");

            migrationBuilder.DropColumn(
                name: "DonViBaoCao",
                table: "CongTacATGT");

            migrationBuilder.DropColumn(
                name: "NgayTao",
                table: "CongTacATGT");

            migrationBuilder.DropColumn(
                name: "DonViBaoCao",
                table: "CongKhaiMatPhuc");

            migrationBuilder.DropColumn(
                name: "KetQuaHoatDong",
                table: "CongKhaiMatPhuc");

            migrationBuilder.DropColumn(
                name: "NgayTao",
                table: "CongKhaiMatPhuc");

            migrationBuilder.RenameTable(
                name: "TuLieu",
                newName: "tulieu");

            migrationBuilder.RenameColumn(
                name: "VuViecChinhId",
                table: "VuViecTTXH",
                newName: "NguoiCapNhatId");

            migrationBuilder.RenameColumn(
                name: "SoLuot",
                table: "VuViecANCT",
                newName: "SoLuotKhieuKien");

            migrationBuilder.RenameColumn(
                name: "NguyenNhan",
                table: "VuViecANCT",
                newName: "NguoiCapNhatId");

            migrationBuilder.RenameColumn(
                name: "TenTuLieu",
                table: "tulieu",
                newName: "ten_tu_lieu");

            migrationBuilder.RenameColumn(
                name: "NgayTao",
                table: "tulieu",
                newName: "ngay_tao");

            migrationBuilder.RenameColumn(
                name: "MoTa",
                table: "tulieu",
                newName: "mo_ta");

            migrationBuilder.RenameColumn(
                name: "VuViecTTXHId",
                table: "tulieu",
                newName: "nguoi_tao");

            migrationBuilder.RenameColumn(
                name: "VuViecANCTId",
                table: "tulieu",
                newName: "nguoi_sua");

            migrationBuilder.RenameColumn(
                name: "TinBaoId",
                table: "tulieu",
                newName: "loai_tu_lieu_id");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "tulieu",
                newName: "tu_lieu_id");

            migrationBuilder.RenameColumn(
                name: "VuViecTTXHId",
                table: "TinBao",
                newName: "nguoi_tao");

            migrationBuilder.RenameColumn(
                name: "NgayRaQuyetDinhXuLy",
                table: "TinBao",
                newName: "ngay_tao");

            migrationBuilder.RenameColumn(
                name: "NgayPhanCong",
                table: "TinBao",
                newName: "ngay_sua");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "TinBao",
                newName: "TinBaoId");

            migrationBuilder.RenameColumn(
                name: "DienQuanLy",
                table: "DoiTuongCaNhan",
                newName: "dienquanly");

            migrationBuilder.RenameColumn(
                name: "VuViecTTXHId",
                table: "DoiTuongCaNhan",
                newName: "nguoi_tao");

            migrationBuilder.RenameColumn(
                name: "NgayRaQuyetDinh",
                table: "DoiTuongCaNhan",
                newName: "ngay_tao");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "DoiTuongCaNhan",
                newName: "DoiTuongId");

            migrationBuilder.RenameColumn(
                name: "SoTruongHopViPhamPhatHien",
                table: "CongTacATGT",
                newName: "SoViPhamNongDoCon");

            migrationBuilder.RenameColumn(
                name: "SoTruongHopViPhamNongDoCon",
                table: "CongTacATGT",
                newName: "SoViPham");

            migrationBuilder.RenameColumn(
                name: "SoTruongHopPhatTaiCho",
                table: "CongTacATGT",
                newName: "SoPhatTaiCho");

            migrationBuilder.RenameColumn(
                name: "SoTienPhat",
                table: "CongTacATGT",
                newName: "SoTienPhatViPham");

            migrationBuilder.RenameColumn(
                name: "SoLuotQuanSu",
                table: "CongTacATGT",
                newName: "SoCuocTuanTra_Xa");

            migrationBuilder.RenameColumn(
                name: "SoLuotDanQuanTuVe",
                table: "CongTacATGT",
                newName: "SoCuocTuanTra_Tinh");

            migrationBuilder.RenameColumn(
                name: "SoLuotCBCSCapXa",
                table: "CongTacATGT",
                newName: "SoCuocTuanTra_Huyen");

            migrationBuilder.RenameColumn(
                name: "SoLuotCBCSCapTinh",
                table: "CongTacATGT",
                newName: "SoCBCS_Xa");

            migrationBuilder.RenameColumn(
                name: "SoLuotBaoVeDanSo",
                table: "CongTacATGT",
                newName: "SoCBCS_Tinh");

            migrationBuilder.RenameColumn(
                name: "SoCuocCapXa",
                table: "CongTacATGT",
                newName: "SoCBCS_QuanSu");

            migrationBuilder.RenameColumn(
                name: "SoCuocCapTinh",
                table: "CongTacATGT",
                newName: "SoCBCS_Huyen");

            migrationBuilder.RenameColumn(
                name: "SoLuotQuanSu",
                table: "CongKhaiMatPhuc",
                newName: "SoCuocTuanTra_Xa");

            migrationBuilder.RenameColumn(
                name: "SoLuotLLANTTCoSo",
                table: "CongKhaiMatPhuc",
                newName: "SoCuocTuanTra_Tinh");

            migrationBuilder.RenameColumn(
                name: "SoLuotDanQuanTuVe",
                table: "CongKhaiMatPhuc",
                newName: "SoCuocTuanTra_Huyen");

            migrationBuilder.RenameColumn(
                name: "SoLuotCBCSCapXa",
                table: "CongKhaiMatPhuc",
                newName: "SoCBCS_Xa");

            migrationBuilder.RenameColumn(
                name: "SoLuotBienPhong",
                table: "CongKhaiMatPhuc",
                newName: "SoCBCS_Tinh");

            migrationBuilder.RenameColumn(
                name: "SoCuocCapXa",
                table: "CongKhaiMatPhuc",
                newName: "SoCBCS_QuanSu");

            migrationBuilder.AlterColumn<string>(
                name: "TrangThaiChuyenTinh",
                table: "VuViecTTXH",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TrangThaiBaoCao",
                table: "VuViecTTXH",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "TinhChatVuViec",
                table: "VuViecTTXH",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ThuDoan",
                table: "VuViecTTXH",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TenVuViec",
                table: "VuViecTTXH",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<bool>(
                name: "SuDungVuKhiNong",
                table: "VuViecTTXH",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NoiXayRaXa",
                table: "VuViecTTXH",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NoiXayRaTinh",
                table: "VuViecTTXH",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NoiXayRaDiaChi",
                table: "VuViecTTXH",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NhomVuViec",
                table: "VuViecTTXH",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "NguoiTaoId",
                table: "VuViecTTXH",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MaVuViec",
                table: "VuViecTTXH",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<bool>(
                name: "LienQuanCanBoCAX",
                table: "VuViecTTXH",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "KhamPha",
                table: "VuViecTTXH",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "KetQuaXuLy",
                table: "VuViecTTXH",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DonViXuLy",
                table: "VuViecTTXH",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DonViPhoiHop",
                table: "VuViecTTXH",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "DieuTraMoRong",
                table: "VuViecTTXH",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DauHieu",
                table: "VuViecTTXH",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Cap",
                table: "VuViecTTXH",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "BangNhomToiPham",
                table: "VuViecTTXH",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "trang_thai",
                table: "VuViecTTXH",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "Xa",
                table: "VuViecANCT",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TrangThaiBaoCao",
                table: "VuViecANCT",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "TinhTrangGiaiQuyet",
                table: "VuViecANCT",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Tinh",
                table: "VuViecANCT",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TenVuViec",
                table: "VuViecANCT",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "NoiDungChiTiet",
                table: "VuViecANCT",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MaVuViec",
                table: "VuViecANCT",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Cap",
                table: "VuViecANCT",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BienPhapXuLy",
                table: "VuViecANCT",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeXuatKienNghi",
                table: "VuViecANCT",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DiaChi",
                table: "VuViecANCT",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DonViXuLy",
                table: "VuViecANCT",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Huyen",
                table: "VuViecANCT",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NhomVuViec",
                table: "VuViecANCT",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "trang_thai",
                table: "VuViecANCT",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "ten_tu_lieu",
                table: "tulieu",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ngay_tao",
                table: "tulieu",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "mo_ta",
                table: "tulieu",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ban_ghi_id",
                table: "tulieu",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "bang_du_lieu",
                table: "tulieu",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ngay_sua",
                table: "tulieu",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ten_anh",
                table: "tulieu",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "trang_thai",
                table: "tulieu",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "TrangThaiChuyenVuViec",
                table: "TinBao",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "TenNguoiToGiac",
                table: "TinBao",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "QuocTich",
                table: "TinBao",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NhomToiDanh",
                table: "TinBao",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NgheNghiep",
                table: "TinBao",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "NgayTiepNhan",
                table: "TinBao",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "NgayBaoCao",
                table: "TinBao",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "MaTinBao",
                table: "TinBao",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "KetQuaXuLy",
                table: "TinBao",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<short>(
                name: "GioiTinh",
                table: "TinBao",
                type: "smallint",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Cap",
                table: "TinBao",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CanBoTiepNhan",
                table: "TinBao",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CanBoXuLy",
                table: "TinBao",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DanToc",
                table: "TinBao",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DiaChi",
                table: "TinBao",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DonViPhuTrachId",
                table: "TinBao",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DonViPhuTrachId_Xa",
                table: "TinBao",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DonViXuLy",
                table: "TinBao",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "HanXacMinh",
                table: "TinBao",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "HanhVi_KetQuaXuLyId",
                table: "TinBao",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "HanhVi_TenVuViecId",
                table: "TinBao",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<short>(
                name: "KetQuaXuLyId",
                table: "TinBao",
                type: "smallint",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LoaiVuViecId",
                table: "TinBao",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LyDoDinhChiId",
                table: "TinBao",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayCap",
                table: "TinBao",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayPhanCongGiaiQuyet",
                table: "TinBao",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayRaQuyetDinhKQXL",
                table: "TinBao",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NguonTinId",
                table: "TinBao",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NhomVuViecId",
                table: "TinBao",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NoiCap",
                table: "TinBao",
                type: "nvarchar(60)",
                maxLength: 60,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NoiDung",
                table: "TinBao",
                type: "nvarchar(max)",
                maxLength: 8000,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NoiThuongTru_HuyenId",
                table: "TinBao",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NoiThuongTru_TinhId",
                table: "TinBao",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NoiThuongTru_XaId",
                table: "TinBao",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NoiXayRaDiaChi",
                table: "TinBao",
                type: "nvarchar(600)",
                maxLength: 600,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NoiXayRaHuyenId",
                table: "TinBao",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NoiXayRaTinhId",
                table: "TinBao",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NoiXayRaXaId",
                table: "TinBao",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SoCanCuocCongDan",
                table: "TinBao",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SoQuyetDinhKQXL",
                table: "TinBao",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SoQuyetDinhPhanCong",
                table: "TinBao",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TenKhacNguoiToGiac",
                table: "TinBao",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenVuViecId",
                table: "TinBao",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ThuDoanId",
                table: "TinBao",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TonGiao",
                table: "TinBao",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VuViecId",
                table: "TinBao",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "XuLyHanhChinh",
                table: "TinBao",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "nguoi_sua",
                table: "TinBao",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "trang_thai",
                table: "TinBao",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<int>(
                name: "VuViecTTXHId",
                table: "ThietHaiTaiSan",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LoaiTaiSan",
                table: "ThietHaiTaiSan",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "GhiChu",
                table: "ThietHaiTaiSan",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ngay_sua",
                table: "ThietHaiTaiSan",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ngay_tao",
                table: "ThietHaiTaiSan",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "trang_thai",
                table: "ThietHaiTaiSan",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "HoTen",
                table: "DoiTuongCaNhan",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "GioiTinh",
                table: "DoiTuongCaNhan",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<short>(
                name: "dienquanly",
                table: "DoiTuongCaNhan",
                type: "smallint",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "CoTienAnTienSu",
                table: "DoiTuongCaNhan",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "CoSuDungMaTuy",
                table: "DoiTuongCaNhan",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AddColumn<string>(
                name: "DiaChiThuongTru",
                table: "DoiTuongCaNhan",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DoanTheId",
                table: "DoiTuongCaNhan",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayCapCMT",
                table: "DoiTuongCaNhan",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NgheNghiepId",
                table: "DoiTuongCaNhan",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NoiCapCMT",
                table: "DoiTuongCaNhan",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NoiThuongTru_HuyenId",
                table: "DoiTuongCaNhan",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NoiThuongTru_TinhId",
                table: "DoiTuongCaNhan",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NoiThuongTru_XaId",
                table: "DoiTuongCaNhan",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "QueQuan_HuyenId",
                table: "DoiTuongCaNhan",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "QueQuan_TinhId",
                table: "DoiTuongCaNhan",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "QueQuan_XaId",
                table: "DoiTuongCaNhan",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "QuocTichId",
                table: "DoiTuongCaNhan",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SoCMT",
                table: "DoiTuongCaNhan",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<short>(
                name: "ToiDanh_HanhVi",
                table: "DoiTuongCaNhan",
                type: "smallint",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ngay_sua",
                table: "DoiTuongCaNhan",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "nguoi_sua",
                table: "DoiTuongCaNhan",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "trang_thai",
                table: "DoiTuongCaNhan",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "TrangThai",
                table: "DeXuatSuaVuViec",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "NoiDungCanSua",
                table: "DeXuatSuaVuViec",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "LyDoTuChoi",
                table: "DeXuatSuaVuViec",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "GiaiTrinhLyDo",
                table: "DeXuatSuaVuViec",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "trang_thai",
                table: "DeXuatSuaVuViec",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "Cap",
                table: "CongTacATGT",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DonViXuLyId",
                table: "CongTacATGT",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SoCBCS_BaoVeDanPho",
                table: "CongTacATGT",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SoCBCS_DanQuanTuVe",
                table: "CongTacATGT",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "ngay_sua",
                table: "CongTacATGT",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ngay_tao",
                table: "CongTacATGT",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "trang_thai",
                table: "CongTacATGT",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "Cap",
                table: "CongKhaiMatPhuc",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DonViXuLyId",
                table: "CongKhaiMatPhuc",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "KetQuaKhac",
                table: "CongKhaiMatPhuc",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SoCBCS_BaoVeDanPho",
                table: "CongKhaiMatPhuc",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SoCBCS_DanQuanTuVe",
                table: "CongKhaiMatPhuc",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SoCBCS_Huyen",
                table: "CongKhaiMatPhuc",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "ngay_sua",
                table: "CongKhaiMatPhuc",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ngay_tao",
                table: "CongKhaiMatPhuc",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "trang_thai",
                table: "CongKhaiMatPhuc",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tulieu",
                table: "tulieu",
                column: "tu_lieu_id");

            migrationBuilder.CreateTable(
                name: "BieuTinhDinhCong",
                columns: table => new
                {
                    BieuTinhDinhCongId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenBieuTinhDinhCong = table.Column<int>(type: "int", nullable: true),
                    CoLienQuanDatDai = table.Column<bool>(type: "bit", nullable: true),
                    CoLienQuanCanBoThamNhung = table.Column<bool>(type: "bit", nullable: true),
                    CoLienQuanTienLuong = table.Column<bool>(type: "bit", nullable: true),
                    CoLienQuanDoanhNghiepTrongNuoc = table.Column<bool>(type: "bit", nullable: true),
                    CoLienQuanDoanhNghiepNuocNgoai = table.Column<bool>(type: "bit", nullable: true),
                    CoLienQuanBatGiuNguoi = table.Column<bool>(type: "bit", nullable: true),
                    NoiXayRa_Xa = table.Column<int>(type: "int", nullable: true),
                    NoiXayRa_Huyen = table.Column<int>(type: "int", nullable: true),
                    NoiXayRa_Tinh = table.Column<int>(type: "int", nullable: true),
                    ThoiGianXayRa = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ThoiGianBaoCao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SoLuotKhieuKien = table.Column<short>(type: "smallint", nullable: true),
                    SoLuotNguoiThamGia = table.Column<short>(type: "smallint", nullable: true),
                    NoiDung = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DonViXuLy = table.Column<int>(type: "int", nullable: true),
                    TinhTrangGiaiQuyet = table.Column<int>(type: "int", nullable: true),
                    CoLienQuanDTTS = table.Column<bool>(type: "bit", nullable: true),
                    CoLienQuanTonGiao = table.Column<bool>(type: "bit", nullable: true),
                    CoDauHieuBiKichDong = table.Column<bool>(type: "bit", nullable: true),
                    CoLienQuanONhiemMoiTruong = table.Column<bool>(type: "bit", nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    nguoi_tao = table.Column<int>(type: "int", nullable: true),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    nguoi_sua = table.Column<int>(type: "int", nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CapKhieuKien = table.Column<short>(type: "smallint", nullable: true),
                    TapThe_CaNhan = table.Column<short>(type: "smallint", nullable: true),
                    isDraft = table.Column<bool>(type: "bit", nullable: true),
                    DonViXuLy_Xa = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BieuTinhDinhCong", x => x.BieuTinhDinhCongId);
                });

            migrationBuilder.CreateTable(
                name: "DeXuatSuaVuViecTTXH",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VuViecTTXHId = table.Column<int>(type: "int", nullable: false),
                    NoiDungCanSua = table.Column<string>(type: "nvarchar(max)", maxLength: 5000, nullable: true),
                    GiaiTrinhLyDo = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NgayDeXuat = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiDeXuatId = table.Column<int>(type: "int", nullable: true),
                    NguoiPheDuyetId = table.Column<int>(type: "int", nullable: true),
                    NgayPheDuyet = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LyDoTuChoi = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeXuatSuaVuViecTTXH", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DeXuatSuaVuViecTTXH_VuViecTTXH_VuViecTTXHId",
                        column: x => x.VuViecTTXHId,
                        principalTable: "VuViecTTXH",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "dm_donvi",
                columns: table => new
                {
                    don_vi_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ten_don_vi = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    don_vi_cha_id = table.Column<int>(type: "int", nullable: true),
                    ky_hieu_don_vi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    thu_tu_hien_thi = table.Column<int>(type: "int", nullable: true),
                    TenHienThi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    nguoi_tao = table.Column<int>(type: "int", nullable: true),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    nguoi_sua = table.Column<int>(type: "int", nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsRoot = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dm_donvi", x => x.don_vi_id);
                });

            migrationBuilder.CreateTable(
                name: "dmBienPhapNganChan",
                columns: table => new
                {
                    BienPhapNganChanId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenBienPhap = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    nguoi_tao = table.Column<int>(type: "int", nullable: true),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    nguoi_sua = table.Column<int>(type: "int", nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dmBienPhapNganChan", x => x.BienPhapNganChanId);
                });

            migrationBuilder.CreateTable(
                name: "dmBienPhapXuLy",
                columns: table => new
                {
                    BienPhapXuLyId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenBienPhap = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    nguoi_tao = table.Column<int>(type: "int", nullable: true),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    nguoi_sua = table.Column<int>(type: "int", nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dmBienPhapXuLy", x => x.BienPhapXuLyId);
                });

            migrationBuilder.CreateTable(
                name: "dmDoanThe",
                columns: table => new
                {
                    DoanTheId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenDoanThe = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    nguoi_tao = table.Column<int>(type: "int", nullable: true),
                    nguoi_sua = table.Column<int>(type: "int", nullable: true),
                    ThuTuHienThi = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dmDoanThe", x => x.DoanTheId);
                });

            migrationBuilder.CreateTable(
                name: "dmHanhViViPham",
                columns: table => new
                {
                    HanhViViPhamId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenHanhViViPham = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    LinhVucHanhChinhId = table.Column<int>(type: "int", nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    nguoi_tao = table.Column<int>(type: "int", nullable: true),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    nguoi_sua = table.Column<int>(type: "int", nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ThuTuHienThi = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dmHanhViViPham", x => x.HanhViViPhamId);
                });

            migrationBuilder.CreateTable(
                name: "dmHuyen",
                columns: table => new
                {
                    HuyenId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TinhId = table.Column<int>(type: "int", nullable: true),
                    TenHuyen = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    nguoi_tao = table.Column<int>(type: "int", nullable: true),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    nguoi_sua = table.Column<int>(type: "int", nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dmHuyen", x => x.HuyenId);
                });

            migrationBuilder.CreateTable(
                name: "dmKetQuaXuLyDoiTuong",
                columns: table => new
                {
                    KetQuaXuLyId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenKetQuaXuLy = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    CaNhan = table.Column<short>(type: "smallint", nullable: true),
                    KetQuaXuLyChaId = table.Column<int>(type: "int", nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    nguoi_tao = table.Column<int>(type: "int", nullable: true),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    nguoi_sua = table.Column<int>(type: "int", nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ThuTuHienThi = table.Column<int>(type: "int", nullable: true),
                    ToChuc = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dmKetQuaXuLyDoiTuong", x => x.KetQuaXuLyId);
                });

            migrationBuilder.CreateTable(
                name: "dmKetQuaXuLyVuViec",
                columns: table => new
                {
                    KetQuaXuLyId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenKetQuaXuLy = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    nguoi_tao = table.Column<int>(type: "int", nullable: true),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    nguoi_sua = table.Column<int>(type: "int", nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dmKetQuaXuLyVuViec", x => x.KetQuaXuLyId);
                });

            migrationBuilder.CreateTable(
                name: "dmLinhVucViPhamHanhChinh",
                columns: table => new
                {
                    LinhVucViPhamHanhChinhId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLinhVucViPhamHanhChinh = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    LinhVucViPhamHanhChinhChaId = table.Column<int>(type: "int", nullable: true),
                    ThuTuHienThi = table.Column<int>(type: "int", nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    nguoi_tao = table.Column<int>(type: "int", nullable: true),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    nguoi_sua = table.Column<int>(type: "int", nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TenThongKe = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dmLinhVucViPhamHanhChinh", x => x.LinhVucViPhamHanhChinhId);
                });

            migrationBuilder.CreateTable(
                name: "dmLoaiHinhCoSo",
                columns: table => new
                {
                    LoaiHinhCoSoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLoaiHinhCoSo = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    nguoi_tao = table.Column<int>(type: "int", nullable: true),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    nguoi_sua = table.Column<int>(type: "int", nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ThuTuHienThi = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dmLoaiHinhCoSo", x => x.LoaiHinhCoSoId);
                });

            migrationBuilder.CreateTable(
                name: "dmLoaiTaiSan",
                columns: table => new
                {
                    LoaiTaiSanId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenTaiSan = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    DonViTinh = table.Column<int>(type: "int", nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    nguoi_tao = table.Column<int>(type: "int", nullable: true),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    nguoi_sua = table.Column<int>(type: "int", nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TaiSan_HienVat = table.Column<short>(type: "smallint", nullable: true),
                    isDefault = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dmLoaiTaiSan", x => x.LoaiTaiSanId);
                });

            migrationBuilder.CreateTable(
                name: "dmLoaiVuViec",
                columns: table => new
                {
                    LoaiVuViecId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLoaiVuViec = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    NhomVuViecId = table.Column<int>(type: "int", nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    nguoi_tao = table.Column<int>(type: "int", nullable: true),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    nguoi_sua = table.Column<int>(type: "int", nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dmLoaiVuViec", x => x.LoaiVuViecId);
                });

            migrationBuilder.CreateTable(
                name: "dmLyDoDinhChi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLyDo = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    nguoi_tao = table.Column<int>(type: "int", nullable: true),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    nguoi_sua = table.Column<int>(type: "int", nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dmLyDoDinhChi", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "dmNgheNghiep",
                columns: table => new
                {
                    NgheNghiepId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenNgheNghiep = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    nguoi_tao = table.Column<int>(type: "int", nullable: true),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    nguoi_sua = table.Column<int>(type: "int", nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dmNgheNghiep", x => x.NgheNghiepId);
                });

            migrationBuilder.CreateTable(
                name: "dmNguonTin",
                columns: table => new
                {
                    NguonTinId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenNguonTin = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    nguoi_tao = table.Column<int>(type: "int", nullable: true),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    nguoi_sua = table.Column<int>(type: "int", nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dmNguonTin", x => x.NguonTinId);
                });

            migrationBuilder.CreateTable(
                name: "dmNguyenNhanChayNo",
                columns: table => new
                {
                    NguyenNhanId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenNguyenNhan = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    nguoi_tao = table.Column<int>(type: "int", nullable: true),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    nguoi_sua = table.Column<int>(type: "int", nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ThuTuHienThi = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dmNguyenNhanChayNo", x => x.NguyenNhanId);
                });

            migrationBuilder.CreateTable(
                name: "dmNguyenNhanTaiNan",
                columns: table => new
                {
                    NguyenNhanTaiNanId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenNguyenNhanTaiNan = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    nguoi_tao = table.Column<int>(type: "int", nullable: true),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    nguoi_sua = table.Column<int>(type: "int", nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ThuTuHienThi = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dmNguyenNhanTaiNan", x => x.NguyenNhanTaiNanId);
                });

            migrationBuilder.CreateTable(
                name: "dmNhomVuViec",
                columns: table => new
                {
                    NhomVuViecId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenNhom = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    nguoi_tao = table.Column<int>(type: "int", nullable: true),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    nguoi_sua = table.Column<int>(type: "int", nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ThuTuHienThi = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dmNhomVuViec", x => x.NhomVuViecId);
                });

            migrationBuilder.CreateTable(
                name: "dmPhuongTienGiaoThong",
                columns: table => new
                {
                    PhuongTienId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenPhuongTien = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    nguoi_tao = table.Column<int>(type: "int", nullable: true),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    nguoi_sua = table.Column<int>(type: "int", nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dmPhuongTienGiaoThong", x => x.PhuongTienId);
                });

            migrationBuilder.CreateTable(
                name: "dmQuocTich",
                columns: table => new
                {
                    QuocTichId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenQuocTich = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    nguoi_tao = table.Column<int>(type: "int", nullable: true),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    nguoi_sua = table.Column<int>(type: "int", nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dmQuocTich", x => x.QuocTichId);
                });

            migrationBuilder.CreateTable(
                name: "dmTenVuViec",
                columns: table => new
                {
                    TenVuViecId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenVuViec = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    NhomVuViecId = table.Column<int>(type: "int", nullable: true),
                    TenVuViecChaId = table.Column<int>(type: "int", nullable: true),
                    ThuTuHienThi = table.Column<int>(type: "int", nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    nguoi_tao = table.Column<int>(type: "int", nullable: true),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    nguoi_sua = table.Column<int>(type: "int", nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TenToiDanh = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    Dieu = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    isToiDanh = table.Column<short>(type: "smallint", nullable: true),
                    isTenVuViec = table.Column<short>(type: "smallint", nullable: true),
                    TenToiDanh_KhongDieu = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    isTenTinBao = table.Column<short>(type: "smallint", nullable: true),
                    TenVuViecId_old = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dmTenVuViec", x => x.TenVuViecId);
                });

            migrationBuilder.CreateTable(
                name: "dmThuDoan",
                columns: table => new
                {
                    ThuDoanId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenThuDoan = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    ThuTuHienThi = table.Column<int>(type: "int", nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    nguoi_tao = table.Column<int>(type: "int", nullable: true),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    nguoi_sua = table.Column<int>(type: "int", nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dmThuDoan", x => x.ThuDoanId);
                });

            migrationBuilder.CreateTable(
                name: "dmTinh",
                columns: table => new
                {
                    TinhId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenTinh = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    nguoi_tao = table.Column<int>(type: "int", nullable: true),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    nguoi_sua = table.Column<int>(type: "int", nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dmTinh", x => x.TinhId);
                });

            migrationBuilder.CreateTable(
                name: "dmTinhChatTaiNan",
                columns: table => new
                {
                    TinhChatId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenTinhChat = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    nguoi_tao = table.Column<int>(type: "int", nullable: true),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    nguoi_sua = table.Column<int>(type: "int", nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ThuTuHienThi = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dmTinhChatTaiNan", x => x.TinhChatId);
                });

            migrationBuilder.CreateTable(
                name: "dmTinhTrangThietHaiVeNguoi",
                columns: table => new
                {
                    TinhTrangId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenTinhTrang = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    isDefault = table.Column<short>(type: "smallint", nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    nguoi_tao = table.Column<int>(type: "int", nullable: true),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    nguoi_sua = table.Column<int>(type: "int", nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dmTinhTrangThietHaiVeNguoi", x => x.TinhTrangId);
                });

            migrationBuilder.CreateTable(
                name: "dmToiDanh",
                columns: table => new
                {
                    ToiDanhId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DieuLuat = table.Column<int>(type: "int", nullable: true),
                    TenToiDanh = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    nguoi_tao = table.Column<int>(type: "int", nullable: true),
                    nguoi_sua = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dmToiDanh", x => x.ToiDanhId);
                });

            migrationBuilder.CreateTable(
                name: "dmTruongHopBat",
                columns: table => new
                {
                    TruongHopBatId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenTruongHopBat = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    nguoi_tao = table.Column<int>(type: "int", nullable: true),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    nguoi_sua = table.Column<int>(type: "int", nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dmTruongHopBat", x => x.TruongHopBatId);
                });

            migrationBuilder.CreateTable(
                name: "dmXa",
                columns: table => new
                {
                    XaId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TinhId = table.Column<int>(type: "int", nullable: true),
                    TenXa = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    nguoi_tao = table.Column<int>(type: "int", nullable: true),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    nguoi_sua = table.Column<int>(type: "int", nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dmXa", x => x.XaId);
                });

            migrationBuilder.CreateTable(
                name: "DoiTuongPhapNhanThuongMai",
                columns: table => new
                {
                    DoiTuongId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DiaChiTruSo = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    MaSoThue = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CoLienQuanYeuToNuocNgoai = table.Column<bool>(type: "bit", nullable: true),
                    ToChucHayPhapNhan = table.Column<short>(type: "smallint", nullable: true),
                    TenToChuc = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    nguoi_tao = table.Column<int>(type: "int", nullable: true),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    nguoi_sua = table.Column<int>(type: "int", nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoiTuongPhapNhanThuongMai", x => x.DoiTuongId);
                });

            migrationBuilder.CreateTable(
                name: "DoiTuongTTXH",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VuViecTTXHId = table.Column<int>(type: "int", nullable: false),
                    HoTen = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    NgaySinh = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GioiTinh = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SoCMT = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    DiaChiThuongTru = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    KetQuaXuLy = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoiTuongTTXH", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DoiTuongTTXH_VuViecTTXH_VuViecTTXHId",
                        column: x => x.VuViecTTXHId,
                        principalTable: "VuViecTTXH",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "KQCTAnToanGiaoThong",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DonViXuLyId = table.Column<int>(type: "int", nullable: true),
                    NgayBaoCao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SoCuoc_Tinh = table.Column<int>(type: "int", nullable: false),
                    SoCuoc_Huyen = table.Column<int>(type: "int", nullable: false),
                    SoCuoc_Xa = table.Column<int>(type: "int", nullable: false),
                    SoLuotCBCS_Tinh = table.Column<int>(type: "int", nullable: false),
                    SoLuotCBCS_Huyen = table.Column<int>(type: "int", nullable: false),
                    SoLuotCBCS_Xa = table.Column<int>(type: "int", nullable: false),
                    SoLuot_QuanSu = table.Column<int>(type: "int", nullable: false),
                    SoLuot_DanQuanTuVe = table.Column<int>(type: "int", nullable: false),
                    SoLuot_BaoVeDanPho = table.Column<int>(type: "int", nullable: false),
                    SoViPham = table.Column<int>(type: "int", nullable: false),
                    SoPhatTaiCho = table.Column<int>(type: "int", nullable: false),
                    SoTienPhatViPham = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SoViPhamNongDoCon = table.Column<int>(type: "int", nullable: false),
                    SoTienPhatNongDoCon = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    KetQuaKhac = table.Column<string>(type: "nvarchar(max)", maxLength: 5000, nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    nguoi_tao = table.Column<int>(type: "int", nullable: true),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    nguoi_sua = table.Column<int>(type: "int", nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KQCTAnToanGiaoThong", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "KQCTCongKhaiMatPhuc",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DonViXuLyId = table.Column<int>(type: "int", nullable: true),
                    NgayBaoCao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SoCuoc_Tinh = table.Column<int>(type: "int", nullable: false),
                    SoCuoc_Huyen = table.Column<int>(type: "int", nullable: false),
                    SoCuoc_Xa = table.Column<int>(type: "int", nullable: false),
                    SoLuotCBCS_Tinh = table.Column<int>(type: "int", nullable: false),
                    SoLuotCBCS_Huyen = table.Column<int>(type: "int", nullable: false),
                    SoLuotCBCS_Xa = table.Column<int>(type: "int", nullable: false),
                    SoLuot_QuanSu = table.Column<int>(type: "int", nullable: false),
                    SoLuot_DanQuanTuVe = table.Column<int>(type: "int", nullable: false),
                    SoLuot_BaoVeDanPho = table.Column<int>(type: "int", nullable: false),
                    KetQua = table.Column<string>(type: "nvarchar(max)", maxLength: 5000, nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    nguoi_tao = table.Column<int>(type: "int", nullable: true),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    nguoi_sua = table.Column<int>(type: "int", nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SoLuot_LucLuongBienPhong = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KQCTCongKhaiMatPhuc", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "NhatKyBaoCaoTinBao",
                columns: table => new
                {
                    NhatKyId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TinBaoId = table.Column<int>(type: "int", nullable: true),
                    KetQuaXuLyTinBao = table.Column<int>(type: "int", nullable: true),
                    NgayBaoCao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    nguoi_tao = table.Column<int>(type: "int", nullable: true),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    nguoi_sua = table.Column<int>(type: "int", nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NhatKyBaoCaoTinBao", x => x.NhatKyId);
                    table.ForeignKey(
                        name: "FK_NhatKyBaoCaoTinBao_TinBao_TinBaoId",
                        column: x => x.TinBaoId,
                        principalTable: "TinBao",
                        principalColumn: "TinBaoId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ThietHaiVeNguoi",
                columns: table => new
                {
                    NguoiThietHaiId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VuViecId = table.Column<int>(type: "int", nullable: true),
                    HoTen = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    NgaySinh = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NoiThuongTru_DiaChi = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    NoiThuongTru_XaId = table.Column<int>(type: "int", nullable: true),
                    NoiThuongTru_HuyenId = table.Column<int>(type: "int", nullable: true),
                    NoiThuongTru_TinhId = table.Column<int>(type: "int", nullable: true),
                    TinhTrang = table.Column<int>(type: "int", nullable: true),
                    NguyenNhan = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    SoCMT = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    NoiCapCMT = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    NgayCapCMT = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GioiTinh = table.Column<short>(type: "smallint", nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    nguoi_tao = table.Column<int>(type: "int", nullable: true),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    nguoi_sua = table.Column<int>(type: "int", nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThietHaiVeNguoi", x => x.NguoiThietHaiId);
                });

            migrationBuilder.CreateTable(
                name: "ThuHoi",
                columns: table => new
                {
                    ThuHoiId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VuViecId = table.Column<int>(type: "int", nullable: true),
                    NgayThuHoi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NguoiThuHoi = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    DonViThuHoiId = table.Column<int>(type: "int", nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    nguoi_tao = table.Column<int>(type: "int", nullable: true),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    nguoi_sua = table.Column<int>(type: "int", nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ThuHoi_ThuGiu = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThuHoi", x => x.ThuHoiId);
                });

            migrationBuilder.CreateTable(
                name: "TinBao_DinhChiXacMinh",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TinBaoId = table.Column<int>(type: "int", nullable: true),
                    NgayQuyetDinhPH = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SoQuyetDinhPH = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    LyDoDinhChiId = table.Column<int>(type: "int", nullable: true),
                    SoQuyetDinhDVXL = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    LanDinhChi = table.Column<short>(type: "smallint", nullable: true),
                    DonViXuLyId = table.Column<int>(type: "int", nullable: true),
                    HanXacMinh = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NgayQuyetDinhDinhChi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NgayQuyetDinhDVXL = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SoQuyetDinhDinhChi = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    nguoi_tao = table.Column<int>(type: "int", nullable: true),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    nguoi_sua = table.Column<int>(type: "int", nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TinBao_DinhChiXacMinh", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TinBao_DinhChiXacMinh_TinBao_TinBaoId",
                        column: x => x.TinBaoId,
                        principalTable: "TinBao",
                        principalColumn: "TinBaoId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TuLieuANCT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VuViecANCTId = table.Column<int>(type: "int", nullable: false),
                    TenTuLieu = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    DuongDanFile = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    LoaiFile = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TuLieuANCT", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TuLieuANCT_VuViecANCT_VuViecANCTId",
                        column: x => x.VuViecANCTId,
                        principalTable: "VuViecANCT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TuLieuTinBao",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TinBaoId = table.Column<int>(type: "int", nullable: false),
                    TenTuLieu = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    DuongDanFile = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    LoaiFile = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TuLieuTinBao", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TuLieuTinBao_TinBao_TinBaoId",
                        column: x => x.TinBaoId,
                        principalTable: "TinBao",
                        principalColumn: "TinBaoId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VuViec",
                columns: table => new
                {
                    VuViecId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenVuViecId = table.Column<int>(type: "int", nullable: true),
                    ThoiGianXayRa = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ThoiGianBaoCao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ThoiGianKhamPha = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NoiDung = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BienPhapXuLyBanDau = table.Column<int>(type: "int", nullable: true),
                    DonViXuLy = table.Column<int>(type: "int", nullable: true),
                    KetQuaXuLyId = table.Column<int>(type: "int", nullable: true),
                    NoiXayRa_XaId = table.Column<int>(type: "int", nullable: true),
                    NoiXayRa_HuyenId = table.Column<int>(type: "int", nullable: true),
                    NoiXayRa_TinhId = table.Column<int>(type: "int", nullable: true),
                    DiaChiNoiXayRa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ThietHai = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SoBangNhomBiTrietPha = table.Column<int>(type: "int", nullable: false),
                    CoDieuTraMoRong = table.Column<bool>(type: "bit", nullable: false),
                    CoSuDungVuKhiNong = table.Column<bool>(type: "bit", nullable: false),
                    DienTichRungBiChay = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LoaiHinhCoSoId = table.Column<int>(type: "int", nullable: true),
                    NguyenNhanChayNoId = table.Column<int>(type: "int", nullable: true),
                    PCCCCoThamGia = table.Column<bool>(type: "bit", nullable: false),
                    SoLuotCanBoThamGia = table.Column<int>(type: "int", nullable: false),
                    SoLuotPhuongTienHuyDong = table.Column<int>(type: "int", nullable: false),
                    SoNguoiDuocCuu = table.Column<int>(type: "int", nullable: false),
                    TaiSanDuocCuu = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CoLienQuanDenCBCA = table.Column<bool>(type: "bit", nullable: false),
                    SoCBCSBiChet = table.Column<int>(type: "int", nullable: false),
                    SoCBCSBiThuong = table.Column<int>(type: "int", nullable: false),
                    TinhChatTaiNanId = table.Column<int>(type: "int", nullable: true),
                    NguyenNhanTaiNanId = table.Column<int>(type: "int", nullable: true),
                    SoThiTheTimDuoc = table.Column<int>(type: "int", nullable: false),
                    ToiDanh_HanhVi = table.Column<int>(type: "int", nullable: false),
                    NhomVuViecId = table.Column<int>(type: "int", nullable: true),
                    CoBangNhom = table.Column<bool>(type: "bit", nullable: false),
                    DonViChuyenXuLy = table.Column<int>(type: "int", nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    nguoi_tao = table.Column<int>(type: "int", nullable: true),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    nguoi_sua = table.Column<int>(type: "int", nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DaKhamPha = table.Column<bool>(type: "bit", nullable: false),
                    NgayRaQuyetDinhKQXL = table.Column<DateTime>(type: "datetime2", nullable: true),
                    VuViecChaId = table.Column<int>(type: "int", nullable: true),
                    DaHetThoiHieuTNHS = table.Column<bool>(type: "bit", nullable: false),
                    LoaiDuongGiaoThong = table.Column<int>(type: "int", nullable: true),
                    LoaiChayNoCuuNan = table.Column<int>(type: "int", nullable: true),
                    isDraft = table.Column<bool>(type: "bit", nullable: false),
                    LoaiVuViecId = table.Column<int>(type: "int", nullable: true),
                    ThuDoanId = table.Column<int>(type: "int", nullable: true),
                    BienPhapDaThucHien = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DuBaoDienBien = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChuTruongBienPhap = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeXuatKienNghi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TinBaoId = table.Column<int>(type: "int", nullable: true),
                    DonViXuLy_Xa = table.Column<int>(type: "int", nullable: true),
                    HiemNghiChuyenAn = table.Column<short>(type: "smallint", nullable: true),
                    BiSo = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VuViec", x => x.VuViecId);
                    table.ForeignKey(
                        name: "FK_VuViec_VuViec_VuViecChaId",
                        column: x => x.VuViecChaId,
                        principalTable: "VuViec",
                        principalColumn: "VuViecId");
                });

            migrationBuilder.CreateTable(
                name: "VuViec_DoiTuongCaNhan",
                columns: table => new
                {
                    DoiTuongVuViecId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VuViecId = table.Column<int>(type: "int", nullable: true),
                    DoiTuongId = table.Column<int>(type: "int", nullable: true),
                    BienPhapNganChanId = table.Column<int>(type: "int", nullable: true),
                    TruongHopBatId = table.Column<int>(type: "int", nullable: true),
                    KetQuaXuLyId = table.Column<int>(type: "int", nullable: true),
                    TongTienPhat = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    NgayRaQuyetDinh = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CoThuocBangNhom = table.Column<bool>(type: "bit", nullable: true),
                    VKSPheChuan = table.Column<bool>(type: "bit", nullable: true),
                    ToiDanh_HanhVi = table.Column<short>(type: "smallint", nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    nguoi_tao = table.Column<int>(type: "int", nullable: true),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    nguoi_sua = table.Column<int>(type: "int", nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SoLuongGiayPhepBiTichThu = table.Column<int>(type: "int", nullable: true),
                    LinhVucViPhamHanhChinhId = table.Column<int>(type: "int", nullable: true),
                    SoLuongPhuongTienBiTichThu = table.Column<int>(type: "int", nullable: true),
                    CoBPXLBS_TuocGiayPhep = table.Column<bool>(type: "bit", nullable: true),
                    CoBPXLBS_TrucXuat = table.Column<bool>(type: "bit", nullable: true),
                    CoBPXLBS_TichThuPhuongTien = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VuViec_DoiTuongCaNhan", x => x.DoiTuongVuViecId);
                });

            migrationBuilder.CreateTable(
                name: "VuViec_DonViDongXuLy",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VuViecId = table.Column<int>(type: "int", nullable: true),
                    DonViId = table.Column<int>(type: "int", nullable: true),
                    TinhChat = table.Column<short>(type: "smallint", nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    nguoi_tao = table.Column<int>(type: "int", nullable: true),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    nguoi_sua = table.Column<int>(type: "int", nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VuViec_DonViDongXuLy", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "LichSuChinhSuaVuViec",
                columns: table => new
                {
                    LichSuChinhSuaId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BanGhiId = table.Column<int>(type: "int", nullable: true),
                    DonViXuLy = table.Column<int>(type: "int", nullable: true),
                    BangDuLieu = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    NoiDungChinhSua = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    NoiDungChinhSuaThucHien = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    LyDoChinhSua = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    LyDoKhongChoChinhSua = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    nguoi_tao = table.Column<int>(type: "int", nullable: true),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    nguoi_sua = table.Column<int>(type: "int", nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true),
                    VuViecId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LichSuChinhSuaVuViec", x => x.LichSuChinhSuaId);
                    table.ForeignKey(
                        name: "FK_LichSuChinhSuaVuViec_VuViec_VuViecId",
                        column: x => x.VuViecId,
                        principalTable: "VuViec",
                        principalColumn: "VuViecId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "NhatKyBaoCaoVuViec",
                columns: table => new
                {
                    NhatKyId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VuViecId = table.Column<int>(type: "int", nullable: true),
                    KetQuaXuLyVuViec = table.Column<int>(type: "int", nullable: true),
                    NgayBaoCao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    trang_thai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    nguoi_tao = table.Column<int>(type: "int", nullable: true),
                    ngay_tao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    nguoi_sua = table.Column<int>(type: "int", nullable: true),
                    ngay_sua = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NhatKyBaoCaoVuViec", x => x.NhatKyId);
                    table.ForeignKey(
                        name: "FK_NhatKyBaoCaoVuViec_VuViec_VuViecId",
                        column: x => x.VuViecId,
                        principalTable: "VuViec",
                        principalColumn: "VuViecId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DeXuatSuaVuViecTTXH_VuViecTTXHId",
                table: "DeXuatSuaVuViecTTXH",
                column: "VuViecTTXHId");

            migrationBuilder.CreateIndex(
                name: "IX_DoiTuongTTXH_VuViecTTXHId",
                table: "DoiTuongTTXH",
                column: "VuViecTTXHId");

            migrationBuilder.CreateIndex(
                name: "IX_LichSuChinhSuaVuViec_VuViecId",
                table: "LichSuChinhSuaVuViec",
                column: "VuViecId");

            migrationBuilder.CreateIndex(
                name: "IX_NhatKyBaoCaoTinBao_TinBaoId",
                table: "NhatKyBaoCaoTinBao",
                column: "TinBaoId");

            migrationBuilder.CreateIndex(
                name: "IX_NhatKyBaoCaoVuViec_VuViecId",
                table: "NhatKyBaoCaoVuViec",
                column: "VuViecId");

            migrationBuilder.CreateIndex(
                name: "IX_TinBao_DinhChiXacMinh_TinBaoId",
                table: "TinBao_DinhChiXacMinh",
                column: "TinBaoId");

            migrationBuilder.CreateIndex(
                name: "IX_TuLieuANCT_VuViecANCTId",
                table: "TuLieuANCT",
                column: "VuViecANCTId");

            migrationBuilder.CreateIndex(
                name: "IX_TuLieuTinBao_TinBaoId",
                table: "TuLieuTinBao",
                column: "TinBaoId");

            migrationBuilder.CreateIndex(
                name: "IX_VuViec_VuViecChaId",
                table: "VuViec",
                column: "VuViecChaId");

            migrationBuilder.AddForeignKey(
                name: "FK_DeXuatSuaVuViec_VuViecANCT_VuViecANCTId",
                table: "DeXuatSuaVuViec",
                column: "VuViecANCTId",
                principalTable: "VuViecANCT",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_ThietHaiTaiSan_VuViecTTXH_VuViecTTXHId",
                table: "ThietHaiTaiSan",
                column: "VuViecTTXHId",
                principalTable: "VuViecTTXH",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DeXuatSuaVuViec_VuViecANCT_VuViecANCTId",
                table: "DeXuatSuaVuViec");

            migrationBuilder.DropForeignKey(
                name: "FK_ThietHaiTaiSan_VuViecTTXH_VuViecTTXHId",
                table: "ThietHaiTaiSan");

            migrationBuilder.DropTable(
                name: "BieuTinhDinhCong");

            migrationBuilder.DropTable(
                name: "DeXuatSuaVuViecTTXH");

            migrationBuilder.DropTable(
                name: "dm_donvi");

            migrationBuilder.DropTable(
                name: "dmBienPhapNganChan");

            migrationBuilder.DropTable(
                name: "dmBienPhapXuLy");

            migrationBuilder.DropTable(
                name: "dmDoanThe");

            migrationBuilder.DropTable(
                name: "dmHanhViViPham");

            migrationBuilder.DropTable(
                name: "dmHuyen");

            migrationBuilder.DropTable(
                name: "dmKetQuaXuLyDoiTuong");

            migrationBuilder.DropTable(
                name: "dmKetQuaXuLyVuViec");

            migrationBuilder.DropTable(
                name: "dmLinhVucViPhamHanhChinh");

            migrationBuilder.DropTable(
                name: "dmLoaiHinhCoSo");

            migrationBuilder.DropTable(
                name: "dmLoaiTaiSan");

            migrationBuilder.DropTable(
                name: "dmLoaiVuViec");

            migrationBuilder.DropTable(
                name: "dmLyDoDinhChi");

            migrationBuilder.DropTable(
                name: "dmNgheNghiep");

            migrationBuilder.DropTable(
                name: "dmNguonTin");

            migrationBuilder.DropTable(
                name: "dmNguyenNhanChayNo");

            migrationBuilder.DropTable(
                name: "dmNguyenNhanTaiNan");

            migrationBuilder.DropTable(
                name: "dmNhomVuViec");

            migrationBuilder.DropTable(
                name: "dmPhuongTienGiaoThong");

            migrationBuilder.DropTable(
                name: "dmQuocTich");

            migrationBuilder.DropTable(
                name: "dmTenVuViec");

            migrationBuilder.DropTable(
                name: "dmThuDoan");

            migrationBuilder.DropTable(
                name: "dmTinh");

            migrationBuilder.DropTable(
                name: "dmTinhChatTaiNan");

            migrationBuilder.DropTable(
                name: "dmTinhTrangThietHaiVeNguoi");

            migrationBuilder.DropTable(
                name: "dmToiDanh");

            migrationBuilder.DropTable(
                name: "dmTruongHopBat");

            migrationBuilder.DropTable(
                name: "dmXa");

            migrationBuilder.DropTable(
                name: "DoiTuongPhapNhanThuongMai");

            migrationBuilder.DropTable(
                name: "DoiTuongTTXH");

            migrationBuilder.DropTable(
                name: "KQCTAnToanGiaoThong");

            migrationBuilder.DropTable(
                name: "KQCTCongKhaiMatPhuc");

            migrationBuilder.DropTable(
                name: "LichSuChinhSuaVuViec");

            migrationBuilder.DropTable(
                name: "NhatKyBaoCaoTinBao");

            migrationBuilder.DropTable(
                name: "NhatKyBaoCaoVuViec");

            migrationBuilder.DropTable(
                name: "ThietHaiVeNguoi");

            migrationBuilder.DropTable(
                name: "ThuHoi");

            migrationBuilder.DropTable(
                name: "TinBao_DinhChiXacMinh");

            migrationBuilder.DropTable(
                name: "TuLieuANCT");

            migrationBuilder.DropTable(
                name: "TuLieuTinBao");

            migrationBuilder.DropTable(
                name: "VuViec_DoiTuongCaNhan");

            migrationBuilder.DropTable(
                name: "VuViec_DonViDongXuLy");

            migrationBuilder.DropTable(
                name: "VuViec");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tulieu",
                table: "tulieu");

            migrationBuilder.DropColumn(
                name: "trang_thai",
                table: "VuViecTTXH");

            migrationBuilder.DropColumn(
                name: "BienPhapXuLy",
                table: "VuViecANCT");

            migrationBuilder.DropColumn(
                name: "DeXuatKienNghi",
                table: "VuViecANCT");

            migrationBuilder.DropColumn(
                name: "DiaChi",
                table: "VuViecANCT");

            migrationBuilder.DropColumn(
                name: "DonViXuLy",
                table: "VuViecANCT");

            migrationBuilder.DropColumn(
                name: "Huyen",
                table: "VuViecANCT");

            migrationBuilder.DropColumn(
                name: "NhomVuViec",
                table: "VuViecANCT");

            migrationBuilder.DropColumn(
                name: "trang_thai",
                table: "VuViecANCT");

            migrationBuilder.DropColumn(
                name: "ban_ghi_id",
                table: "tulieu");

            migrationBuilder.DropColumn(
                name: "bang_du_lieu",
                table: "tulieu");

            migrationBuilder.DropColumn(
                name: "ngay_sua",
                table: "tulieu");

            migrationBuilder.DropColumn(
                name: "ten_anh",
                table: "tulieu");

            migrationBuilder.DropColumn(
                name: "trang_thai",
                table: "tulieu");

            migrationBuilder.DropColumn(
                name: "CanBoXuLy",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "DanToc",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "DiaChi",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "DonViPhuTrachId",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "DonViPhuTrachId_Xa",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "DonViXuLy",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "HanXacMinh",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "HanhVi_KetQuaXuLyId",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "HanhVi_TenVuViecId",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "KetQuaXuLyId",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "LoaiVuViecId",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "LyDoDinhChiId",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "NgayCap",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "NgayPhanCongGiaiQuyet",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "NgayRaQuyetDinhKQXL",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "NguonTinId",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "NhomVuViecId",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "NoiCap",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "NoiDung",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "NoiThuongTru_HuyenId",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "NoiThuongTru_TinhId",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "NoiThuongTru_XaId",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "NoiXayRaDiaChi",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "NoiXayRaHuyenId",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "NoiXayRaTinhId",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "NoiXayRaXaId",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "SoCanCuocCongDan",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "SoQuyetDinhKQXL",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "SoQuyetDinhPhanCong",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "TenKhacNguoiToGiac",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "TenVuViecId",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "ThuDoanId",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "TonGiao",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "VuViecId",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "XuLyHanhChinh",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "nguoi_sua",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "trang_thai",
                table: "TinBao");

            migrationBuilder.DropColumn(
                name: "ngay_sua",
                table: "ThietHaiTaiSan");

            migrationBuilder.DropColumn(
                name: "ngay_tao",
                table: "ThietHaiTaiSan");

            migrationBuilder.DropColumn(
                name: "trang_thai",
                table: "ThietHaiTaiSan");

            migrationBuilder.DropColumn(
                name: "DiaChiThuongTru",
                table: "DoiTuongCaNhan");

            migrationBuilder.DropColumn(
                name: "DoanTheId",
                table: "DoiTuongCaNhan");

            migrationBuilder.DropColumn(
                name: "NgayCapCMT",
                table: "DoiTuongCaNhan");

            migrationBuilder.DropColumn(
                name: "NgheNghiepId",
                table: "DoiTuongCaNhan");

            migrationBuilder.DropColumn(
                name: "NoiCapCMT",
                table: "DoiTuongCaNhan");

            migrationBuilder.DropColumn(
                name: "NoiThuongTru_HuyenId",
                table: "DoiTuongCaNhan");

            migrationBuilder.DropColumn(
                name: "NoiThuongTru_TinhId",
                table: "DoiTuongCaNhan");

            migrationBuilder.DropColumn(
                name: "NoiThuongTru_XaId",
                table: "DoiTuongCaNhan");

            migrationBuilder.DropColumn(
                name: "QueQuan_HuyenId",
                table: "DoiTuongCaNhan");

            migrationBuilder.DropColumn(
                name: "QueQuan_TinhId",
                table: "DoiTuongCaNhan");

            migrationBuilder.DropColumn(
                name: "QueQuan_XaId",
                table: "DoiTuongCaNhan");

            migrationBuilder.DropColumn(
                name: "QuocTichId",
                table: "DoiTuongCaNhan");

            migrationBuilder.DropColumn(
                name: "SoCMT",
                table: "DoiTuongCaNhan");

            migrationBuilder.DropColumn(
                name: "ToiDanh_HanhVi",
                table: "DoiTuongCaNhan");

            migrationBuilder.DropColumn(
                name: "ngay_sua",
                table: "DoiTuongCaNhan");

            migrationBuilder.DropColumn(
                name: "nguoi_sua",
                table: "DoiTuongCaNhan");

            migrationBuilder.DropColumn(
                name: "trang_thai",
                table: "DoiTuongCaNhan");

            migrationBuilder.DropColumn(
                name: "trang_thai",
                table: "DeXuatSuaVuViec");

            migrationBuilder.DropColumn(
                name: "DonViXuLyId",
                table: "CongTacATGT");

            migrationBuilder.DropColumn(
                name: "SoCBCS_BaoVeDanPho",
                table: "CongTacATGT");

            migrationBuilder.DropColumn(
                name: "SoCBCS_DanQuanTuVe",
                table: "CongTacATGT");

            migrationBuilder.DropColumn(
                name: "ngay_sua",
                table: "CongTacATGT");

            migrationBuilder.DropColumn(
                name: "ngay_tao",
                table: "CongTacATGT");

            migrationBuilder.DropColumn(
                name: "trang_thai",
                table: "CongTacATGT");

            migrationBuilder.DropColumn(
                name: "DonViXuLyId",
                table: "CongKhaiMatPhuc");

            migrationBuilder.DropColumn(
                name: "KetQuaKhac",
                table: "CongKhaiMatPhuc");

            migrationBuilder.DropColumn(
                name: "SoCBCS_BaoVeDanPho",
                table: "CongKhaiMatPhuc");

            migrationBuilder.DropColumn(
                name: "SoCBCS_DanQuanTuVe",
                table: "CongKhaiMatPhuc");

            migrationBuilder.DropColumn(
                name: "SoCBCS_Huyen",
                table: "CongKhaiMatPhuc");

            migrationBuilder.DropColumn(
                name: "ngay_sua",
                table: "CongKhaiMatPhuc");

            migrationBuilder.DropColumn(
                name: "ngay_tao",
                table: "CongKhaiMatPhuc");

            migrationBuilder.DropColumn(
                name: "trang_thai",
                table: "CongKhaiMatPhuc");

            migrationBuilder.RenameTable(
                name: "tulieu",
                newName: "TuLieu");

            migrationBuilder.RenameColumn(
                name: "NguoiCapNhatId",
                table: "VuViecTTXH",
                newName: "VuViecChinhId");

            migrationBuilder.RenameColumn(
                name: "SoLuotKhieuKien",
                table: "VuViecANCT",
                newName: "SoLuot");

            migrationBuilder.RenameColumn(
                name: "NguoiCapNhatId",
                table: "VuViecANCT",
                newName: "NguyenNhan");

            migrationBuilder.RenameColumn(
                name: "ten_tu_lieu",
                table: "TuLieu",
                newName: "TenTuLieu");

            migrationBuilder.RenameColumn(
                name: "ngay_tao",
                table: "TuLieu",
                newName: "NgayTao");

            migrationBuilder.RenameColumn(
                name: "mo_ta",
                table: "TuLieu",
                newName: "MoTa");

            migrationBuilder.RenameColumn(
                name: "nguoi_tao",
                table: "TuLieu",
                newName: "VuViecTTXHId");

            migrationBuilder.RenameColumn(
                name: "nguoi_sua",
                table: "TuLieu",
                newName: "VuViecANCTId");

            migrationBuilder.RenameColumn(
                name: "loai_tu_lieu_id",
                table: "TuLieu",
                newName: "TinBaoId");

            migrationBuilder.RenameColumn(
                name: "tu_lieu_id",
                table: "TuLieu",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "nguoi_tao",
                table: "TinBao",
                newName: "VuViecTTXHId");

            migrationBuilder.RenameColumn(
                name: "ngay_tao",
                table: "TinBao",
                newName: "NgayRaQuyetDinhXuLy");

            migrationBuilder.RenameColumn(
                name: "ngay_sua",
                table: "TinBao",
                newName: "NgayPhanCong");

            migrationBuilder.RenameColumn(
                name: "TinBaoId",
                table: "TinBao",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "dienquanly",
                table: "DoiTuongCaNhan",
                newName: "DienQuanLy");

            migrationBuilder.RenameColumn(
                name: "nguoi_tao",
                table: "DoiTuongCaNhan",
                newName: "VuViecTTXHId");

            migrationBuilder.RenameColumn(
                name: "ngay_tao",
                table: "DoiTuongCaNhan",
                newName: "NgayRaQuyetDinh");

            migrationBuilder.RenameColumn(
                name: "DoiTuongId",
                table: "DoiTuongCaNhan",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "SoViPhamNongDoCon",
                table: "CongTacATGT",
                newName: "SoTruongHopViPhamPhatHien");

            migrationBuilder.RenameColumn(
                name: "SoViPham",
                table: "CongTacATGT",
                newName: "SoTruongHopViPhamNongDoCon");

            migrationBuilder.RenameColumn(
                name: "SoTienPhatViPham",
                table: "CongTacATGT",
                newName: "SoTienPhat");

            migrationBuilder.RenameColumn(
                name: "SoPhatTaiCho",
                table: "CongTacATGT",
                newName: "SoTruongHopPhatTaiCho");

            migrationBuilder.RenameColumn(
                name: "SoCuocTuanTra_Xa",
                table: "CongTacATGT",
                newName: "SoLuotQuanSu");

            migrationBuilder.RenameColumn(
                name: "SoCuocTuanTra_Tinh",
                table: "CongTacATGT",
                newName: "SoLuotDanQuanTuVe");

            migrationBuilder.RenameColumn(
                name: "SoCuocTuanTra_Huyen",
                table: "CongTacATGT",
                newName: "SoLuotCBCSCapXa");

            migrationBuilder.RenameColumn(
                name: "SoCBCS_Xa",
                table: "CongTacATGT",
                newName: "SoLuotCBCSCapTinh");

            migrationBuilder.RenameColumn(
                name: "SoCBCS_Tinh",
                table: "CongTacATGT",
                newName: "SoLuotBaoVeDanSo");

            migrationBuilder.RenameColumn(
                name: "SoCBCS_QuanSu",
                table: "CongTacATGT",
                newName: "SoCuocCapXa");

            migrationBuilder.RenameColumn(
                name: "SoCBCS_Huyen",
                table: "CongTacATGT",
                newName: "SoCuocCapTinh");

            migrationBuilder.RenameColumn(
                name: "SoCuocTuanTra_Xa",
                table: "CongKhaiMatPhuc",
                newName: "SoLuotQuanSu");

            migrationBuilder.RenameColumn(
                name: "SoCuocTuanTra_Tinh",
                table: "CongKhaiMatPhuc",
                newName: "SoLuotLLANTTCoSo");

            migrationBuilder.RenameColumn(
                name: "SoCuocTuanTra_Huyen",
                table: "CongKhaiMatPhuc",
                newName: "SoLuotDanQuanTuVe");

            migrationBuilder.RenameColumn(
                name: "SoCBCS_Xa",
                table: "CongKhaiMatPhuc",
                newName: "SoLuotCBCSCapXa");

            migrationBuilder.RenameColumn(
                name: "SoCBCS_Tinh",
                table: "CongKhaiMatPhuc",
                newName: "SoLuotBienPhong");

            migrationBuilder.RenameColumn(
                name: "SoCBCS_QuanSu",
                table: "CongKhaiMatPhuc",
                newName: "SoCuocCapXa");

            migrationBuilder.AlterColumn<string>(
                name: "TrangThaiChuyenTinh",
                table: "VuViecTTXH",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TrangThaiBaoCao",
                table: "VuViecTTXH",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "TinhChatVuViec",
                table: "VuViecTTXH",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ThuDoan",
                table: "VuViecTTXH",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TenVuViec",
                table: "VuViecTTXH",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(2000)",
                oldMaxLength: 2000);

            migrationBuilder.AlterColumn<bool>(
                name: "SuDungVuKhiNong",
                table: "VuViecTTXH",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<string>(
                name: "NoiXayRaXa",
                table: "VuViecTTXH",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NoiXayRaTinh",
                table: "VuViecTTXH",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NoiXayRaDiaChi",
                table: "VuViecTTXH",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NhomVuViec",
                table: "VuViecTTXH",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NguoiTaoId",
                table: "VuViecTTXH",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MaVuViec",
                table: "VuViecTTXH",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<bool>(
                name: "LienQuanCanBoCAX",
                table: "VuViecTTXH",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "KhamPha",
                table: "VuViecTTXH",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<string>(
                name: "KetQuaXuLy",
                table: "VuViecTTXH",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DonViXuLy",
                table: "VuViecTTXH",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DonViPhoiHop",
                table: "VuViecTTXH",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "DieuTraMoRong",
                table: "VuViecTTXH",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<string>(
                name: "DauHieu",
                table: "VuViecTTXH",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Cap",
                table: "VuViecTTXH",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "BangNhomToiPham",
                table: "VuViecTTXH",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AddColumn<string>(
                name: "BiSo",
                table: "VuViecTTXH",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BienPhapXuLyBanDau",
                table: "VuViecTTXH",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "HiemNghiChuyenAn",
                table: "VuViecTTXH",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "LaVuViecChinh",
                table: "VuViecTTXH",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "Xa",
                table: "VuViecANCT",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TrangThaiBaoCao",
                table: "VuViecANCT",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "TinhTrangGiaiQuyet",
                table: "VuViecANCT",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Tinh",
                table: "VuViecANCT",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TenVuViec",
                table: "VuViecANCT",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(2000)",
                oldMaxLength: 2000);

            migrationBuilder.AlterColumn<string>(
                name: "NoiDungChiTiet",
                table: "VuViecANCT",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MaVuViec",
                table: "VuViecANCT",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Cap",
                table: "VuViecANCT",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "DauHieuBiKichDong",
                table: "VuViecANCT",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "DonViBaoCao",
                table: "VuViecANCT",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "LienQuanBatGiuTraiPhapLuat",
                table: "VuViecANCT",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "LienQuanCanBoThamNhung",
                table: "VuViecANCT",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "LienQuanDanTocThieuSo",
                table: "VuViecANCT",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "LienQuanDatDai",
                table: "VuViecANCT",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "LienQuanDnNuocNgoai",
                table: "VuViecANCT",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "LienQuanDnTrongNuoc",
                table: "VuViecANCT",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "LienQuanONhiemMoiTruong",
                table: "VuViecANCT",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "LienQuanTienLuong",
                table: "VuViecANCT",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "LienQuanTonGiao",
                table: "VuViecANCT",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "TenTuLieu",
                table: "TuLieu",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "NgayTao",
                table: "TuLieu",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MoTa",
                table: "TuLieu",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DuongDanFile",
                table: "TuLieu",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<long>(
                name: "KichThuocFile",
                table: "TuLieu",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<string>(
                name: "LoaiTuLieu",
                table: "TuLieu",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NguoiTaoId",
                table: "TuLieu",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TenFileGoc",
                table: "TuLieu",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TrangThaiChuyenVuViec",
                table: "TinBao",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TenNguoiToGiac",
                table: "TinBao",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "QuocTich",
                table: "TinBao",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NhomToiDanh",
                table: "TinBao",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NgheNghiep",
                table: "TinBao",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "NgayTiepNhan",
                table: "TinBao",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "NgayBaoCao",
                table: "TinBao",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MaTinBao",
                table: "TinBao",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "KetQuaXuLy",
                table: "TinBao",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "GioiTinh",
                table: "TinBao",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(short),
                oldType: "smallint",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Cap",
                table: "TinBao",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CanBoTiepNhan",
                table: "TinBao",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DiaChiNguoiToGiac",
                table: "TinBao",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DonViXacMinh",
                table: "TinBao",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LyDoDinhChi",
                table: "TinBao",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NguonTin",
                table: "TinBao",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NoiXayRa",
                table: "TinBao",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SoCCCD",
                table: "TinBao",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SoQuyetDinh",
                table: "TinBao",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ThuDoan",
                table: "TinBao",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Tinh",
                table: "TinBao",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ToiDanh",
                table: "TinBao",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Xa",
                table: "TinBao",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "VuViecTTXHId",
                table: "ThietHaiTaiSan",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "LoaiTaiSan",
                table: "ThietHaiTaiSan",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "GhiChu",
                table: "ThietHaiTaiSan",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhanLoai",
                table: "ThietHaiTaiSan",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "DienQuanLy",
                table: "DoiTuongCaNhan",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(short),
                oldType: "smallint",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HoTen",
                table: "DoiTuongCaNhan",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "GioiTinh",
                table: "DoiTuongCaNhan",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "CoTienAnTienSu",
                table: "DoiTuongCaNhan",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "CoSuDungMaTuy",
                table: "DoiTuongCaNhan",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BienPhapNganChan",
                table: "DoiTuongCaNhan",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DoanThe",
                table: "DoiTuongCaNhan",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "KetQuaXuLy",
                table: "DoiTuongCaNhan",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NgayCap",
                table: "DoiTuongCaNhan",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NgheNghiep",
                table: "DoiTuongCaNhan",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NoiCap",
                table: "DoiTuongCaNhan",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NoiThuongTruDiaChi",
                table: "DoiTuongCaNhan",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NoiThuongTruTinh",
                table: "DoiTuongCaNhan",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NoiThuongTruXa",
                table: "DoiTuongCaNhan",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "QueQuanTinh",
                table: "DoiTuongCaNhan",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "QueQuanXa",
                table: "DoiTuongCaNhan",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "QuocTich",
                table: "DoiTuongCaNhan",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SoCCCD",
                table: "DoiTuongCaNhan",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "VienKiemSatPheChuan",
                table: "DoiTuongCaNhan",
                type: "bit",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TrangThai",
                table: "DeXuatSuaVuViec",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "NoiDungCanSua",
                table: "DeXuatSuaVuViec",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldMaxLength: 5000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LyDoTuChoi",
                table: "DeXuatSuaVuViec",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "GiaiTrinhLyDo",
                table: "DeXuatSuaVuViec",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NgaySuaXong",
                table: "DeXuatSuaVuViec",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VuViecTTXHId",
                table: "DeXuatSuaVuViec",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Cap",
                table: "CongTacATGT",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DonViBaoCao",
                table: "CongTacATGT",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayTao",
                table: "CongTacATGT",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AlterColumn<string>(
                name: "Cap",
                table: "CongKhaiMatPhuc",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DonViBaoCao",
                table: "CongKhaiMatPhuc",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "KetQuaHoatDong",
                table: "CongKhaiMatPhuc",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayTao",
                table: "CongKhaiMatPhuc",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddPrimaryKey(
                name: "PK_TuLieu",
                table: "TuLieu",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "DoiTuongToChuc",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VuViecTTXHId = table.Column<int>(type: "int", nullable: true),
                    DiaChiTruSo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KetQuaXuLy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LienQuanNuocNgoai = table.Column<bool>(type: "bit", nullable: false),
                    LoaiToChuc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaSoThue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayRaQuyetDinh = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TenToChuc = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoiTuongToChuc", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DoiTuongToChuc_VuViecTTXH_VuViecTTXHId",
                        column: x => x.VuViecTTXHId,
                        principalTable: "VuViecTTXH",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_TuLieu_TinBaoId",
                table: "TuLieu",
                column: "TinBaoId");

            migrationBuilder.CreateIndex(
                name: "IX_TuLieu_VuViecANCTId",
                table: "TuLieu",
                column: "VuViecANCTId");

            migrationBuilder.CreateIndex(
                name: "IX_TuLieu_VuViecTTXHId",
                table: "TuLieu",
                column: "VuViecTTXHId");

            migrationBuilder.CreateIndex(
                name: "IX_DoiTuongCaNhan_VuViecTTXHId",
                table: "DoiTuongCaNhan",
                column: "VuViecTTXHId");

            migrationBuilder.CreateIndex(
                name: "IX_DeXuatSuaVuViec_VuViecTTXHId",
                table: "DeXuatSuaVuViec",
                column: "VuViecTTXHId");

            migrationBuilder.CreateIndex(
                name: "IX_DoiTuongToChuc_VuViecTTXHId",
                table: "DoiTuongToChuc",
                column: "VuViecTTXHId");

            migrationBuilder.AddForeignKey(
                name: "FK_DeXuatSuaVuViec_VuViecANCT_VuViecANCTId",
                table: "DeXuatSuaVuViec",
                column: "VuViecANCTId",
                principalTable: "VuViecANCT",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DeXuatSuaVuViec_VuViecTTXH_VuViecTTXHId",
                table: "DeXuatSuaVuViec",
                column: "VuViecTTXHId",
                principalTable: "VuViecTTXH",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DoiTuongCaNhan_VuViecTTXH_VuViecTTXHId",
                table: "DoiTuongCaNhan",
                column: "VuViecTTXHId",
                principalTable: "VuViecTTXH",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ThietHaiTaiSan_VuViecTTXH_VuViecTTXHId",
                table: "ThietHaiTaiSan",
                column: "VuViecTTXHId",
                principalTable: "VuViecTTXH",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TuLieu_TinBao_TinBaoId",
                table: "TuLieu",
                column: "TinBaoId",
                principalTable: "TinBao",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TuLieu_VuViecANCT_VuViecANCTId",
                table: "TuLieu",
                column: "VuViecANCTId",
                principalTable: "VuViecANCT",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TuLieu_VuViecTTXH_VuViecTTXHId",
                table: "TuLieu",
                column: "VuViecTTXHId",
                principalTable: "VuViecTTXH",
                principalColumn: "Id");
        }
    }
}
