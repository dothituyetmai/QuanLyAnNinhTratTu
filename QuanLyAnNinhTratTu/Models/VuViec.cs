using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyAnNinhTratTu.Models
{
    [Table("VuViec")]
    public class VuViec
    {
        [Key]
        public int VuViecId { get; set; }

        public int? TenVuViecId { get; set; }          // FK -> dmTenVuViec hoặc dmLinhVucViPhamHanhChinh (tùy ToiDanh_HanhVi)
        public DateTime? ThoiGianXayRa { get; set; }
        public DateTime? ThoiGianBaoCao { get; set; }
        public DateTime? ThoiGianKhamPha { get; set; }
        public string? NoiDung { get; set; }
        public int? BienPhapXuLyBanDau { get; set; }   // FK -> dmBienPhapXuLy
        public int? DonViXuLy { get; set; }             // FK -> dm_donvi
        public int? KetQuaXuLyId { get; set; }         // FK -> dmKetQuaXuLyVuViec hoặc dmKetQuaXuLyVuViecHanhChinh
        public int? NoiXayRa_XaId { get; set; }        // FK -> dmXa
        public int? NoiXayRa_HuyenId { get; set; }
        public int? NoiXayRa_TinhId { get; set; }      // FK -> dmTinh
        public string? DiaChiNoiXayRa { get; set; }
        public decimal ThietHai { get; set; } = 0;
        public int SoBangNhomBiTrietPha { get; set; } = 0;
        public bool CoDieuTraMoRong { get; set; } = false;
        public bool CoSuDungVuKhiNong { get; set; } = false;
        public decimal DienTichRungBiChay { get; set; } = 0;
        public int? LoaiHinhCoSoId { get; set; }       // FK -> dmLoaiHinhCoSo
        public int? NguyenNhanChayNoId { get; set; }   // FK -> dmNguyenNhanChayNo
        public bool PCCCCoThamGia { get; set; } = false;
        public int SoLuotCanBoThamGia { get; set; } = 0;
        public int SoLuotPhuongTienHuyDong { get; set; } = 0;
        public int SoNguoiDuocCuu { get; set; } = 0;
        public decimal TaiSanDuocCuu { get; set; } = 0;
        public bool CoLienQuanDenCBCA { get; set; } = false;
        public int SoCBCSBiChet { get; set; } = 0;
        public int SoCBCSBiThuong { get; set; } = 0;
        public int? TinhChatTaiNanId { get; set; }     // FK -> dmTinhChatTaiNan
        public int? NguyenNhanTaiNanId { get; set; }   // FK -> dmNguyenNhanTaiNan
        public int SoThiTheTimDuoc { get; set; } = 0;

        /// <summary>1 = Tội danh, 2 = Hành vi vi phạm hành chính</summary>
        public int ToiDanh_HanhVi { get; set; } = 1;

        public int? NhomVuViecId { get; set; }         // FK -> dmNhomVuViec
        public bool CoBangNhom { get; set; } = false;
        public int? DonViChuyenXuLy { get; set; }
        public string trang_thai { get; set; } = "active";
        public int? nguoi_tao { get; set; }
        public DateTime? ngay_tao { get; set; }
        public int? nguoi_sua { get; set; }
        public DateTime? ngay_sua { get; set; }
        public bool DaKhamPha { get; set; } = false;
        public DateTime? NgayRaQuyetDinhKQXL { get; set; }
        public int? VuViecChaId { get; set; }          // self-ref FK
        public bool DaHetThoiHieuTNHS { get; set; } = false;
        public int? LoaiDuongGiaoThong { get; set; }
        public int? LoaiChayNoCuuNan { get; set; }
        public bool isDraft { get; set; } = false;
        public int? ThuDoanId { get; set; }            // FK -> dmThuDoan
        public string? BienPhapDaThucHien { get; set; }
        public string? DuBaoDienBien { get; set; }
        public string? ChuTruongBienPhap { get; set; }
        public string? DeXuatKienNghi { get; set; }
        public int? TinBaoId { get; set; }             // FK -> TinBao
        public int? DonViXuLy_Xa { get; set; }
        public short? HiemNghiChuyenAn { get; set; }
        public string? BiSo { get; set; }

        // Navigation
        public virtual ICollection<NhatKyBaoCaoVuViec> NhatKyBaoCaos { get; set; } = new List<NhatKyBaoCaoVuViec>();
        public virtual ICollection<LichSuChinhSuaVuViec> LichSuChinhSuas { get; set; } = new List<LichSuChinhSuaVuViec>();
    }
}
