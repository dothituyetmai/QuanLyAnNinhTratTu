using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyAnNinhTratTu.Models
{
    /// <summary>
    /// Model chính quản lý Vụ việc Trật tự xã hội (TTXH)
    /// </summary>
    [Table("VuViecTTXH")]
    public class VuViecTTXH
    {
        [Key]
        public int Id { get; set; }

        [StringLength(50)]
        public string MaVuViec { get; set; } = string.Empty;

        [Required]
        [StringLength(2000)]
        public string TenVuViec { get; set; } = string.Empty;

        /// <summary>CoToiDanh | HanhViViPham</summary>
        [StringLength(50)]
        public string DauHieu { get; set; } = "CoToiDanh";

        [StringLength(500)]
        public string? NhomVuViec { get; set; }

        [StringLength(200)]
        public string? TinhChatVuViec { get; set; }

        public DateTime NgayTiepNhan { get; set; } = DateTime.Now;
        public DateTime? ThoiGianXayRa { get; set; }

        // Địa điểm
        [StringLength(500)]
        public string? NoiXayRaTinh { get; set; }

        [StringLength(500)]
        public string? NoiXayRaXa { get; set; }

        [StringLength(1000)]
        public string? NoiXayRaDiaChi { get; set; }

        [StringLength(500)]
        public string? KhomAp { get; set; }  // Khóm/Ấp (cấp dưới Xã)

        public double? KinhDo { get; set; }  // Kinh độ tọa độ
        public double? ViDo { get; set; }    // Vĩ độ tọa độ

        public DateTime? NgayBaoCao { get; set; }  // Ngày báo cáo

        // Thông tin xử lý
        [StringLength(500)]
        public string? DonViXuLy { get; set; }

        [StringLength(500)]
        public string? DonViThuLy { get; set; }  // Đơn vị thụ lý (tách riêng)

        [StringLength(500)]
        public string? DonViPhoiHop { get; set; }

        [StringLength(500)]
        public string? KetQuaXuLy { get; set; }

        public DateTime? NgayRaQuyetDinhXuPhat { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TongThietHai { get; set; } = 0;

        [StringLength(500)]
        public string? ThuDoan { get; set; }

        [StringLength(500)]
        public string? HiemNghiChuyenAn { get; set; }  // ddl_HiemNghiChuyenAn

        [StringLength(200)]
        public string? BiSo { get; set; }  // txt_BiSo (bí số/bỉ số chuyên án)

        [StringLength(500)]
        public string? BienPhapXuLyBanDau { get; set; }  // ddl_BienPhapXuLyBanDau

        // Nội dung chi tiết
        [StringLength(5000)]
        public string? NoiDungChiTiet { get; set; }

        [StringLength(5000)]
        public string? BienPhapDaThucHien { get; set; }

        [StringLength(5000)]
        public string? DuBaoKhaNangDienBien { get; set; }

        [StringLength(5000)]
        public string? ChuTruongBienPhap { get; set; }

        [StringLength(5000)]
        public string? DeXuatKienNghi { get; set; }

        // Flags boolean
        public bool SuDungVuKhiNong { get; set; } = false;
        public bool DieuTraMoRong { get; set; } = false;
        public bool BangNhomToiPham { get; set; } = false;
        public bool KhamPha { get; set; } = false;
        public bool LienQuanCanBoCAX { get; set; } = false;

        // Trạng thái báo cáo / chuyển tỉnh
        /// <summary>ChuaBaoCao | DaBaoCao</summary>
        [StringLength(50)]
        public string TrangThaiBaoCao { get; set; } = "ChuaBaoCao";

        /// <summary>ChuaChuyenTinh | DaChuyenTinh</summary>
        [StringLength(50)]
        public string? TrangThaiChuyenTinh { get; set; }

        // Thông tin hệ thống
        [StringLength(20)]
        public string trang_thai { get; set; } = "active";

        public int? NguoiTaoId { get; set; }
        public DateTime NgayTao { get; set; } = DateTime.Now;
        public DateTime NgayCapNhat { get; set; } = DateTime.Now;
        public int? NguoiCapNhatId { get; set; }

        // Phân cấp (tỉnh/huyện/xã)
        [StringLength(10)]
        public string? Cap { get; set; }

        // Lệnh cờ nằm trong báo cáo ngày
        public bool TrongBaoCaoNgay { get; set; } = false;

        // Navigation collections
        public virtual ICollection<DoiTuongTTXH> DoiTuongCaNhans { get; set; } = new List<DoiTuongTTXH>();
        public virtual ICollection<ThietHaiTaiSan> ThietHaiTaiSans { get; set; } = new List<ThietHaiTaiSan>();
        public virtual ICollection<DeXuatSuaVuViecTTXH> DeXuatSuas { get; set; } = new List<DeXuatSuaVuViecTTXH>();

        public virtual ICollection<ThietHaiVeNguoi> DanhSachThietHai { get; set; } = new List<ThietHaiVeNguoi>();
        public virtual ICollection<ThuHoi> DanhSachThuHoi { get; set; } = new List<ThuHoi>();
    }

    /// <summary>
    /// Đối tượng liên quan đến vụ việc TTXH
    /// </summary>
    [Table("DoiTuongTTXH")]
    public class DoiTuongTTXH
    {
        [Key]
        public int Id { get; set; }

        public int VuViecTTXHId { get; set; }

        [StringLength(2000)]
        public string? HoTen { get; set; }

        public DateTime? NgaySinh { get; set; }

        /// <summary>Nam | Nu | KhongXacDinh</summary>
        [StringLength(50)]
        public string? GioiTinh { get; set; }

        [StringLength(1000)]
        public string? SoCMT { get; set; }

        [StringLength(2000)]
        public string? DiaChiThuongTru { get; set; }

        [StringLength(500)]
        public string? KetQuaXuLy { get; set; }

        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        public DateTime? ngay_tao { get; set; }
        public DateTime? ngay_sua { get; set; }

        [ForeignKey("VuViecTTXHId")]
        public virtual VuViecTTXH? VuViecTTXH { get; set; }
    }

    /// <summary>
    /// Thiệt hại tài sản trong vụ việc TTXH
    /// </summary>
    [Table("ThietHaiTaiSan")]
    public class ThietHaiTaiSan
    {
        [Key]
        public int Id { get; set; }

        public int VuViecTTXHId { get; set; }

        [StringLength(1000)]
        public string? LoaiTaiSan { get; set; }

        public int SoLuong { get; set; } = 1;

        [Column(TypeName = "decimal(18,2)")]
        public decimal GiaTri { get; set; } = 0;

        [StringLength(2000)]
        public string? GhiChu { get; set; }

        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        public DateTime? ngay_tao { get; set; }
        public DateTime? ngay_sua { get; set; }

        [ForeignKey("VuViecTTXHId")]
        public virtual VuViecTTXH? VuViecTTXH { get; set; }

        public int? ThuHoiId { get; set; }
        [ForeignKey("ThuHoiId")]
        public virtual ThuHoi? ThuHoi { get; set; }
    }

    /// <summary>
    /// Đề xuất chỉnh sửa vụ việc TTXH sau khi đã báo cáo
    /// </summary>
    [Table("DeXuatSuaVuViecTTXH")]
    public class DeXuatSuaVuViecTTXH
    {
        [Key]
        public int Id { get; set; }

        public int VuViecTTXHId { get; set; }

        [StringLength(5000)]
        public string? NoiDungCanSua { get; set; }

        [StringLength(2000)]
        public string? GiaiTrinhLyDo { get; set; }

        /// <summary>DangYeuCau | DangSua | DaDuyet | TuChoi</summary>
        [StringLength(50)]
        public string TrangThai { get; set; } = "DangYeuCau";

        public DateTime NgayDeXuat { get; set; } = DateTime.Now;
        public int? NguoiDeXuatId { get; set; }
        public int? NguoiPheDuyetId { get; set; }
        public DateTime? NgayPheDuyet { get; set; }

        [StringLength(2000)]
        public string? LyDoTuChoi { get; set; }

        [StringLength(20)]
        public string trang_thai { get; set; } = "active";

        [ForeignKey("VuViecTTXHId")]
        public virtual VuViecTTXH? VuViecTTXH { get; set; }
    }
}
