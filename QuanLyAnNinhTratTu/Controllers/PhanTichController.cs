using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyAnNinhTratTu.Data;

namespace QuanLyAnNinhTratTu.Controllers
{
    [Authorize]
    public class PhanTichController : Controller
    {
        private readonly ApplicationDbContext _context;
        public PhanTichController(ApplicationDbContext context) { _context = context; }

        public IActionResult Index() => View();

        [HttpGet]
        public async Task<IActionResult> GetChartData(int nam, string loai)
        {
            nam = nam == 0 ? DateTime.Now.Year : nam;
            var data = new int[12];

            for (int i = 1; i <= 12; i++)
            {
                if (loai == "TTXH")
                    data[i - 1] = await _context.VuViecTTXHs
                        .Where(v => v.NgayTiepNhan.Year == nam && v.NgayTiepNhan.Month == i).CountAsync();
                else if (loai == "ANCT")
                    data[i - 1] = await _context.VuViecANCTs
                        .Where(v => v.NgayTiepNhan.Year == nam && v.NgayTiepNhan.Month == i).CountAsync();
                else if (loai == "TinBao")
                    data[i - 1] = await _context.TinBaos
                        .Where(t => t.NgayBaoCao != null
                                 && t.NgayBaoCao.Value.Year == nam
                                 && t.NgayBaoCao.Value.Month == i).CountAsync();
            }
            return Json(new { nam, loai, data });
        }
    }
}
