using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyAnNinhTratTu.Data;

namespace QuanLyAnNinhTratTu.Controllers
{
    [Authorize]
    public class TraCuuController : Controller
    {
        private readonly ApplicationDbContext _context;
        public TraCuuController(ApplicationDbContext context) { _context = context; }

        public IActionResult Index() => View();

        public async Task<IActionResult> VuViecTTXH(string? tuKhoa, string? nhomVuViec, DateTime? tuNgay, DateTime? denNgay)
        {
            var query = _context.VuViecTTXHs.AsQueryable();
            if (!string.IsNullOrEmpty(tuKhoa))
                query = query.Where(v => v.TenVuViec.Contains(tuKhoa) || v.MaVuViec.Contains(tuKhoa));
            if (!string.IsNullOrEmpty(nhomVuViec))
                query = query.Where(v => v.NhomVuViec == nhomVuViec);
            if (tuNgay.HasValue) query = query.Where(v => v.NgayTiepNhan >= tuNgay.Value);
            if (denNgay.HasValue) query = query.Where(v => v.NgayTiepNhan <= denNgay.Value);
            return View(await query.OrderByDescending(v => v.NgayTiepNhan).Take(200).ToListAsync());
        }

        public async Task<IActionResult> DoiTuongCaNhan(string? hoTen, string? soCCCD)
        {
            var query = _context.DoiTuongCaNhans.AsQueryable();
            if (!string.IsNullOrEmpty(hoTen)) query = query.Where(d => d.HoTen != null && d.HoTen.Contains(hoTen));
            if (!string.IsNullOrEmpty(soCCCD)) query = query.Where(d => d.SoCMT == soCCCD);
            return View(await query.Take(200).ToListAsync());
        }


        public async Task<IActionResult> TinBao(string? tuKhoa, DateTime? tuNgay, DateTime? denNgay)
        {
            var query = _context.TinBaos.AsQueryable();
            if (!string.IsNullOrEmpty(tuKhoa))
                query = query.Where(t => t.TenNguoiToGiac.Contains(tuKhoa) || (t.NoiDungTinBao != null && t.NoiDungTinBao.Contains(tuKhoa)));
            if (tuNgay.HasValue) query = query.Where(t => t.NgayTiepNhan >= tuNgay.Value);
            if (denNgay.HasValue) query = query.Where(t => t.NgayTiepNhan <= denNgay.Value);
            return View(await query.OrderByDescending(t => t.NgayTiepNhan).Take(200).ToListAsync());
        }
    }
}
