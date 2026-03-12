using System.ComponentModel.DataAnnotations;

namespace QuanLyAnNinhTratTu.Models
{
    /// <summary>
    /// Bảng ghi nhật ký thao tác của người dùng trong hệ thống
    /// </summary>
    public class AuditLog
    {
        public int Id { get; set; }

        /// <summary>ID người dùng (AspNetUsers.Id)</summary>
        public string? UserId { get; set; }

        /// <summary>Tên đăng nhập</summary>
        [MaxLength(256)]
        public string? UserName { get; set; }

        /// <summary>Họ tên đầy đủ</summary>
        [MaxLength(256)]
        public string? HoTen { get; set; }

        /// <summary>Đơn vị của người dùng</summary>
        [MaxLength(256)]
        public string? DonVi { get; set; }

        /// <summary>Hành động: DangNhap | DangXuat | Them | Sua | Xoa | XuatBaoCao | TimKiem</summary>
        [MaxLength(50)]
        public string HanhDong { get; set; } = string.Empty;

        /// <summary>Đối tượng bị tác động: VuViecTTXH | VuViecANCT | NguoiDung | DanhMuc...</summary>
        [MaxLength(100)]
        public string? DoiTuong { get; set; }

        /// <summary>ID bản ghi bị tác động (nếu có)</summary>
        public int? DoiTuongId { get; set; }

        /// <summary>Chi tiết thao tác (JSON hoặc mô tả ngắn)</summary>
        [MaxLength(2000)]
        public string? ChiTiet { get; set; }

        /// <summary>Địa chỉ IP của client</summary>
        [MaxLength(50)]
        public string? DiaChiIP { get; set; }

        /// <summary>User-Agent trình duyệt</summary>
        [MaxLength(500)]
        public string? UserAgent { get; set; }

        /// <summary>Thời điểm thực hiện thao tác</summary>
        public DateTime ThoiGian { get; set; } = DateTime.Now;

        /// <summary>Kết quả: ThanhCong | ThatBai</summary>
        [MaxLength(20)]
        public string KetQua { get; set; } = "ThanhCong";

        /// <summary>Lý do thất bại (nếu có)</summary>
        [MaxLength(500)]
        public string? LyDoThatBai { get; set; }
    }
}
