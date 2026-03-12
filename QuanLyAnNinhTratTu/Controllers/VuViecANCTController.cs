using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyAnNinhTratTu.Data;
using QuanLyAnNinhTratTu.Models;
using QuanLyAnNinhTratTu.Services;

namespace QuanLyAnNinhTratTu.Controllers
{
    [Authorize]
    public class VuViecANCTController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IDanhMucService _dm;

        public VuViecANCTController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IDanhMucService danhMucService)
        {
            _context = context;
            _userManager = userManager;
            _dm = danhMucService;
        }

        public async Task<IActionResult> Index(string? tuKhoa, string? tinhTrang, DateTime? tuNgay, DateTime? denNgay)
        {
            var query = _context.VuViecANCTs.AsQueryable();

            if (!string.IsNullOrEmpty(tuKhoa))
                query = query.Where(v => v.TenVuViec.Contains(tuKhoa));
            if (!string.IsNullOrEmpty(tinhTrang))
                query = query.Where(v => v.TinhTrangGiaiQuyet == tinhTrang);
            if (tuNgay.HasValue)
                query = query.Where(v => v.NgayTiepNhan >= tuNgay.Value);
            if (denNgay.HasValue)
                query = query.Where(v => v.NgayTiepNhan <= denNgay.Value);

            if (User.IsInRole("TBCAX"))
            {
                var userId = _userManager.GetUserId(User);
                query = query.Where(v => v.NguoiTaoId == userId);
            }

            ViewBag.TuKhoa = tuKhoa;
            ViewBag.TinhTrang = tinhTrang;
            ViewBag.TuNgay = tuNgay?.ToString("yyyy-MM-dd");
            ViewBag.DenNgay = denNgay?.ToString("yyyy-MM-dd");
            ViewBag.DanhMucDonVi = await _dm.GetDonVisAsync();

            return View(await query.OrderByDescending(v => v.NgayTiepNhan).ToListAsync());
        }

        public async Task<IActionResult> Details(int id)
        {
            var vv = await _context.VuViecANCTs
                .Include(v => v.TuLieus)
                .Include(v => v.DeXuatSuas)
                .FirstOrDefaultAsync(v => v.Id == id);
            if (vv == null) return NotFound();
            return View(vv);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadDanhMucViewBag();
            return View(new VuViecANCT { NgayTiepNhan = DateTime.Now });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VuViecANCT model)
        {
            if (!ModelState.IsValid)
            {
                await LoadDanhMucViewBag();
                return View(model);
            }

            model.NguoiTaoId = _userManager.GetUserId(User);
            model.Cap = User.IsInRole("TBCAX") ? "Xa" : "Tinh";
            model.TrangThaiBaoCao = User.IsInRole("TBCAX") ? "ChuaBaoCao" : "DaBaoCao";
            model.MaVuViec = $"ANCT-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString()[..6].ToUpper()}";
            model.NgayTao = DateTime.Now;
            model.NgayCapNhat = DateTime.Now;

            _context.VuViecANCTs.Add(model);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Tiếp nhận vụ việc ANCT thành công! Bạn có thể thêm hồ sơ tài liệu ở bên phải.";
            return RedirectToAction("Edit", new { id = model.Id });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var vv = await _context.VuViecANCTs.FindAsync(id);
            if (vv == null) return NotFound();
            await LoadDanhMucViewBag();
            return View(vv);
        }

        private async Task LoadDanhMucViewBag()
        {
            ViewBag.DanhMucNhomVuViec = await _dm.GetNhomVuViecsAsync();
            ViewBag.DanhMucDonVi = await _dm.GetDonVisAsync();
            ViewBag.DanhMucBienPhap = await _dm.GetBienPhapXuLysAsync();
            ViewBag.DanhMucTinh = await _dm.GetTinhsAsync();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, VuViecANCT model)
        {
            if (id != model.Id) return NotFound();
            if (!ModelState.IsValid)
            {
                await LoadDanhMucViewBag();
                return View(model);
            }
            model.NgayCapNhat = DateTime.Now;
            _context.Update(model);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Cập nhật vụ việc ANCT thành công!";
            return RedirectToAction("Details", new { id = model.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var vv = await _context.VuViecANCTs.FindAsync(id);
            if (vv == null) return NotFound();
            if (User.IsInRole("TBCAX") && vv.TrangThaiBaoCao == "DaBaoCao")
            {
                TempData["Error"] = "Không thể xóa vụ việc đã báo cáo!";
                return RedirectToAction("Index");
            }
            _context.VuViecANCTs.Remove(vv);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Đã xóa vụ việc thành công!";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> BaoCaoLenCapTinh(int id)
        {
            var vv = await _context.VuViecANCTs.FindAsync(id);
            if (vv == null) return NotFound();
            vv.TrangThaiBaoCao = "DaBaoCao";
            vv.NgayCapNhat = DateTime.Now;
            await _context.SaveChangesAsync();
            TempData["Success"] = "Đã báo cáo vụ việc ANCT lên cấp tỉnh!";
            return RedirectToAction("Details", new { id });
        }

        [HttpPost]
        public async Task<IActionResult> XinPhepSua(int vvId, string noiDungCanSua, string? giaiTrinhLyDo)
        {
            _context.DeXuatSuaVuViecs.Add(new DeXuatSuaVuViec
            {
                VuViecANCTId = vvId,
                NoiDungCanSua = noiDungCanSua,
                GiaiTrinhLyDo = giaiTrinhLyDo,
                TrangThai = "DangYeuCau",
                NguoiDeXuatId = _userManager.GetUserId(User),
                NgayDeXuat = DateTime.Now
            });
            await _context.SaveChangesAsync();
            TempData["Success"] = "Đã gửi đề xuất xin sửa. Chờ phê duyệt.";
            return RedirectToAction("Details", new { id = vvId });
        }

        [HttpPost]
        [Authorize(Roles = "TBCAT,QuanTriVien")]
        public async Task<IActionResult> PheDuyetSua(int deXuatId, bool dongY)
        {
            var dx = await _context.DeXuatSuaVuViecs.FindAsync(deXuatId);
            if (dx == null) return NotFound();
            dx.TrangThai = dongY ? "DangSua" : "TuChoi";
            dx.NguoiPheDuyetId = _userManager.GetUserId(User);
            dx.NgayPheDuyet = DateTime.Now;
            await _context.SaveChangesAsync();
            TempData["Success"] = dongY ? "Đã đồng ý cho chỉnh sửa." : "Đã từ chối.";
            return RedirectToAction("Details", new { id = dx.VuViecANCTId });
        }
        // =========================================================
        // PANEL HỒ SƠ TÀI LIỆU
        // =========================================================

        [HttpGet]
        public async Task<IActionResult> GetTuLieu(int vuViecId)
        {
            var list = await _context.TuLieuANCTs
                .Where(t => t.VuViecANCTId == vuViecId && t.trang_thai != "deleted")
                .Select(t => new {
                    t.Id,
                    t.TenTuLieu,
                    t.DuongDanFile,
                    t.LoaiFile,
                    t.ngay_tao
                })
                .OrderBy(t => t.ngay_tao)
                .ToListAsync();
            return Json(list);
        }

        [HttpPost]
        public async Task<IActionResult> ThemTuLieu(int vuViecId, string tenTuLieu, string? loaiFile, IFormFile? fileUpload)
        {
            var tl = new TuLieuANCT
            {
                VuViecANCTId = vuViecId,
                TenTuLieu = tenTuLieu,
                LoaiFile = loaiFile,
                ngay_tao = DateTime.Now
            };

            if (fileUpload != null && fileUpload.Length > 0)
            {
                var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "ANCT");
                if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);
                
                var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(fileUpload.FileName)}";
                var filePath = Path.Combine(uploads, fileName);
                
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await fileUpload.CopyToAsync(stream);
                }
                tl.DuongDanFile = $"/uploads/ANCT/{fileName}";
            }

            _context.TuLieuANCTs.Add(tl);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> XoaTuLieu(int id)
        {
            var t = await _context.TuLieuANCTs.FindAsync(id);
            if (t != null)
            {
                _context.TuLieuANCTs.Remove(t);
                await _context.SaveChangesAsync();
                return Ok();
            }
            return NotFound();
        }
    }
}
