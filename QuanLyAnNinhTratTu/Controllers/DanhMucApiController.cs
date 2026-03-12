using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyAnNinhTratTu.Data;

namespace QuanLyAnNinhTratTu.Controllers
{
    [Route("api/danhmuc")]
    public class DanhMucApiController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DanhMucApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Lấy danh sách Xã theo Tỉnh (AJAX cascade)
        [HttpGet("xa-by-tinh/{tinhId}")]
        public async Task<JsonResult> GetXaByTinh(int tinhId)
        {
            var data = await _context.DmXas
                .Where(x => x.TinhId == tinhId && x.trang_thai == "active")
                .OrderBy(x => x.TenXa)
                .Select(x => new { value = x.XaId, text = x.TenXa })
                .ToListAsync();
            return Json(data);
        }

        // Lấy danh sách Tên vụ việc/Tội danh theo Nhóm vụ việc (AJAX cascade)
        [HttpGet("tenvuviec-by-nhom/{nhomId}")]
        public async Task<JsonResult> GetTenVuViecByNhom(int nhomId)
        {
            var data = await _context.DmTenVuViecs
                .Where(t => t.NhomVuViecId == nhomId && t.trang_thai == "active")
                .OrderBy(t => t.ThuTuHienThi).ThenBy(t => t.TenVuViec)
                .Select(t => new
                {
                    value = t.TenVuViecId,
                    text = t.TenVuViec + (t.Dieu != null ? $" ({t.Dieu})" : "")
                })
                .ToListAsync();
            return Json(data);
        }

        // Lấy danh sách Đơn vị (cho dropdown)
        [HttpGet("donvi")]
        public async Task<JsonResult> GetDonVis()
        {
            var data = await _context.DmDonVis
                .Where(d => d.TrangThai == "active")
                .OrderBy(d => d.ThuTuHienThi).ThenBy(d => d.TenDonVi)
                .Select(d => new { value = d.DonViId, text = d.TenDonVi })
                .ToListAsync();
            return Json(data);
        }

        // Lấy toàn bộ Tỉnh (cho dropdown)
        [HttpGet("tinh")]
        public async Task<JsonResult> GetTinhs()
        {
            var data = await _context.DmTinhs
                .Where(t => t.trang_thai == "active")
                .OrderBy(t => t.TenTinh)
                .Select(t => new { value = t.TinhId, text = t.TenTinh })
                .ToListAsync();
            return Json(data);
        }

        // Lấy Nhóm vụ việc theo Phân loại
        [HttpGet("nhomvuviec-by-phanloai/{phanLoai}")]
        public async Task<JsonResult> GetNhomVuViecByPhanLoai(string phanLoai)
        {
            var data = await _context.DmNhomVuViecs
                .Where(n => n.PhanLoai == phanLoai && n.trang_thai == "active")
                .OrderBy(n => n.ThuTuHienThi).ThenBy(n => n.TenNhom)
                .Select(n => new { value = n.NhomVuViecId, text = n.TenNhom })
                .ToListAsync();
            return Json(data);
        }

        // Lấy Nhóm vụ việc
        [HttpGet("nhomvuviec")]
        public async Task<JsonResult> GetNhomVuViecs()
        {
            var data = await _context.DmNhomVuViecs
                .Where(n => n.trang_thai == "active")
                .OrderBy(n => n.ThuTuHienThi)
                .Select(n => new { value = n.NhomVuViecId, text = n.TenNhom })
                .ToListAsync();
            return Json(data);
        }
    }
}
