using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyAnNinhTratTu.Data;

namespace QuanLyAnNinhTratTu.Controllers
{
    [Authorize]
    public class ThongKeController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ThongKeController(ApplicationDbContext context) { _context = context; }

        public IActionResult Index() => View();

        // A04 - Trật tự xã hội
        public async Task<IActionResult> A04(int? nam, DateTime? tuNgay, DateTime? denNgay)
        {
            nam ??= DateTime.Now.Year;
            var query = _context.VuViecTTXHs.Where(v => v.NgayTiepNhan.Year == nam);
            if (tuNgay.HasValue) query = query.Where(v => v.NgayTiepNhan >= tuNgay.Value);
            if (denNgay.HasValue) query = query.Where(v => v.NgayTiepNhan <= denNgay.Value);

            ViewBag.Nam = nam;
            ViewBag.TongPhatHien = await query.CountAsync();
            ViewBag.TongKhoiTo = await query.Where(v => v.KetQuaXuLy == "Khởi tố bị can").CountAsync();
            ViewBag.TongXuLyHC = await query.Where(v => v.KetQuaXuLy == "Xử lý hành chính").CountAsync();
            ViewBag.TongKhamPha = await query.Where(v => v.KhamPha == true).CountAsync();
            ViewBag.TheoNhom = await query.GroupBy(v => v.NhomVuViec)
                .Select(g => new { Nhom = g.Key, SoLuong = g.Count() }).ToListAsync();
            return View();
        }

        // A13 - Tố giác, tin báo
        public async Task<IActionResult> A13(int? nam)
        {
            nam ??= DateTime.Now.Year;
            var query = _context.TinBaos.Where(t => t.NgayBaoCao != null && t.NgayBaoCao.Value.Year == nam);
            ViewBag.Nam = nam;
            ViewBag.TongTiepNhan = await query.CountAsync();
            ViewBag.DaGiaiQuyet = await query.Where(t => t.KetQuaXuLy != null).CountAsync();
            ViewBag.DaKhoiTo = await query.Where(t => t.KetQuaXuLy == "Ra quyết định khởi tố").CountAsync();
            ViewBag.KhongKhoiTo = await query.Where(t => t.KetQuaXuLy == "Ra quyết định không khởi tố").CountAsync();
            ViewBag.TamDinhChi = await query.Where(t => t.KetQuaXuLy == "Tạm đình chỉ").CountAsync();
            ViewBag.ChuaGiaiQuyet = await query.Where(t => t.KetQuaXuLy == null).CountAsync();
            return View();
        }



        // A02 - Biểu tình đình công (ANCT)
        public async Task<IActionResult> A02(int? nam)
        {
            nam ??= DateTime.Now.Year;
            var query = _context.VuViecANCTs.Where(v => v.NgayTiepNhan.Year == nam);
            ViewBag.Nam = nam;
            ViewBag.TongVuViec = await query.CountAsync();
            ViewBag.DaOnDinh = await query.Where(v => v.TinhTrangGiaiQuyet == "DaGiaiQuyetOnDinh").CountAsync();
            ViewBag.ChuaOnDinh = await query.Where(v => v.TinhTrangGiaiQuyet == "ChuaGiaiQuyetOnDinh").CountAsync();
            ViewBag.TongNguoiThamGia = await query.SumAsync(v => v.SoLuotNguoiThamGia);
            return View();
        }
    }
}
