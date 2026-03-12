using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyAnNinhTratTu.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    HoTen = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DonVi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Cap = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaDonVi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CongKhaiMatPhuc",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DonViBaoCao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Cap = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayBaoCao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SoCuocCapXa = table.Column<int>(type: "int", nullable: false),
                    SoLuotCBCSCapXa = table.Column<int>(type: "int", nullable: false),
                    SoLuotQuanSu = table.Column<int>(type: "int", nullable: false),
                    SoLuotDanQuanTuVe = table.Column<int>(type: "int", nullable: false),
                    SoLuotLLANTTCoSo = table.Column<int>(type: "int", nullable: false),
                    SoLuotBienPhong = table.Column<int>(type: "int", nullable: false),
                    KetQuaHoatDong = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NguoiTaoId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false)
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
                    DonViBaoCao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Cap = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayBaoCao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SoCuocCapTinh = table.Column<int>(type: "int", nullable: false),
                    SoCuocCapXa = table.Column<int>(type: "int", nullable: false),
                    SoLuotCBCSCapTinh = table.Column<int>(type: "int", nullable: false),
                    SoLuotCBCSCapXa = table.Column<int>(type: "int", nullable: false),
                    SoLuotQuanSu = table.Column<int>(type: "int", nullable: false),
                    SoLuotDanQuanTuVe = table.Column<int>(type: "int", nullable: false),
                    SoLuotBaoVeDanSo = table.Column<int>(type: "int", nullable: false),
                    SoTruongHopViPhamPhatHien = table.Column<int>(type: "int", nullable: false),
                    SoTruongHopPhatTaiCho = table.Column<int>(type: "int", nullable: false),
                    SoTienPhat = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SoTruongHopViPhamNongDoCon = table.Column<int>(type: "int", nullable: false),
                    SoTienPhatNongDoCon = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    KetQuaKhac = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NguoiTaoId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CongTacATGT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TinBao",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaTinBao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NhomToiDanh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ToiDanh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ThoiGianXayRa = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NgayBaoCao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CanBoTiepNhan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayTiepNhan = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ThuDoan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NguonTin = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NoiXayRa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Tinh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Xa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NoiDungTinBao = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenNguoiToGiac = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GioiTinh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgaySinh = table.Column<DateTime>(type: "datetime2", nullable: true),
                    QuocTich = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgheNghiep = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SoCCCD = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DiaChiNguoiToGiac = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DonViXacMinh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayPhanCong = table.Column<DateTime>(type: "datetime2", nullable: true),
                    KetQuaXuLy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayRaQuyetDinhXuLy = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SoQuyetDinh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LyDoDinhChi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TrangThaiChuyenVuViec = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VuViecTTXHId = table.Column<int>(type: "int", nullable: true),
                    NguoiTaoId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Cap = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TinBao", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VuViecANCT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaVuViec = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TenVuViec = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TinhTrangGiaiQuyet = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Tinh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Xa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ThoiGianXayRa = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SoLuot = table.Column<int>(type: "int", nullable: false),
                    SoLuotNguoiThamGia = table.Column<int>(type: "int", nullable: false),
                    NgayTiepNhan = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DonViBaoCao = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LienQuanDatDai = table.Column<bool>(type: "bit", nullable: false),
                    LienQuanCanBoThamNhung = table.Column<bool>(type: "bit", nullable: false),
                    LienQuanTienLuong = table.Column<bool>(type: "bit", nullable: false),
                    LienQuanDnTrongNuoc = table.Column<bool>(type: "bit", nullable: false),
                    LienQuanDnNuocNgoai = table.Column<bool>(type: "bit", nullable: false),
                    LienQuanBatGiuTraiPhapLuat = table.Column<bool>(type: "bit", nullable: false),
                    LienQuanDanTocThieuSo = table.Column<bool>(type: "bit", nullable: false),
                    LienQuanTonGiao = table.Column<bool>(type: "bit", nullable: false),
                    DauHieuBiKichDong = table.Column<bool>(type: "bit", nullable: false),
                    LienQuanONhiemMoiTruong = table.Column<bool>(type: "bit", nullable: false),
                    NoiDungChiTiet = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NguyenNhan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TrangThaiBaoCao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NguoiTaoId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Cap = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VuViecANCT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VuViecTTXH",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaVuViec = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NhomVuViec = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TenVuViec = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DauHieu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayTiepNhan = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ThoiGianXayRa = table.Column<DateTime>(type: "datetime2", nullable: true),
                    HiemNghiChuyenAn = table.Column<bool>(type: "bit", nullable: true),
                    BiSo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TinhChatVuViec = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NoiXayRaTinh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NoiXayRaXa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NoiXayRaDiaChi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ThuDoan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BienPhapXuLyBanDau = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TongThietHai = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SuDungVuKhiNong = table.Column<bool>(type: "bit", nullable: true),
                    DieuTraMoRong = table.Column<bool>(type: "bit", nullable: true),
                    BangNhomToiPham = table.Column<bool>(type: "bit", nullable: true),
                    DonViXuLy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DonViPhoiHop = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KhamPha = table.Column<bool>(type: "bit", nullable: true),
                    LienQuanCanBoCAX = table.Column<bool>(type: "bit", nullable: true),
                    KetQuaXuLy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NoiDungChiTiet = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BienPhapDaThucHien = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DuBaoKhaNangDienBien = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChuTruongBienPhap = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeXuatKienNghi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TrangThaiBaoCao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TrongBaoCaoNgay = table.Column<bool>(type: "bit", nullable: false),
                    TrangThaiChuyenTinh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VuViecChinhId = table.Column<int>(type: "int", nullable: true),
                    LaVuViecChinh = table.Column<bool>(type: "bit", nullable: false),
                    NguoiTaoId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Cap = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VuViecTTXH", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DeXuatSuaVuViec",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VuViecTTXHId = table.Column<int>(type: "int", nullable: true),
                    VuViecANCTId = table.Column<int>(type: "int", nullable: true),
                    NoiDungCanSua = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GiaiTrinhLyDo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LyDoTuChoi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NguoiDeXuatId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NguoiPheDuyetId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayDeXuat = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayPheDuyet = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NgaySuaXong = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeXuatSuaVuViec", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DeXuatSuaVuViec_VuViecANCT_VuViecANCTId",
                        column: x => x.VuViecANCTId,
                        principalTable: "VuViecANCT",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DeXuatSuaVuViec_VuViecTTXH_VuViecTTXHId",
                        column: x => x.VuViecTTXHId,
                        principalTable: "VuViecTTXH",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "DoiTuongCaNhan",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VuViecTTXHId = table.Column<int>(type: "int", nullable: true),
                    HoTen = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GioiTinh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgaySinh = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SoCCCD = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayCap = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NoiCap = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QuocTich = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DoanThe = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgheNghiep = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DienQuanLy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CoTienAnTienSu = table.Column<bool>(type: "bit", nullable: false),
                    CoSuDungMaTuy = table.Column<bool>(type: "bit", nullable: false),
                    QueQuanTinh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QueQuanXa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NoiThuongTruDiaChi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NoiThuongTruTinh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NoiThuongTruXa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BienPhapNganChan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VienKiemSatPheChuan = table.Column<bool>(type: "bit", nullable: true),
                    KetQuaXuLy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayRaQuyetDinh = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoiTuongCaNhan", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DoiTuongCaNhan_VuViecTTXH_VuViecTTXHId",
                        column: x => x.VuViecTTXHId,
                        principalTable: "VuViecTTXH",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "DoiTuongToChuc",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VuViecTTXHId = table.Column<int>(type: "int", nullable: true),
                    TenToChuc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaSoThue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DiaChiTruSo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LoaiToChuc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LienQuanNuocNgoai = table.Column<bool>(type: "bit", nullable: false),
                    KetQuaXuLy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayRaQuyetDinh = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: true)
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

            migrationBuilder.CreateTable(
                name: "ThietHaiTaiSan",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VuViecTTXHId = table.Column<int>(type: "int", nullable: true),
                    LoaiTaiSan = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SoLuong = table.Column<int>(type: "int", nullable: false),
                    GiaTri = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhanLoai = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThietHaiTaiSan", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ThietHaiTaiSan_VuViecTTXH_VuViecTTXHId",
                        column: x => x.VuViecTTXHId,
                        principalTable: "VuViecTTXH",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TuLieu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenTuLieu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LoaiTuLieu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DuongDanFile = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TenFileGoc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KichThuocFile = table.Column<long>(type: "bigint", nullable: false),
                    VuViecTTXHId = table.Column<int>(type: "int", nullable: true),
                    VuViecANCTId = table.Column<int>(type: "int", nullable: true),
                    TinBaoId = table.Column<int>(type: "int", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiTaoId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TuLieu", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TuLieu_TinBao_TinBaoId",
                        column: x => x.TinBaoId,
                        principalTable: "TinBao",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TuLieu_VuViecANCT_VuViecANCTId",
                        column: x => x.VuViecANCTId,
                        principalTable: "VuViecANCT",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TuLieu_VuViecTTXH_VuViecTTXHId",
                        column: x => x.VuViecTTXHId,
                        principalTable: "VuViecTTXH",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_DeXuatSuaVuViec_VuViecANCTId",
                table: "DeXuatSuaVuViec",
                column: "VuViecANCTId");

            migrationBuilder.CreateIndex(
                name: "IX_DeXuatSuaVuViec_VuViecTTXHId",
                table: "DeXuatSuaVuViec",
                column: "VuViecTTXHId");

            migrationBuilder.CreateIndex(
                name: "IX_DoiTuongCaNhan_VuViecTTXHId",
                table: "DoiTuongCaNhan",
                column: "VuViecTTXHId");

            migrationBuilder.CreateIndex(
                name: "IX_DoiTuongToChuc_VuViecTTXHId",
                table: "DoiTuongToChuc",
                column: "VuViecTTXHId");

            migrationBuilder.CreateIndex(
                name: "IX_ThietHaiTaiSan_VuViecTTXHId",
                table: "ThietHaiTaiSan",
                column: "VuViecTTXHId");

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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "CongKhaiMatPhuc");

            migrationBuilder.DropTable(
                name: "CongTacATGT");

            migrationBuilder.DropTable(
                name: "DeXuatSuaVuViec");

            migrationBuilder.DropTable(
                name: "DoiTuongCaNhan");

            migrationBuilder.DropTable(
                name: "DoiTuongToChuc");

            migrationBuilder.DropTable(
                name: "ThietHaiTaiSan");

            migrationBuilder.DropTable(
                name: "TuLieu");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "TinBao");

            migrationBuilder.DropTable(
                name: "VuViecANCT");

            migrationBuilder.DropTable(
                name: "VuViecTTXH");
        }
    }
}
