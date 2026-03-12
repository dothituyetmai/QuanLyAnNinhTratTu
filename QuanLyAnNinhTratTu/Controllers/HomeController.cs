using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyAnNinhTratTu.Data;

namespace QuanLyAnNinhTratTu.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TongVuViecTTXH = await _context.VuViecTTXHs.CountAsync();
            ViewBag.TongVuViecANCT = await _context.VuViecANCTs.CountAsync();
            ViewBag.VuViecHomNay = await _context.VuViecTTXHs
                .Where(v => v.NgayTiepNhan.Date == DateTime.Today)
                .CountAsync();
            return View();
        }
    }
}
