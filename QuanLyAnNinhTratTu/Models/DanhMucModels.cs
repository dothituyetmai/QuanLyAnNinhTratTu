using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyAnNinhTratTu.Models
{
    // ============ DANH MỤC ĐỊA LÝ ============

    [Table("dmTinh")]
    public class DmTinh
    {
        [Key]
        public int TinhId { get; set; }
        [StringLength(2000)]
        public string? TenTinh { get; set; }
        [StringLength(500)]
        public string? GhiChu { get; set; }
        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        public int? nguoi_tao { get; set; }
        public DateTime? ngay_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public DateTime? ngay_sua { get; set; }
    }

    [Table("dmHuyen")]
    public class DmHuyen
    {
        [Key]
        public int HuyenId { get; set; }
        public int? TinhId { get; set; }
        [StringLength(2000)]
        public string? TenHuyen { get; set; }
        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        public int? nguoi_tao { get; set; }
        public DateTime? ngay_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public DateTime? ngay_sua { get; set; }
    }

    [Table("dmXa")]
    public class DmXa
    {
        [Key]
        public int XaId { get; set; }
        public int? TinhId { get; set; }
        [StringLength(2000)]
        public string? TenXa { get; set; }
        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        public int? nguoi_tao { get; set; }
        public DateTime? ngay_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public DateTime? ngay_sua { get; set; }
    }

    // ============ DANH MỤC VỤ VIỆC ============

    [Table("dmNhomVuViec")]
    public class DmNhomVuViec
    {
        [Key]
        public int NhomVuViecId { get; set; }
        [StringLength(2000)]
        public string? TenNhom { get; set; }
        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        public int? nguoi_tao { get; set; }
        public DateTime? ngay_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public DateTime? ngay_sua { get; set; }
        public int? ThuTuHienThi { get; set; }
        public string? PhanLoai { get; set; } // "PhamPhapHinhSu" hoặc "ViPhamHanhChinh" hoặc "VuViecThongThuong"
    }

    [Table("dmLoaiVuViec")]
    public class DmLoaiVuViec
    {
        [Key]
        public int LoaiVuViecId { get; set; }
        [StringLength(2000)]
        public string? TenLoaiVuViec { get; set; }
        public int? NhomVuViecId { get; set; }
        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        public int? nguoi_tao { get; set; }
        public DateTime? ngay_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public DateTime? ngay_sua { get; set; }
    }

    [Table("dmTenVuViec")]
    public class DmTenVuViec
    {
        [Key]
        public int TenVuViecId { get; set; }
        [StringLength(2000)]
        public string? TenVuViec { get; set; }
        public int? NhomVuViecId { get; set; }
        public int? TenVuViecChaId { get; set; }
        public int? ThuTuHienThi { get; set; }
        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        public int? nguoi_tao { get; set; }
        public DateTime? ngay_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public DateTime? ngay_sua { get; set; }
        [StringLength(4000)]
        public string? TenToiDanh { get; set; }
        [StringLength(40)]
        public string? Dieu { get; set; }
        public short? isToiDanh { get; set; }
        public short? isTenVuViec { get; set; }
        [StringLength(2000)]
        public string? TenToiDanh_KhongDieu { get; set; }
        public short? isTenTinBao { get; set; }
        public int? TenVuViecId_old { get; set; }
    }

    // ============ DANH MỤC NGHIỆP VỤ ============

    [Table("dmToiDanh")]
    public class DmToiDanh
    {
        [Key]
        public int ToiDanhId { get; set; }
        public int? DieuLuat { get; set; }
        [StringLength(512)]
        public string? TenToiDanh { get; set; }
        [StringLength(2048)]
        public string? GhiChu { get; set; }
        public DateTime? ngay_tao { get; set; }
        public DateTime? ngay_sua { get; set; }
        [StringLength(200)]
        public string trang_thai { get; set; } = "active";
        public int? nguoi_tao { get; set; }
        public int? nguoi_sua { get; set; }
    }

    [Table("dmHanhViViPham")]
    public class DmHanhViViPham
    {
        [Key]
        public int HanhViViPhamId { get; set; }
        [StringLength(2000)]
        public string? TenHanhViViPham { get; set; }
        public int? LinhVucHanhChinhId { get; set; }
        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        public int? nguoi_tao { get; set; }
        public DateTime? ngay_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public DateTime? ngay_sua { get; set; }
        public int? ThuTuHienThi { get; set; }
    }

    [Table("dmBienPhapNganChan")]
    public class DmBienPhapNganChan
    {
        [Key]
        public int BienPhapNganChanId { get; set; }
        [StringLength(2000)]
        public string? TenBienPhap { get; set; }
        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        public int? nguoi_tao { get; set; }
        public DateTime? ngay_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public DateTime? ngay_sua { get; set; }
    }

    [Table("dmBienPhapXuLy")]
    public class DmBienPhapXuLy
    {
        [Key]
        public int BienPhapXuLyId { get; set; }
        [StringLength(2000)]
        public string? TenBienPhap { get; set; }
        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        public int? nguoi_tao { get; set; }
        public DateTime? ngay_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public DateTime? ngay_sua { get; set; }
    }

    [Table("dmKetQuaXuLyVuViec")]
    public class DmKetQuaXuLyVuViec
    {
        [Key]
        public int KetQuaXuLyId { get; set; }
        [StringLength(2000)]
        public string? TenKetQuaXuLy { get; set; }
        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        public int? nguoi_tao { get; set; }
        public DateTime? ngay_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public DateTime? ngay_sua { get; set; }
    }

    [Table("dmKetQuaXuLyDoiTuong")]
    public class DmKetQuaXuLyDoiTuong
    {
        [Key]
        public int KetQuaXuLyId { get; set; }
        [StringLength(2000)]
        public string? TenKetQuaXuLy { get; set; }
        public short? CaNhan { get; set; }
        public int? KetQuaXuLyChaId { get; set; }
        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        public int? nguoi_tao { get; set; }
        public DateTime? ngay_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public DateTime? ngay_sua { get; set; }
        public int? ThuTuHienThi { get; set; }
        public short? ToChuc { get; set; }
    }

    [Table("dmNguonTin")]
    public class DmNguonTin
    {
        [Key]
        public int NguonTinId { get; set; }
        [StringLength(100)]
        public string? TenNguonTin { get; set; }
        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        public int? nguoi_tao { get; set; }
        public DateTime? ngay_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public DateTime? ngay_sua { get; set; }
    }

    [Table("dmLyDoDinhChi")]
    public class DmLyDoDinhChi
    {
        [Key]
        public int Id { get; set; }
        [StringLength(2000)]
        public string? TenLyDo { get; set; }
        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        public int? nguoi_tao { get; set; }
        public DateTime? ngay_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public DateTime? ngay_sua { get; set; }
    }

    [Table("dmThuDoan")]
    public class DmThuDoan
    {
        [Key]
        public int ThuDoanId { get; set; }
        [StringLength(2000)]
        public string? TenThuDoan { get; set; }
        public int? ThuTuHienThi { get; set; }
        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        public int? nguoi_tao { get; set; }
        public DateTime? ngay_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public DateTime? ngay_sua { get; set; }
    }

    [Table("dmTruongHopBat")]
    public class DmTruongHopBat
    {
        [Key]
        public int TruongHopBatId { get; set; }
        [StringLength(2000)]
        public string? TenTruongHopBat { get; set; }
        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        public int? nguoi_tao { get; set; }
        public DateTime? ngay_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public DateTime? ngay_sua { get; set; }
    }

    [Table("dmPhuongTienGiaoThong")]
    public class DmPhuongTienGiaoThong
    {
        [Key]
        public int PhuongTienId { get; set; }
        [StringLength(2000)]
        public string? TenPhuongTien { get; set; }
        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        public int? nguoi_tao { get; set; }
        public DateTime? ngay_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public DateTime? ngay_sua { get; set; }
    }

    [Table("dmLoaiTaiSan")]
    public class DmLoaiTaiSan
    {
        [Key]
        public int LoaiTaiSanId { get; set; }
        [StringLength(2000)]
        public string? TenTaiSan { get; set; }
        public int? DonViTinh { get; set; }
        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        public int? nguoi_tao { get; set; }
        public DateTime? ngay_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public DateTime? ngay_sua { get; set; }
        public short? TaiSan_HienVat { get; set; }
        public short? isDefault { get; set; }
    }

    [Table("dmLinhVucViPhamHanhChinh")]
    public class DmLinhVucViPhamHanhChinh
    {
        [Key]
        public int LinhVucViPhamHanhChinhId { get; set; }
        [StringLength(2000)]
        public string? TenLinhVucViPhamHanhChinh { get; set; }
        public int? LinhVucViPhamHanhChinhChaId { get; set; }
        public int? ThuTuHienThi { get; set; }
        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        public int? nguoi_tao { get; set; }
        public DateTime? ngay_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public DateTime? ngay_sua { get; set; }
        [StringLength(2000)]
        public string? TenThongKe { get; set; }
    }

    // ============ DANH MỤC KHÁC ============

    [Table("dmNgheNghiep")]
    public class DmNgheNghiep
    {
        [Key]
        public int NgheNghiepId { get; set; }
        [StringLength(2000)]
        public string? TenNgheNghiep { get; set; }
        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        public int? nguoi_tao { get; set; }
        public DateTime? ngay_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public DateTime? ngay_sua { get; set; }
    }

    [Table("dmQuocTich")]
    public class DmQuocTich
    {
        [Key]
        public int QuocTichId { get; set; }
        [StringLength(2000)]
        public string? TenQuocTich { get; set; }
        [StringLength(2000)]
        public string? GhiChu { get; set; }
        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        public int? nguoi_tao { get; set; }
        public DateTime? ngay_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public DateTime? ngay_sua { get; set; }
    }

    [Table("dmDoanThe")]
    public class DmDoanThe
    {
        [Key]
        public int DoanTheId { get; set; }
        [StringLength(512)]
        public string? TenDoanThe { get; set; }
        [StringLength(2048)]
        public string? GhiChu { get; set; }
        public DateTime? ngay_tao { get; set; }
        public DateTime? ngay_sua { get; set; }
        [StringLength(200)]
        public string trang_thai { get; set; } = "active";
        public int? nguoi_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public short? ThuTuHienThi { get; set; }
    }

    [Table("dmNguyenNhanChayNo")]
    public class DmNguyenNhanChayNo
    {
        [Key]
        public int NguyenNhanId { get; set; }
        [StringLength(2000)]
        public string? TenNguyenNhan { get; set; }
        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        public int? nguoi_tao { get; set; }
        public DateTime? ngay_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public DateTime? ngay_sua { get; set; }
        public int? ThuTuHienThi { get; set; }
    }

    [Table("dmNguyenNhanTaiNan")]
    public class DmNguyenNhanTaiNan
    {
        [Key]
        public int NguyenNhanTaiNanId { get; set; }
        [StringLength(2000)]
        public string? TenNguyenNhanTaiNan { get; set; }
        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        public int? nguoi_tao { get; set; }
        public DateTime? ngay_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public DateTime? ngay_sua { get; set; }
        public int? ThuTuHienThi { get; set; }
    }

    [Table("dmTinhChatTaiNan")]
    public class DmTinhChatTaiNan
    {
        [Key]
        public int TinhChatId { get; set; }
        [StringLength(2000)]
        public string? TenTinhChat { get; set; }
        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        public int? nguoi_tao { get; set; }
        public DateTime? ngay_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public DateTime? ngay_sua { get; set; }
        public int? ThuTuHienThi { get; set; }
    }

    [Table("dmLoaiHinhCoSo")]
    public class DmLoaiHinhCoSo
    {
        [Key]
        public int LoaiHinhCoSoId { get; set; }
        [StringLength(2000)]
        public string? TenLoaiHinhCoSo { get; set; }
        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        public int? nguoi_tao { get; set; }
        public DateTime? ngay_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public DateTime? ngay_sua { get; set; }
        public int? ThuTuHienThi { get; set; }
    }

    [Table("dmTinhTrangThietHaiVeNguoi")]
    public class DmTinhTrangThietHaiVeNguoi
    {
        [Key]
        public int TinhTrangId { get; set; }
        [StringLength(200)]
        public string? TenTinhTrang { get; set; }
        public short? isDefault { get; set; }
        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        public int? nguoi_tao { get; set; }
        public DateTime? ngay_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public DateTime? ngay_sua { get; set; }
    }

    // ============ DANH MỤC ĐƠN VỊ ============

    [Table("dmLoaiTuLieu")]
    public class DmLoaiTuLieu
    {
        [Key]
        public int LoaiTuLieuId { get; set; }
        [Required]
        [StringLength(500)]
        public string TenLoaiTuLieu { get; set; } = string.Empty;
        [StringLength(2000)]
        public string? GhiChu { get; set; }
        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        public int? nguoi_tao { get; set; }
        public DateTime? ngay_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public DateTime? ngay_sua { get; set; }
    }

    [Table("dm_donvi")]
    public class DmDonVi
    {
        [Key]
        [Column("don_vi_id")]
        public int DonViId { get; set; }
        [Column("ten_don_vi")]
        [StringLength(2000)]
        public string? TenDonVi { get; set; }
        [Column("don_vi_cha_id")]
        public int? DonViChaId { get; set; }
        [Column("ky_hieu_don_vi")]
        [StringLength(100)]
        public string? KyHieuDonVi { get; set; }
        [Column("thu_tu_hien_thi")]
        public int? ThuTuHienThi { get; set; }
        [StringLength(200)]
        public string? TenHienThi { get; set; }
        [StringLength(200)]
        public string? TenDiaDiem { get; set; }  // Tên xã/huyện/tỉnh hiển thị trong báo cáo
        [Column("trang_thai")]
        [StringLength(20)]
        public string TrangThai { get; set; } = "active";
        [Column("nguoi_tao")]
        public int? NguoiTao { get; set; }
        [Column("ngay_tao")]
        public DateTime? NgayTao { get; set; }
        [Column("nguoi_sua")]
        public int? NguoiSua { get; set; }
        [Column("ngay_sua")]
        public DateTime? NgaySua { get; set; }
        public bool? IsRoot { get; set; }
    }

    // ============ LIÊN KẾT VỤ VIỆC ============

    [Table("VuViec_DoiTuongCaNhan")]
    public class VuViec_DoiTuongCaNhan
    {
        [Key]
        public int DoiTuongVuViecId { get; set; }
        public int? VuViecId { get; set; }
        public int? DoiTuongId { get; set; }
        public int? BienPhapNganChanId { get; set; }
        public int? TruongHopBatId { get; set; }
        public int? KetQuaXuLyId { get; set; }
        public decimal? TongTienPhat { get; set; }
        public DateTime? NgayRaQuyetDinh { get; set; }
        public bool? CoThuocBangNhom { get; set; }
        public bool? VKSPheChuan { get; set; }
        public short? ToiDanh_HanhVi { get; set; }
        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        public int? nguoi_tao { get; set; }
        public DateTime? ngay_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public DateTime? ngay_sua { get; set; }
        public int? SoLuongGiayPhepBiTichThu { get; set; }
        public int? LinhVucViPhamHanhChinhId { get; set; }
        public int? SoLuongPhuongTienBiTichThu { get; set; }
        public bool? CoBPXLBS_TuocGiayPhep { get; set; }
        public bool? CoBPXLBS_TrucXuat { get; set; }
        public bool? CoBPXLBS_TichThuPhuongTien { get; set; }
    }

    [Table("VuViec_DonViDongXuLy")]
    public class VuViec_DonViDongXuLy
    {
        [Key]
        public int id { get; set; }
        public int? VuViecId { get; set; }
        public int? DonViId { get; set; }
        public short? TinhChat { get; set; }
        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        public int? nguoi_tao { get; set; }
        public DateTime? ngay_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public DateTime? ngay_sua { get; set; }
    }

    // ============ TƯ LIỆU ============

    [Table("tulieu")]
    public class TuLieu
    {
        [Key]
        [Column("tu_lieu_id")]
        public int TuLieuId { get; set; }
        [Column("bang_du_lieu")]
        [StringLength(100)]
        public string? BangDuLieu { get; set; }
        [Column("ten_tu_lieu")]
        [StringLength(2000)]
        public string? TenTuLieu { get; set; }
        [Column("mo_ta")]
        [StringLength(2000)]
        public string? MoTa { get; set; }
        [Column("ban_ghi_id")]
        public int? BanGhiId { get; set; }
        [Column("loai_tu_lieu_id")]
        public int? LoaiTuLieuId { get; set; }
        [Column("ten_anh")]
        [StringLength(1000)]
        public string? TenAnh { get; set; }
        [Column("trang_thai")]
        [StringLength(20)]
        public string TrangThai { get; set; } = "active";
        [Column("nguoi_tao")]
        public int? NguoiTao { get; set; }
        [Column("ngay_tao")]
        public DateTime? NgayTao { get; set; }
        [Column("ngay_sua")]
        public DateTime? NgaySua { get; set; }
    }

    [Table("dmDonViTinh")]
    public class DmDonViTinh
    {
        [Key]
        public int DonViTinhId { get; set; }
        
        [Required]
        [StringLength(500)]
        public string TenDonViTinh { get; set; } = string.Empty;
        
        [StringLength(2000)]
        public string? GhiChu { get; set; }
        
        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        
        public int? nguoi_tao { get; set; }
        public DateTime? ngay_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public DateTime? ngay_sua { get; set; }
    }
}
