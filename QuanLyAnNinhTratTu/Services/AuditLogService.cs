using Microsoft.EntityFrameworkCore;
using QuanLyAnNinhTratTu.Data;
using QuanLyAnNinhTratTu.Models;

namespace QuanLyAnNinhTratTu.Services
{
    public interface IAuditLogService
    {
        /// <summary>Ghi một bản ghi nhật ký thao tác</summary>
        Task GhiNhatKy(string? userId, string? userName, string? hoTen, string? donVi,
            string hanhDong, string? doiTuong, int? doiTuongId,
            string? chiTiet, string? ip, string? userAgent, bool thanhCong, string? lyDoThatBai = null);

        /// <summary>Lấy danh sách nhật ký có lọc</summary>
        Task<List<AuditLog>> LayNhatKy(DateTime? tuNgay, DateTime? denNgay,
            string? userName, string? hanhDong, int trang = 1, int soLuong = 50);

        /// <summary>Đếm tổng số bản ghi để phân trang</summary>
        Task<int> DemNhatKy(DateTime? tuNgay, DateTime? denNgay, string? userName, string? hanhDong);
    }

    public class AuditLogService : IAuditLogService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AuditLogService> _logger;

        public AuditLogService(ApplicationDbContext context, ILogger<AuditLogService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task GhiNhatKy(string? userId, string? userName, string? hoTen, string? donVi,
            string hanhDong, string? doiTuong, int? doiTuongId,
            string? chiTiet, string? ip, string? userAgent, bool thanhCong, string? lyDoThatBai = null)
        {
            try
            {
                var log = new AuditLog
                {
                    UserId      = userId,
                    UserName    = userName,
                    HoTen       = hoTen,
                    DonVi       = donVi,
                    HanhDong    = hanhDong,
                    DoiTuong    = doiTuong,
                    DoiTuongId  = doiTuongId,
                    ChiTiet     = chiTiet,
                    DiaChiIP    = ip,
                    UserAgent   = userAgent,
                    ThoiGian    = DateTime.Now,
                    KetQua      = thanhCong ? "ThanhCong" : "ThatBai",
                    LyDoThatBai = lyDoThatBai
                };
                _context.AuditLogs.Add(log);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // Không để lỗi log ảnh hưởng đến nghiệp vụ chính
                _logger.LogError(ex, "Lỗi khi ghi nhật ký thao tác.");
            }
        }

        public async Task<List<AuditLog>> LayNhatKy(DateTime? tuNgay, DateTime? denNgay,
            string? userName, string? hanhDong, int trang = 1, int soLuong = 50)
        {
            var query = _context.AuditLogs.AsNoTracking().AsQueryable();

            if (tuNgay.HasValue)
                query = query.Where(a => a.ThoiGian >= tuNgay.Value.Date);
            if (denNgay.HasValue)
                query = query.Where(a => a.ThoiGian < denNgay.Value.Date.AddDays(1));
            if (!string.IsNullOrWhiteSpace(userName))
                query = query.Where(a => a.UserName != null && a.UserName.Contains(userName));
            if (!string.IsNullOrWhiteSpace(hanhDong))
                query = query.Where(a => a.HanhDong == hanhDong);

            return await query
                .OrderByDescending(a => a.ThoiGian)
                .Skip((trang - 1) * soLuong)
                .Take(soLuong)
                .ToListAsync();
        }

        public async Task<int> DemNhatKy(DateTime? tuNgay, DateTime? denNgay,
            string? userName, string? hanhDong)
        {
            var query = _context.AuditLogs.AsNoTracking().AsQueryable();

            if (tuNgay.HasValue)
                query = query.Where(a => a.ThoiGian >= tuNgay.Value.Date);
            if (denNgay.HasValue)
                query = query.Where(a => a.ThoiGian < denNgay.Value.Date.AddDays(1));
            if (!string.IsNullOrWhiteSpace(userName))
                query = query.Where(a => a.UserName != null && a.UserName.Contains(userName));
            if (!string.IsNullOrWhiteSpace(hanhDong))
                query = query.Where(a => a.HanhDong == hanhDong);

            return await query.CountAsync();
        }
    }
}
