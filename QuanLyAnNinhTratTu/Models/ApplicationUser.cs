using Microsoft.AspNetCore.Identity;

namespace QuanLyAnNinhTratTu.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string HoTen { get; set; } = string.Empty;
        public string? DonVi { get; set; }
        public string? Cap { get; set; } // "Tinh" hoặc "Xa"
        public string? MaDonVi { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime NgayTao { get; set; } = DateTime.Now;
    }
}
