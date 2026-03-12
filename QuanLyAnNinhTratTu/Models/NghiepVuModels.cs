using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyAnNinhTratTu.Models
{
    [Table("BieuTinhDinhCong")]
    public class BieuTinhDinhCong
    {
        [Key]
        public int BieuTinhDinhCongId { get; set; }
        public int? TenBieuTinhDinhCong { get; set; }
        public bool? CoLienQuanDatDai { get; set; }
        public bool? CoLienQuanCanBoThamNhung { get; set; }
        public bool? CoLienQuanTienLuong { get; set; }
        public bool? CoLienQuanDoanhNghiepTrongNuoc { get; set; }
        public bool? CoLienQuanDoanhNghiepNuocNgoai { get; set; }
        public bool? CoLienQuanBatGiuNguoi { get; set; }
        public int? NoiXayRa_Xa { get; set; }
        public int? NoiXayRa_Huyen { get; set; }
        public int? NoiXayRa_Tinh { get; set; }
        public DateTime? ThoiGianXayRa { get; set; }
        public DateTime? ThoiGianBaoCao { get; set; }
        public short? SoLuotKhieuKien { get; set; }
        public short? SoLuotNguoiThamGia { get; set; }
        public string? NoiDung { get; set; }
        public int? DonViXuLy { get; set; }
        public int? TinhTrangGiaiQuyet { get; set; }
        public bool? CoLienQuanDTTS { get; set; }
        public bool? CoLienQuanTonGiao { get; set; }
        public bool? CoDauHieuBiKichDong { get; set; }
        public bool? CoLienQuanONhiemMoiTruong { get; set; }
        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        public int? nguoi_tao { get; set; }
        public DateTime? ngay_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public DateTime? ngay_sua { get; set; }
        public short? CapKhieuKien { get; set; }
        public short? TapThe_CaNhan { get; set; }
        public bool? isDraft { get; set; }
        public int? DonViXuLy_Xa { get; set; }
    }

    [Table("DoiTuongCaNhan")]
    public class DoiTuongCaNhan
    {
        [Key]
        public int DoiTuongId { get; set; }
        public int? QueQuan_XaId { get; set; }
        public int? QueQuan_TinhId { get; set; }
        public int? NoiThuongTru_XaId { get; set; }
        public DateTime? NgaySinh { get; set; }
        public short? ToiDanh_HanhVi { get; set; }
        [StringLength(2000)]
        public string? HoTen { get; set; }
        public int? QueQuan_HuyenId { get; set; }
        [StringLength(2000)]
        public string? DiaChiThuongTru { get; set; }
        public int? NoiThuongTru_HuyenId { get; set; }
        public int? NoiThuongTru_TinhId { get; set; }
        public int? GioiTinh { get; set; }
        [StringLength(1000)]
        public string? SoCMT { get; set; }
        [StringLength(2000)]
        public string? NoiCapCMT { get; set; }
        public DateTime? NgayCapCMT { get; set; }
        public int? NgheNghiepId { get; set; }
        public bool? CoTienAnTienSu { get; set; }
        public int? DoanTheId { get; set; }
        public bool? CoSuDungMaTuy { get; set; }
        public int? QuocTichId { get; set; }
        public short? dienquanly { get; set; }
        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        public int? nguoi_tao { get; set; }
        public DateTime? ngay_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public DateTime? ngay_sua { get; set; }
    }

    [Table("DoiTuongPhapNhanThuongMai")]
    public class DoiTuongPhapNhanThuongMai
    {
        [Key]
        public int DoiTuongId { get; set; }
        [StringLength(2000)]
        public string? DiaChiTruSo { get; set; }
        [StringLength(1000)]
        public string? MaSoThue { get; set; }
        public bool? CoLienQuanYeuToNuocNgoai { get; set; }
        public short? ToChucHayPhapNhan { get; set; }
        [StringLength(2000)]
        public string? TenToChuc { get; set; }
        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        public int? nguoi_tao { get; set; }
        public DateTime? ngay_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public DateTime? ngay_sua { get; set; }
    }

    [Table("LichSuChinhSuaVuViec")]
    public class LichSuChinhSuaVuViec
    {
        [Key]
        public int LichSuChinhSuaId { get; set; }
        public int? BanGhiId { get; set; }
        public int? DonViXuLy { get; set; }
        [StringLength(1000)]
        public string? BangDuLieu { get; set; }
        [StringLength(2000)]
        public string? NoiDungChinhSua { get; set; }
        [StringLength(2000)]
        public string? NoiDungChinhSuaThucHien { get; set; }
        [StringLength(2000)]
        public string? LyDoChinhSua { get; set; }
        [StringLength(1000)]
        public string? TrangThai { get; set; }
        [StringLength(2000)]
        public string? LyDoKhongChoChinhSua { get; set; }
        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        public int? nguoi_tao { get; set; }
        public DateTime? ngay_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public DateTime? ngay_sua { get; set; }

        public int? VuViecId { get; set; }
        [ForeignKey("VuViecId")]
        public virtual VuViec? VuViec { get; set; }
    }

    [Table("NhatKyBaoCaoVuViec")]
    public class NhatKyBaoCaoVuViec
    {
        [Key]
        public int NhatKyId { get; set; }
        public int? VuViecId { get; set; }
        public int? KetQuaXuLyVuViec { get; set; }
        public DateTime? NgayBaoCao { get; set; }
        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        public int? nguoi_tao { get; set; }
        public DateTime? ngay_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public DateTime? ngay_sua { get; set; }

        [ForeignKey("VuViecId")]
        public virtual VuViec? VuViec { get; set; }
    }

    [Table("NhatKyBaoCaoTinBao")]
    public class NhatKyBaoCaoTinBao
    {
        [Key]
        public int NhatKyId { get; set; }
        public int? TinBaoId { get; set; }
        public int? KetQuaXuLyTinBao { get; set; }
        public DateTime? NgayBaoCao { get; set; }
        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        public int? nguoi_tao { get; set; }
        public DateTime? ngay_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public DateTime? ngay_sua { get; set; }

        [ForeignKey("TinBaoId")]
        public virtual TinBao? TinBao { get; set; }
    }

    [Table("TinBao_DinhChiXacMinh")]
    public class TinBao_DinhChiXacMinh
    {
        [Key]
        public int Id { get; set; }
        public int? TinBaoId { get; set; }
        public DateTime? NgayQuyetDinhPH { get; set; }
        [StringLength(60)]
        public string? SoQuyetDinhPH { get; set; }
        public int? LyDoDinhChiId { get; set; }
        [StringLength(30)]
        public string? SoQuyetDinhDVXL { get; set; }
        public short? LanDinhChi { get; set; }
        public int? DonViXuLyId { get; set; }
        public DateTime? HanXacMinh { get; set; }
        public DateTime? NgayQuyetDinhDinhChi { get; set; }
        public DateTime? NgayQuyetDinhDVXL { get; set; }
        [StringLength(30)]
        public string? SoQuyetDinhDinhChi { get; set; }
        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        public int? nguoi_tao { get; set; }
        public DateTime? ngay_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public DateTime? ngay_sua { get; set; }

        [ForeignKey("TinBaoId")]
        public virtual TinBao? TinBao { get; set; }
    }

    [Table("ThietHaiVeNguoi")]
    public class ThietHaiVeNguoi
    {
        [Key]
        public int NguoiThietHaiId { get; set; }
        public int? VuViecId { get; set; }
        [StringLength(2000)]
        public string? HoTen { get; set; }
        public DateTime? NgaySinh { get; set; }
        [StringLength(2000)]
        public string? NoiThuongTru_DiaChi { get; set; }
        public int? NoiThuongTru_XaId { get; set; }
        public int? NoiThuongTru_HuyenId { get; set; }
        public int? NoiThuongTru_TinhId { get; set; }
        public int? TinhTrang { get; set; }
        [StringLength(2000)]
        public string? NguyenNhan { get; set; }
        [StringLength(1000)]
        public string? SoCMT { get; set; }
        [StringLength(2000)]
        public string? NoiCapCMT { get; set; }
        public DateTime? NgayCapCMT { get; set; }
        public short? GioiTinh { get; set; }
        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        public int? nguoi_tao { get; set; }
        public DateTime? ngay_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public DateTime? ngay_sua { get; set; }
    }

    [Table("ThuHoi")]
    public class ThuHoi
    {
        [Key]
        public int ThuHoiId { get; set; }
        public int? VuViecId { get; set; }
        public DateTime? NgayThuHoi { get; set; }
        [StringLength(2000)]
        public string? NguoiThuHoi { get; set; }
        public int? DonViThuHoiId { get; set; }
        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        public int? nguoi_tao { get; set; }
        public DateTime? ngay_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public DateTime? ngay_sua { get; set; }
        public short? ThuHoi_ThuGiu { get; set; }

        public virtual ICollection<ThietHaiTaiSan> ThietHaiTaiSans { get; set; } = new List<ThietHaiTaiSan>();
    }

    [Table("KQCTAnToanGiaoThong")]
    public class KQCTAnToanGiaoThong
    {
        [Key]
        public int ID { get; set; }
        public int? DonViXuLyId { get; set; }
        public DateTime? NgayBaoCao { get; set; }
        public int SoCuoc_Tinh { get; set; }
        public int SoCuoc_Huyen { get; set; }
        public int SoCuoc_Xa { get; set; }
        public int SoLuotCBCS_Tinh { get; set; }
        public int SoLuotCBCS_Huyen { get; set; }
        public int SoLuotCBCS_Xa { get; set; }
        public int SoLuot_QuanSu { get; set; }
        public int SoLuot_DanQuanTuVe { get; set; }
        public int SoLuot_BaoVeDanPho { get; set; }
        public int SoViPham { get; set; }
        public int SoPhatTaiCho { get; set; }
        public decimal SoTienPhatViPham { get; set; }
        public int SoViPhamNongDoCon { get; set; }
        public decimal SoTienPhatNongDoCon { get; set; }
        [StringLength(5000)]
        public string? KetQuaKhac { get; set; }
        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        public int? nguoi_tao { get; set; }
        public DateTime? ngay_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public DateTime? ngay_sua { get; set; }
    }

    [Table("KQCTCongKhaiMatPhuc")]
    public class KQCTCongKhaiMatPhuc
    {
        [Key]
        public int ID { get; set; }
        public int? DonViXuLyId { get; set; }
        public DateTime? NgayBaoCao { get; set; }
        public int SoCuoc_Tinh { get; set; }
        public int SoCuoc_Huyen { get; set; }
        public int SoCuoc_Xa { get; set; }
        public int SoLuotCBCS_Tinh { get; set; }
        public int SoLuotCBCS_Huyen { get; set; }
        public int SoLuotCBCS_Xa { get; set; }
        public int SoLuot_QuanSu { get; set; }
        public int SoLuot_DanQuanTuVe { get; set; }
        public int SoLuot_BaoVeDanPho { get; set; }
        [StringLength(5000)]
        public string? KetQua { get; set; }
        [StringLength(20)]
        public string trang_thai { get; set; } = "active";
        public int? nguoi_tao { get; set; }
        public DateTime? ngay_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public DateTime? ngay_sua { get; set; }
        public int SoLuot_LucLuongBienPhong { get; set; }
    }
}
