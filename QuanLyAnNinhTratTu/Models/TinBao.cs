using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyAnNinhTratTu.Models
{
    [Table("TinBao")]
    public class TinBao
    {
        [Key]
        public int TinBaoId { get; set; }

        /// <summary>Alias của TinBaoId để đồng nhất với các controller mới</summary>
        [NotMapped]
        public int Id => TinBaoId;

        [StringLength(50)]
        public string? MaTinBao { get; set; }

        public int? DonViPhuTrachId { get; set; }
        public int? NhomVuViecId { get; set; }
        public int? TenVuViecId { get; set; }
        public DateTime? NgayTiepNhan { get; set; }
        public int? NguonTinId { get; set; }

        [StringLength(100)]
        public string? TenNguoiToGiac { get; set; }

        public short? GioiTinh { get; set; }

        [StringLength(100)]
        public string? TenKhacNguoiToGiac { get; set; }

        public DateTime? NgaySinh { get; set; }
        public int? QuocTich { get; set; }

        [StringLength(40)]
        public string? DanToc { get; set; }

        [StringLength(2000)]
        public string? TonGiao { get; set; }

        [StringLength(100)]
        public string? NgheNghiep { get; set; }

        [StringLength(50)]
        public string? SoCanCuocCongDan { get; set; }

        public DateTime? NgayCap { get; set; }

        [StringLength(60)]
        public string? NoiCap { get; set; }

        [StringLength(100)]
        public string? DiaChi { get; set; }

        public int? NoiThuongTru_XaId { get; set; }
        public int? NoiThuongTru_HuyenId { get; set; }
        public int? NoiThuongTru_TinhId { get; set; }

        [StringLength(8000)]
        public string? NoiDung { get; set; }

        [StringLength(8000)]
        public string? NoiDungTinBao { get; set; }

        public int? DonViXuLy { get; set; }
        public DateTime? NgayPhanCongGiaiQuyet { get; set; }

        [StringLength(30)]
        public string? SoQuyetDinhPhanCong { get; set; }

        public short? KetQuaXuLyId { get; set; }

        [StringLength(500)]
        public string? KetQuaXuLy { get; set; }

        public DateTime? NgayRaQuyetDinhKQXL { get; set; }

        [StringLength(30)]
        public string? SoQuyetDinhKQXL { get; set; }

        public int? LyDoDinhChiId { get; set; }
        public DateTime? HanXacMinh { get; set; }
        public DateTime? NgayBaoCao { get; set; }
        public int? CanBoXuLy { get; set; }

        [StringLength(20)]
        public string trang_thai { get; set; } = "active";

        public int? nguoi_tao { get; set; }
        public DateTime? ngay_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public DateTime? ngay_sua { get; set; }

        [StringLength(600)]
        public string? NoiXayRaDiaChi { get; set; }

        public int? NoiXayRaXaId { get; set; }
        public int? NoiXayRaHuyenId { get; set; }
        public int? NoiXayRaTinhId { get; set; }

        [StringLength(100)]
        public string? CanBoTiepNhan { get; set; }

        public DateTime? ThoiGianXayRa { get; set; }
        public bool? XuLyHanhChinh { get; set; }
        public int? HanhVi_TenVuViecId { get; set; }
        public int? HanhVi_KetQuaXuLyId { get; set; }
        public int? ThuDoanId { get; set; }
        public int? VuViecId { get; set; }
        public int? DonViPhuTrachId_Xa { get; set; }

        // Properties cho TinBaoController v2
        public string? NguoiTaoId { get; set; }
        public DateTime NgayTao { get; set; } = DateTime.Now;
        public DateTime NgayCapNhat { get; set; } = DateTime.Now;

        [StringLength(10)]
        public string? Cap { get; set; }

        [StringLength(50)]
        public string? TrangThaiChuyenVuViec { get; set; }

        // Nhóm tội danh (để hiển thị)
        [StringLength(500)]
        public string? NhomToiDanh { get; set; }

        // Nơi xảy ra tổng hợp (alias để hiển thị)
        [NotMapped]
        public string? NoiXayRa => string.IsNullOrEmpty(NoiXayRaDiaChi)
            ? null
            : NoiXayRaDiaChi;


        // Navigation
        public virtual ICollection<NhatKyBaoCaoTinBao> NhatKyBaoCaos { get; set; } = new List<NhatKyBaoCaoTinBao>();
        public virtual ICollection<TinBao_DinhChiXacMinh> DinhChiXacMinhs { get; set; } = new List<TinBao_DinhChiXacMinh>();
        public virtual ICollection<TuLieuTinBao> TuLieus { get; set; } = new List<TuLieuTinBao>();
    }

    [Table("TuLieuTinBao")]
    public class TuLieuTinBao
    {
        [Key]
        public int Id { get; set; }

        public int TinBaoId { get; set; }

        [StringLength(2000)]
        public string? TenTuLieu { get; set; }

        [StringLength(2000)]
        public string? DuongDanFile { get; set; }

        [StringLength(100)]
        public string? LoaiFile { get; set; }

        [StringLength(20)]
        public string trang_thai { get; set; } = "active";

        [ForeignKey("TinBaoId")]
        public virtual TinBao? TinBao { get; set; }
    }
}
