using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyAnNinhTratTu.Data;
using QuanLyAnNinhTratTu.Models;

namespace QuanLyAnNinhTratTu.Controllers
{
    [Authorize]
    public class BaoCaoController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        public BaoCaoController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        { _context = context; _userManager = userManager; }

        public async Task<IActionResult> Ngay(DateTime? ngay, string? donVi)
        {
            var ngayBC = ngay ?? DateTime.Today;
            ViewBag.NgayBC = ngayBC.ToString("yyyy-MM-dd");
            ViewBag.DonVi = donVi;

            var ttxh = await _context.VuViecTTXHs
                .Where(v => v.NgayTiepNhan.Date == ngayBC.Date && v.TrongBaoCaoNgay)
                .ToListAsync();
            var anct = await _context.VuViecANCTs
                .Where(v => v.NgayTiepNhan.Date == ngayBC.Date)
                .ToListAsync();
            var tinBao = await _context.TinBaos
                .Where(t => t.NgayBaoCao != null && t.NgayBaoCao.Value.Date == ngayBC.Date)
                .ToListAsync();
            var atgt = new List<object>();

            ViewBag.TTXH = ttxh;
            ViewBag.ANCT = anct;
            ViewBag.TinBao = tinBao;
            ViewBag.ATGT = atgt;
            ViewBag.NgayChinh = ngayBC;

            return View();
        }

        public async Task<IActionResult> Tuan(DateTime? tuNgay, DateTime? denNgay, string? donVi)
        {
            var tu = tuNgay ?? DateTime.Today.AddDays(-6);
            var den = denNgay ?? DateTime.Today;
            ViewBag.TuNgay = tu.ToString("yyyy-MM-dd");
            ViewBag.DenNgay = den.ToString("yyyy-MM-dd");

            var ttxh = await _context.VuViecTTXHs
                .Where(v => v.NgayTiepNhan.Date >= tu.Date && v.NgayTiepNhan.Date <= den.Date)
                .ToListAsync();
            var anct = await _context.VuViecANCTs
                .Where(v => v.NgayTiepNhan.Date >= tu.Date && v.NgayTiepNhan.Date <= den.Date)
                .ToListAsync();
            var tinBao = await _context.TinBaos
                .Where(t => t.NgayBaoCao != null
                         && t.NgayBaoCao.Value.Date >= tu.Date
                         && t.NgayBaoCao.Value.Date <= den.Date)
                .ToListAsync();

            ViewBag.TTXH = ttxh;
            ViewBag.ANCT = anct;
            ViewBag.TinBao = tinBao;
            ViewBag.TuNgayChinh = tu;
            ViewBag.DenNgayChinh = den;

            return View();
        }
    }
}
