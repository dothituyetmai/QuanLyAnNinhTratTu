using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyAnNinhTratTu.Models
{
    // ============================================================
    // MODULE VỤ VIỆC AN NINH CHÍNH TRỊ (ANCT)
    // ============================================================

    [Table("VuViecANCT")]
    public class VuViecANCT
    {
        [Key]
        public int Id { get; set; }

        [StringLength(50)]
        public string MaVuViec { get; set; } = string.Empty;

        [Required]
        [StringLength(2000)]
        public string TenVuViec { get; set; } = string.Empty;

        public DateTime NgayTiepNhan { get; set; } = DateTime.Now;
        public DateTime? ThoiGianXayRa { get; set; }

        [StringLength(500)]
        public string? NhomVuViec { get; set; }

        [StringLength(2000)]
        public string? NoiDungChiTiet { get; set; }

        // Địa bàn
        [StringLength(500)]
        public string? Tinh { get; set; }

        [StringLength(500)]
        public string? Huyen { get; set; }

        [StringLength(500)]
        public string? Xa { get; set; }

        [StringLength(1000)]
        public string? DiaChi { get; set; }

        // Xử lý
        [StringLength(500)]
        public string? DonViXuLy { get; set; }

        /// <summary>DaGiaiQuyetOnDinh | ChuaGiaiQuyetOnDinh</summary>
        [StringLength(100)]
        public string TinhTrangGiaiQuyet { get; set; } = "ChuaGiaiQuyetOnDinh";

        [StringLength(2000)]
        public string? BienPhapXuLy { get; set; }

        [StringLength(2000)]
        public string? DeXuatKienNghi { get; set; }

        // Trạng thái
        /// <summary>ChuaBaoCao | DaBaoCao</summary>
        [StringLength(50)]
        public string TrangThaiBaoCao { get; set; } = "ChuaBaoCao";

        // Hệ thống
        [StringLength(10)]
        public string? Cap { get; set; }

        public string? NguoiTaoId { get; set; }
        public DateTime NgayTao { get; set; } = DateTime.Now;
        public DateTime NgayCapNhat { get; set; } = DateTime.Now;
        public string? NguoiCapNhatId { get; set; }

        // Thống kê số lượt người tham gia (biểu tình, tụ tập)
        public int SoLuotNguoiThamGia { get; set; } = 0;

        // Thống kê số cuộc
        public int SoLuotKhieuKien { get; set; } = 0;

        // Alias cho views (SoLuot = số cuộc / số lượt)
        [NotMapped]
        public int SoLuot => SoLuotKhieuKien;

        [StringLength(20)]
        public string trang_thai { get; set; } = "active";

        // ===== Fields đặc trưng ANCT (toggle Có/Không) – theo mẫu =====
        public bool CoLienQuanDatDai { get; set; } = false;              // Có liên quan đến đất đai
        public bool CoLienQuanCanBoThamNhung { get; set; } = false;      // Có liên quan đến cán bộ tham nhũng
        public bool CoLienQuanTienLuong { get; set; } = false;           // Có liên quan tiền lương, phúc lợi xã hội
        public bool CoLienQuanDoanhNghiepTrongNuoc { get; set; } = false;// Có liên quan doanh nghiệp trong nước
        public bool CoLienQuanDoanhNghiepNuocNgoai { get; set; } = false;// Có liên quan doanh nghiệp nước ngoài
        public bool CoLienQuanBatGiuNguoi { get; set; } = false;         // Có liên quan bắt giữ người trái pháp luật
        public bool CoLienQuanDanTocThieuSo { get; set; } = false;       // Có liên quan dân tộc thiểu số
        public bool CoLienQuanTonGiao { get; set; } = false;             // Có liên quan đến tôn giáo
        public bool CoDauHieuBiKichDong { get; set; } = false;           // Có dấu hiệu bị kích động
        public bool CoLienQuanONhiemMoiTruong { get; set; } = false;     // Có liên quan đến ô nhiễm môi trường

        // Đơn vị báo cáo (lưu tên đơn vị)
        [StringLength(500)]
        public string? DonViBaoCao { get; set; }

        // Navigation
        public virtual ICollection<TuLieuANCT> TuLieus { get; set; } = new List<TuLieuANCT>();
        public virtual ICollection<DeXuatSuaVuViec> DeXuatSuas { get; set; } = new List<DeXuatSuaVuViec>();
    }

    [Table("TuLieuANCT")]
    public class TuLieuANCT
    {
        [Key]
        public int Id { get; set; }

        public int VuViecANCTId { get; set; }

        [StringLength(2000)]
        public string? TenTuLieu { get; set; }

        [StringLength(2000)]
        public string? DuongDanFile { get; set; }

        [StringLength(100)]
        public string? LoaiFile { get; set; }

        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        public DateTime? ngay_tao { get; set; }

        [ForeignKey("VuViecANCTId")]
        public virtual VuViecANCT? VuViecANCT { get; set; }
    }

    [Table("DeXuatSuaVuViec")]
    public class DeXuatSuaVuViec
    {
        [Key]
        public int Id { get; set; }

        // FK tới VuViecANCT (có thể mở rộng sau)
        public int? VuViecANCTId { get; set; }

        [StringLength(5000)]
        public string? NoiDungCanSua { get; set; }

        [StringLength(2000)]
        public string? GiaiTrinhLyDo { get; set; }

        /// <summary>DangYeuCau | DangSua | DaDuyet | TuChoi</summary>
        [StringLength(50)]
        public string TrangThai { get; set; } = "DangYeuCau";

        public DateTime NgayDeXuat { get; set; } = DateTime.Now;

        public string? NguoiDeXuatId { get; set; }
        public string? NguoiPheDuyetId { get; set; }
        public DateTime? NgayPheDuyet { get; set; }

        [StringLength(2000)]
        public string? LyDoTuChoi { get; set; }

        [StringLength(20)]
        public string trang_thai { get; set; } = "active";

        [ForeignKey("VuViecANCTId")]
        public virtual VuViecANCT? VuViecANCT { get; set; }
    }
}