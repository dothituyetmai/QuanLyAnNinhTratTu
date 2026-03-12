using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using QuanLyAnNinhTratTu.Models;

namespace QuanLyAnNinhTratTu.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // ============ NGHIỆP VỤ CHÍNH ============
        public DbSet<VuViec> VuViecs { get; set; }
        // === MODULE TTXH ===
        public DbSet<VuViecTTXH> VuViecTTXHs { get; set; }
        public DbSet<DoiTuongTTXH> DoiTuongTTXHs { get; set; }
        public DbSet<ThietHaiTaiSan> ThietHaiTaiSans { get; set; }
        public DbSet<DeXuatSuaVuViecTTXH> DeXuatSuaVuViecTTXHs { get; set; }
        // === MODULE ANCT ===
        public DbSet<VuViecANCT> VuViecANCTs { get; set; }
        public DbSet<TuLieuANCT> TuLieuANCTs { get; set; }
        public DbSet<DeXuatSuaVuViec> DeXuatSuaVuViecs { get; set; }
        // === CÔNG TÁC KHÁC ===
        public DbSet<TinBao> TinBaos { get; set; }
        public DbSet<TuLieuTinBao> TuLieuTinBaos { get; set; }
        public DbSet<BieuTinhDinhCong> BieuTinhDinhCongs { get; set; }
        public DbSet<DoiTuongCaNhan> DoiTuongCaNhans { get; set; }
        public DbSet<DoiTuongPhapNhanThuongMai> DoiTuongPhapNhanThuongMais { get; set; }
        public DbSet<LichSuChinhSuaVuViec> LichSuChinhSuaVuViecs { get; set; }
        public DbSet<NhatKyBaoCaoVuViec> NhatKyBaoCaoVuViecs { get; set; }
        public DbSet<NhatKyBaoCaoTinBao> NhatKyBaoCaoTinBaos { get; set; }
        public DbSet<TinBao_DinhChiXacMinh> TinBao_DinhChiXacMinhs { get; set; }
        public DbSet<ThietHaiVeNguoi> ThietHaiVeNguois { get; set; }
        public DbSet<ThuHoi> ThuHois { get; set; }
        public DbSet<KQCTAnToanGiaoThong> KQCTAnToanGiaoThongs { get; set; }
        public DbSet<KQCTCongKhaiMatPhuc> KQCTCongKhaiMatPhucs { get; set; }
        public DbSet<VuViec_DoiTuongCaNhan> VuViec_DoiTuongCaNhans { get; set; }
        public DbSet<VuViec_DonViDongXuLy> VuViec_DonViDongXuLys { get; set; }
        public DbSet<TuLieu> TuLieus { get; set; }

        // ============ DANH MỤC ĐỊA LÝ ============
        public DbSet<DmTinh> DmTinhs { get; set; }
        public DbSet<DmHuyen> DmHuyens { get; set; }
        public DbSet<DmXa> DmXas { get; set; }

        // ============ DANH MỤC VỤ VIỆC ============
        public DbSet<DmNhomVuViec> DmNhomVuViecs { get; set; }
        public DbSet<DmTenVuViec> DmTenVuViecs { get; set; }

        // ============ DANH MỤC NGHIỆP VỤ ============
        public DbSet<DmToiDanh> DmToiDanhs { get; set; }
        public DbSet<DmHanhViViPham> DmHanhViViPhams { get; set; }
        public DbSet<DmBienPhapNganChan> DmBienPhapNganChans { get; set; }
        public DbSet<DmBienPhapXuLy> DmBienPhapXuLys { get; set; }
        public DbSet<DmKetQuaXuLyVuViec> DmKetQuaXuLyVuViecs { get; set; }
        public DbSet<DmKetQuaXuLyDoiTuong> DmKetQuaXuLyDoiTuongs { get; set; }
        public DbSet<DmNguonTin> DmNguonTins { get; set; }
        public DbSet<DmLyDoDinhChi> DmLyDoDinhChis { get; set; }
        public DbSet<DmThuDoan> DmThuDoans { get; set; }
        public DbSet<DmTruongHopBat> DmTruongHopBats { get; set; }
        public DbSet<DmPhuongTienGiaoThong> DmPhuongTienGiaoThongs { get; set; }
        public DbSet<DmLoaiTaiSan> DmLoaiTaiSans { get; set; }
        public DbSet<DmLinhVucViPhamHanhChinh> DmLinhVucViPhamHanhChinhs { get; set; }

        // ============ DANH MỤC ĐỐI TƯỢNG - XÃ HỘI ============
        public DbSet<DmNgheNghiep> DmNgheNghieps { get; set; }
        public DbSet<DmQuocTich> DmQuocTichs { get; set; }
        public DbSet<DmDoanThe> DmDoanThes { get; set; }
        public DbSet<DmNguyenNhanChayNo> DmNguyenNhanChayNos { get; set; }
        public DbSet<DmNguyenNhanTaiNan> DmNguyenNhanTaiNans { get; set; }
        public DbSet<DmTinhChatTaiNan> DmTinhChatTaiNans { get; set; }
        public DbSet<DmLoaiHinhCoSo> DmLoaiHinhCoSos { get; set; }
        public DbSet<DmTinhTrangThietHaiVeNguoi> DmTinhTrangThietHaiVeNguois { get; set; }

        // ============ DANH MỤC HỆ THỐNG ============
        public DbSet<DmDonVi> DmDonVis { get; set; }
        public DbSet<DmLoaiTuLieu> DmLoaiTuLieus { get; set; }
        public DbSet<DmDonViTinh> DmDonViTinhs { get; set; }

        // ============ NHẬT KÝ HỆ THốNG ============
        public DbSet<AuditLog> AuditLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Decimal precision cho các bảng chính
            builder.Entity<VuViec>()
                .Property(v => v.ThietHai)
                .HasColumnType("decimal(18,2)");

            builder.Entity<VuViec>()
                .Property(v => v.DienTichRungBiChay)
                .HasColumnType("decimal(18,2)");

            builder.Entity<VuViec>()
                .Property(v => v.TaiSanDuocCuu)
                .HasColumnType("decimal(18,2)");

            builder.Entity<KQCTAnToanGiaoThong>()
                .Property(k => k.SoTienPhatViPham)
                .HasColumnType("decimal(18,2)");

            builder.Entity<KQCTAnToanGiaoThong>()
                .Property(k => k.SoTienPhatNongDoCon)
                .HasColumnType("decimal(18,2)");

            // Self-referencing VuViec
            builder.Entity<VuViec>()
                .HasOne<VuViec>()
                .WithMany()
                .HasForeignKey(v => v.VuViecChaId)
                .OnDelete(DeleteBehavior.NoAction);

            // VuViec -> NhatKyBaoCaoVuViec
            builder.Entity<NhatKyBaoCaoVuViec>()
                .HasOne(n => n.VuViec)
                .WithMany(v => v.NhatKyBaoCaos)
                .HasForeignKey(n => n.VuViecId)
                .OnDelete(DeleteBehavior.Cascade);

            // VuViec -> LichSuChinhSua
            builder.Entity<LichSuChinhSuaVuViec>()
                .HasOne(l => l.VuViec)
                .WithMany(v => v.LichSuChinhSuas)
                .HasForeignKey(l => l.VuViecId)
                .OnDelete(DeleteBehavior.Cascade);

            // === VuViecTTXH relationships ===
            builder.Entity<DoiTuongTTXH>()
                .HasOne(d => d.VuViecTTXH)
                .WithMany(v => v.DoiTuongCaNhans)
                .HasForeignKey(d => d.VuViecTTXHId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<ThietHaiTaiSan>()
                .HasOne(t => t.VuViecTTXH)
                .WithMany(v => v.ThietHaiTaiSans)
                .HasForeignKey(t => t.VuViecTTXHId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<DeXuatSuaVuViecTTXH>()
                .HasOne(d => d.VuViecTTXH)
                .WithMany(v => v.DeXuatSuas)
                .HasForeignKey(d => d.VuViecTTXHId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<VuViecTTXH>()
                .HasMany(v => v.DanhSachThietHai)
                .WithOne()
                .HasForeignKey(t => t.VuViecId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<VuViecTTXH>()
                .HasMany(v => v.DanhSachThuHoi)
                .WithOne()
                .HasForeignKey(t => t.VuViecId)
                .OnDelete(DeleteBehavior.Cascade);

            // === VuViecANCT relationships ===
            builder.Entity<TuLieuANCT>()
                .HasOne(t => t.VuViecANCT)
                .WithMany(v => v.TuLieus)
                .HasForeignKey(t => t.VuViecANCTId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<DeXuatSuaVuViec>()
                .HasOne(d => d.VuViecANCT)
                .WithMany(v => v.DeXuatSuas)
                .HasForeignKey(d => d.VuViecANCTId)
                .OnDelete(DeleteBehavior.SetNull)
                .IsRequired(false);



            // TinBao -> NhatKyBaoCaoTinBao
            builder.Entity<NhatKyBaoCaoTinBao>()
                .HasOne(n => n.TinBao)
                .WithMany(t => t.NhatKyBaoCaos)
                .HasForeignKey(n => n.TinBaoId)
                .OnDelete(DeleteBehavior.Cascade);

            // TinBao -> DinhChiXacMinh
            builder.Entity<TinBao_DinhChiXacMinh>()
                .HasOne(d => d.TinBao)
                .WithMany(t => t.DinhChiXacMinhs)
                .HasForeignKey(d => d.TinBaoId)
                .OnDelete(DeleteBehavior.Cascade);

            // ============ INDEX TỐI Ưu HIỆU SUẤT ============
            // Index cho bảng VuViecTTXH
            builder.Entity<VuViecTTXH>()
                .HasIndex(v => v.ThoiGianXayRa)
                .HasDatabaseName("IX_VuViecTTXH_ThoiGianXayRa");
            builder.Entity<VuViecTTXH>()
                .HasIndex(v => v.DonViXuLy)
                .HasDatabaseName("IX_VuViecTTXH_DonViXuLy");
            builder.Entity<VuViecTTXH>()
                .HasIndex(v => v.trang_thai)
                .HasDatabaseName("IX_VuViecTTXH_TrangThai");

            // Index cho bảng VuViecANCT
            builder.Entity<VuViecANCT>()
                .HasIndex(v => v.ThoiGianXayRa)
                .HasDatabaseName("IX_VuViecANCT_ThoiGianXayRa");
            builder.Entity<VuViecANCT>()
                .HasIndex(v => v.DonViXuLy)
                .HasDatabaseName("IX_VuViecANCT_DonViXuLy");

            // Index cho AuditLog
            builder.Entity<AuditLog>()
                .HasIndex(a => a.ThoiGian)
                .HasDatabaseName("IX_AuditLog_ThoiGian");
            builder.Entity<AuditLog>()
                .HasIndex(a => a.UserId)
                .HasDatabaseName("IX_AuditLog_UserId");
            builder.Entity<AuditLog>()
                .HasIndex(a => a.HanhDong)
                .HasDatabaseName("IX_AuditLog_HanhDong");
        }
    }
}
