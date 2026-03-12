using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyAnNinhTratTu.Data;
using QuanLyAnNinhTratTu.Models;

namespace QuanLyAnNinhTratTu.Controllers
{
    [Authorize]
    public class DanhMucController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DanhMucController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ============================================================
        // TỈNH / THÀNH PHỐ
        // ============================================================
        public async Task<IActionResult> Tinh(string? search, string? trangThai)
        {
            var query = _context.DmTinhs.AsQueryable();
            if (!string.IsNullOrEmpty(search))
                query = query.Where(t => t.TenTinh!.Contains(search));
            if (!string.IsNullOrEmpty(trangThai))
                query = query.Where(t => t.trang_thai == trangThai);

            ViewBag.Search = search;
            ViewBag.TrangThai = trangThai;
            var list = await query.OrderBy(t => t.TenTinh).ToListAsync();
            return View(list);
        }

        [HttpPost]
        public async Task<IActionResult> TinhCreate(DmTinh model)
        {
            model.trang_thai = "active";
            model.ngay_tao = DateTime.Now;
            _context.DmTinhs.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Tinh));
        }

        [HttpPost]
        public async Task<IActionResult> TinhEdit(DmTinh model)
        {
            var item = await _context.DmTinhs.FindAsync(model.TinhId);
            if (item != null)
            {
                item.TenTinh = model.TenTinh;
                item.ngay_sua = DateTime.Now;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Tinh));
        }

        [HttpPost]
        public async Task<IActionResult> TinhToggle(int id)
        {
            var item = await _context.DmTinhs.FindAsync(id);
            if (item != null)
            {
                item.trang_thai = item.trang_thai == "active" ? "inactive" : "active";
                item.ngay_sua = DateTime.Now;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Tinh));
        }

        [HttpPost]
        public async Task<IActionResult> TinhDeleteBulk(List<int> ids)
        {
            if (ids != null && ids.Any())
            {
                var items = await _context.DmTinhs.Where(x => ids.Contains(x.TinhId)).ToListAsync();
                _context.DmTinhs.RemoveRange(items);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Tinh));
        }

        // ============================================================
        // PHƯỜNG / XÃ / THỊ TRẤN
        // ============================================================
        public async Task<IActionResult> Xa(int? tinhId, string? search, string? trangThai)
        {
            var query = _context.DmXas.AsQueryable();
            if (tinhId.HasValue)
                query = query.Where(x => x.TinhId == tinhId);
            if (!string.IsNullOrEmpty(search))
                query = query.Where(x => x.TenXa!.Contains(search));
            if (!string.IsNullOrEmpty(trangThai))
                query = query.Where(x => x.trang_thai == trangThai);

            ViewBag.DsTinh = await _context.DmTinhs.Where(t => t.trang_thai == "active")
                .OrderBy(t => t.TenTinh).ToListAsync();
            ViewBag.SelectedTinhId = tinhId;
            ViewBag.Search = search;
            ViewBag.TrangThai = trangThai;

            var list = await query.OrderBy(x => x.TenXa).ToListAsync();
            return View(list);
        }

        [HttpPost]
        public async Task<IActionResult> XaCreate(DmXa model)
        {
            model.trang_thai = "active";
            model.ngay_tao = DateTime.Now;
            _context.DmXas.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Xa));
        }

        [HttpPost]
        public async Task<IActionResult> XaEdit(DmXa model)
        {
            var item = await _context.DmXas.FindAsync(model.XaId);
            if (item != null)
            {
                item.TenXa = model.TenXa;
                item.TinhId = model.TinhId;
                item.ngay_sua = DateTime.Now;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Xa));
        }

        [HttpPost]
        public async Task<IActionResult> XaToggle(int id)
        {
            var item = await _context.DmXas.FindAsync(id);
            if (item != null)
            {
                item.trang_thai = item.trang_thai == "active" ? "inactive" : "active";
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Xa));
        }

        [HttpPost]
        public async Task<IActionResult> XaDeleteBulk(List<int> ids)
        {
            if (ids != null && ids.Any())
            {
                var items = await _context.DmXas.Where(x => ids.Contains(x.XaId)).ToListAsync();
                _context.DmXas.RemoveRange(items);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Xa));
        }

        // ============================================================
        // NHÓM VỤ VIỆC
        // ============================================================
        public async Task<IActionResult> NhomVuViec(string? search, string? trangThai, string? phanLoai)
        {
            var query = _context.DmNhomVuViecs.AsQueryable();
            if (!string.IsNullOrEmpty(phanLoai))
                query = query.Where(n => n.PhanLoai == phanLoai);
            if (!string.IsNullOrEmpty(search))
                query = query.Where(n => n.TenNhom!.Contains(search));
            if (!string.IsNullOrEmpty(trangThai))
                query = query.Where(n => n.trang_thai == trangThai);

            ViewBag.Search = search;
            ViewBag.TrangThai = trangThai;
            ViewBag.PhanLoai = phanLoai;
            var list = await query.OrderBy(n => n.ThuTuHienThi).ThenBy(n => n.TenNhom).ToListAsync();
            return View(list);
        }

        [HttpPost]
        public async Task<IActionResult> NhomVuViecCreate(DmNhomVuViec model)
        {
            model.trang_thai = "active";
            model.ngay_tao = DateTime.Now;
            _context.DmNhomVuViecs.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(NhomVuViec));
        }

        [HttpPost]
        public async Task<IActionResult> NhomVuViecEdit(DmNhomVuViec model)
        {
            var item = await _context.DmNhomVuViecs.FindAsync(model.NhomVuViecId);
            if (item != null)
            {
                item.TenNhom = model.TenNhom;
                item.PhanLoai = model.PhanLoai;
                item.ThuTuHienThi = model.ThuTuHienThi;
                item.ngay_sua = DateTime.Now;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(NhomVuViec));
        }

        [HttpPost]
        public async Task<IActionResult> NhomVuViecToggle(int id)
        {
            var item = await _context.DmNhomVuViecs.FindAsync(id);
            if (item != null)
            {
                item.trang_thai = item.trang_thai == "active" ? "inactive" : "active";
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(NhomVuViec));
        }

        [HttpPost]
        public async Task<IActionResult> NhomVuViecDeleteBulk(List<int> ids)
        {
            if (ids != null && ids.Any())
            {
                var items = await _context.DmNhomVuViecs.Where(x => ids.Contains(x.NhomVuViecId)).ToListAsync();
                _context.DmNhomVuViecs.RemoveRange(items);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(NhomVuViec));
        }

        // ============================================================
        // TÊN VỤ VIỆC / TỘI DANH
        // ============================================================
        public async Task<IActionResult> TenVuViec(int? nhomId, string? search, string? trangThai)
        {
            var query = _context.DmTenVuViecs.AsQueryable();
            if (nhomId.HasValue)
                query = query.Where(t => t.NhomVuViecId == nhomId);
            if (!string.IsNullOrEmpty(search))
                query = query.Where(t => t.TenVuViec!.Contains(search) || t.TenToiDanh!.Contains(search));
            if (!string.IsNullOrEmpty(trangThai))
                query = query.Where(t => t.trang_thai == trangThai);

            ViewBag.DsNhom = await _context.DmNhomVuViecs.Where(n => n.trang_thai == "active")
                .OrderBy(n => n.ThuTuHienThi).ToListAsync();
            ViewBag.SelectedNhomId = nhomId;
            ViewBag.Search = search;
            ViewBag.TrangThai = trangThai;

            var list = await query.OrderBy(t => t.NhomVuViecId).ThenBy(t => t.ThuTuHienThi).ThenBy(t => t.TenVuViec).ToListAsync();
            return View(list);
        }

        [HttpPost]
        public async Task<IActionResult> TenVuViecCreate(DmTenVuViec model)
        {
            model.trang_thai = "active";
            model.ngay_tao = DateTime.Now;
            _context.DmTenVuViecs.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(TenVuViec));
        }

        [HttpPost]
        public async Task<IActionResult> TenVuViecEdit(DmTenVuViec model)
        {
            var item = await _context.DmTenVuViecs.FindAsync(model.TenVuViecId);
            if (item != null)
            {
                item.TenVuViec = model.TenVuViec;
                item.TenToiDanh = model.TenToiDanh;
                item.Dieu = model.Dieu;
                item.NhomVuViecId = model.NhomVuViecId;
                item.ThuTuHienThi = model.ThuTuHienThi;
                item.ngay_sua = DateTime.Now;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(TenVuViec));
        }

        [HttpPost]
        public async Task<IActionResult> TenVuViecToggle(int id)
        {
            var item = await _context.DmTenVuViecs.FindAsync(id);
            if (item != null)
            {
                item.trang_thai = item.trang_thai == "active" ? "inactive" : "active";
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(TenVuViec));
        }

        [HttpPost]
        public async Task<IActionResult> TenVuViecDeleteBulk(List<int> ids)
        {
            if (ids != null && ids.Any())
            {
                var items = await _context.DmTenVuViecs.Where(x => ids.Contains(x.TenVuViecId)).ToListAsync();
                _context.DmTenVuViecs.RemoveRange(items);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(TenVuViec));
        }

        // ============================================================
        // ĐƠN VỊ / CƠ QUAN
        // ============================================================
        public async Task<IActionResult> DonVi(string? search, string? trangThai, string? sortBy, string? sortDir)
        {
            var query = _context.DmDonVis.AsQueryable();
            if (!string.IsNullOrEmpty(search))
                query = query.Where(d => d.TenDonVi!.Contains(search) || d.KyHieuDonVi!.Contains(search));
            if (!string.IsNullOrEmpty(trangThai))
                query = query.Where(d => d.TrangThai == trangThai);

            ViewBag.Search = search;
            ViewBag.TrangThai = trangThai;
            ViewBag.SortBy = sortBy;
            ViewBag.SortDir = sortDir ?? "asc";
            ViewBag.DsDonViCha = await _context.DmDonVis
                .Where(d => d.TrangThai == "active" && d.IsRoot == true)
                .OrderBy(d => d.TenDonVi).ToListAsync();

            bool desc = sortDir == "desc";
            query = sortBy switch
            {
                "ten"    => desc ? query.OrderByDescending(d => d.TenDonVi) : query.OrderBy(d => d.TenDonVi),
                "kyhieu" => desc ? query.OrderByDescending(d => d.KyHieuDonVi) : query.OrderBy(d => d.KyHieuDonVi),
                "cap"    => desc ? query.OrderByDescending(d => d.IsRoot) : query.OrderBy(d => d.IsRoot),
                _        => query.OrderBy(d => d.IsRoot == true ? 0 : 1).ThenBy(d => d.DonViChaId).ThenBy(d => d.ThuTuHienThi)
            };

            var list = await query.ToListAsync();
            return View(list);
        }

        [HttpPost]
        public async Task<IActionResult> DonViCreate(DmDonVi model)
        {
            model.TrangThai = "active";
            model.NgayTao = DateTime.Now;
            _context.DmDonVis.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(DonVi));
        }

        [HttpPost]
        public async Task<IActionResult> DonViEdit(DmDonVi model)
        {
            var item = await _context.DmDonVis.FindAsync(model.DonViId);
            if (item != null)
            {
                item.TenDonVi = model.TenDonVi;
                item.KyHieuDonVi = model.KyHieuDonVi;
                item.DonViChaId = model.DonViChaId;
                item.ThuTuHienThi = model.ThuTuHienThi;
                item.TenHienThi = model.TenHienThi;
                item.TenDiaDiem = model.TenDiaDiem;
                item.IsRoot = model.IsRoot;
                item.NgaySua = DateTime.Now;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(DonVi));
        }

        [HttpPost]
        public async Task<IActionResult> DonViToggle(int id)
        {
            var item = await _context.DmDonVis.FindAsync(id);
            if (item != null)
            {
                item.TrangThai = item.TrangThai == "active" ? "inactive" : "active";
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(DonVi));
        }

        [HttpPost]
        public async Task<IActionResult> DonViDeleteBulk(List<int> ids)
        {
            if (ids != null && ids.Any())
            {
                var items = await _context.DmDonVis.Where(x => ids.Contains(x.DonViId)).ToListAsync();
                _context.DmDonVis.RemoveRange(items);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(DonVi));
        }

        // ============================================================
        // NGUỒN TIN
        // ============================================================
        public async Task<IActionResult> NguonTin(string? search, string? trangThai)
        {
            var query = _context.DmNguonTins.AsQueryable();
            if (!string.IsNullOrEmpty(search))
                query = query.Where(n => n.TenNguonTin!.Contains(search));
            if (!string.IsNullOrEmpty(trangThai))
                query = query.Where(n => n.trang_thai == trangThai);
            ViewBag.Search = search; ViewBag.TrangThai = trangThai;
            var list = await query.OrderBy(n => n.TenNguonTin).ToListAsync();
            return View(list);
        }

        [HttpPost]
        public async Task<IActionResult> NguonTinCreate(DmNguonTin model)
        {
            model.trang_thai = "active"; model.ngay_tao = DateTime.Now;
            _context.DmNguonTins.Add(model); await _context.SaveChangesAsync();
            return RedirectToAction(nameof(NguonTin));
        }

        [HttpPost]
        public async Task<IActionResult> NguonTinEdit(DmNguonTin model)
        {
            var item = await _context.DmNguonTins.FindAsync(model.NguonTinId);
            if (item != null) { item.TenNguonTin = model.TenNguonTin; item.ngay_sua = DateTime.Now; await _context.SaveChangesAsync(); }
            return RedirectToAction(nameof(NguonTin));
        }

        [HttpPost]
        public async Task<IActionResult> NguonTinToggle(int id)
        {
            var item = await _context.DmNguonTins.FindAsync(id);
            if (item != null) { item.trang_thai = item.trang_thai == "active" ? "inactive" : "active"; await _context.SaveChangesAsync(); }
            return RedirectToAction(nameof(NguonTin));
        }

        [HttpPost]
        public async Task<IActionResult> NguonTinDeleteBulk(List<int> ids)
        {
            if (ids != null && ids.Any())
            {
                var items = await _context.DmNguonTins.Where(x => ids.Contains(x.NguonTinId)).ToListAsync();
                _context.DmNguonTins.RemoveRange(items);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(NguonTin));
        }

        // ============================================================
        // BIỆN PHÁP XỬ LÝ
        // ============================================================
        public async Task<IActionResult> BienPhapXuLy(string? search, string? trangThai)
        {
            var query = _context.DmBienPhapXuLys.AsQueryable();
            if (!string.IsNullOrEmpty(search)) query = query.Where(b => b.TenBienPhap!.Contains(search));
            if (!string.IsNullOrEmpty(trangThai)) query = query.Where(b => b.trang_thai == trangThai);
            ViewBag.Search = search; ViewBag.TrangThai = trangThai;
            var list = await query.OrderBy(b => b.TenBienPhap).ToListAsync();
            return View(list);
        }

        [HttpPost]
        public async Task<IActionResult> BienPhapXuLyCreate(DmBienPhapXuLy model)
        {
            model.trang_thai = "active"; model.ngay_tao = DateTime.Now;
            _context.DmBienPhapXuLys.Add(model); await _context.SaveChangesAsync();
            return RedirectToAction(nameof(BienPhapXuLy));
        }

        [HttpPost]
        public async Task<IActionResult> BienPhapXuLyEdit(DmBienPhapXuLy model)
        {
            var item = await _context.DmBienPhapXuLys.FindAsync(model.BienPhapXuLyId);
            if (item != null) { item.TenBienPhap = model.TenBienPhap; item.ngay_sua = DateTime.Now; await _context.SaveChangesAsync(); }
            return RedirectToAction(nameof(BienPhapXuLy));
        }

        [HttpPost]
        public async Task<IActionResult> BienPhapXuLyToggle(int id)
        {
            var item = await _context.DmBienPhapXuLys.FindAsync(id);
            if (item != null) { item.trang_thai = item.trang_thai == "active" ? "inactive" : "active"; await _context.SaveChangesAsync(); }
            return RedirectToAction(nameof(BienPhapXuLy));
        }

        [HttpPost]
        public async Task<IActionResult> BienPhapXuLyDeleteBulk(List<int> ids)
        {
            if (ids != null && ids.Any())
            {
                var items = await _context.DmBienPhapXuLys.Where(x => ids.Contains(x.BienPhapXuLyId)).ToListAsync();
                _context.DmBienPhapXuLys.RemoveRange(items);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(BienPhapXuLy));
        }

        // ============================================================
        // KẾT QUẢ XỬ LÝ VỤ VIỆC
        // ============================================================
        public async Task<IActionResult> KetQuaXuLy(string? search, string? trangThai)
        {
            var query = _context.DmKetQuaXuLyVuViecs.AsQueryable();
            if (!string.IsNullOrEmpty(search)) query = query.Where(k => k.TenKetQuaXuLy!.Contains(search));
            if (!string.IsNullOrEmpty(trangThai)) query = query.Where(k => k.trang_thai == trangThai);
            ViewBag.Search = search; ViewBag.TrangThai = trangThai;
            var list = await query.OrderBy(k => k.TenKetQuaXuLy).ToListAsync();
            return View(list);
        }

        [HttpPost]
        public async Task<IActionResult> KetQuaXuLyCreate(DmKetQuaXuLyVuViec model)
        {
            model.trang_thai = "active"; model.ngay_tao = DateTime.Now;
            _context.DmKetQuaXuLyVuViecs.Add(model); await _context.SaveChangesAsync();
            return RedirectToAction(nameof(KetQuaXuLy));
        }

        [HttpPost]
        public async Task<IActionResult> KetQuaXuLyEdit(DmKetQuaXuLyVuViec model)
        {
            var item = await _context.DmKetQuaXuLyVuViecs.FindAsync(model.KetQuaXuLyId);
            if (item != null) { item.TenKetQuaXuLy = model.TenKetQuaXuLy; item.ngay_sua = DateTime.Now; await _context.SaveChangesAsync(); }
            return RedirectToAction(nameof(KetQuaXuLy));
        }

        [HttpPost]
        public async Task<IActionResult> KetQuaXuLyToggle(int id)
        {
            var item = await _context.DmKetQuaXuLyVuViecs.FindAsync(id);
            if (item != null) { item.trang_thai = item.trang_thai == "active" ? "inactive" : "active"; await _context.SaveChangesAsync(); }
            return RedirectToAction(nameof(KetQuaXuLy));
        }

        [HttpPost]
        public async Task<IActionResult> KetQuaXuLyDeleteBulk(List<int> ids)
        {
            if (ids != null && ids.Any())
            {
                var items = await _context.DmKetQuaXuLyVuViecs.Where(x => ids.Contains(x.KetQuaXuLyId)).ToListAsync();
                _context.DmKetQuaXuLyVuViecs.RemoveRange(items);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(KetQuaXuLy));
        }
        // ============================================================
        // LOẠI TƯ LIỆU
        // ============================================================
        public async Task<IActionResult> LoaiTuLieu(string? search, string? trangThai)
        {
            var query = _context.DmLoaiTuLieus.AsQueryable();
            if (!string.IsNullOrEmpty(search)) query = query.Where(l => l.TenLoaiTuLieu.Contains(search));
            if (!string.IsNullOrEmpty(trangThai)) query = query.Where(l => l.trang_thai == trangThai);
            ViewBag.Search = search; ViewBag.TrangThai = trangThai;
            var list = await query.OrderBy(l => l.TenLoaiTuLieu).ToListAsync();
            return View(list);
        }

        [HttpPost]
        public async Task<IActionResult> LoaiTuLieuCreate(DmLoaiTuLieu model)
        {
            model.trang_thai = "active"; model.ngay_tao = DateTime.Now;
            _context.DmLoaiTuLieus.Add(model); await _context.SaveChangesAsync();
            return RedirectToAction(nameof(LoaiTuLieu));
        }

        [HttpPost]
        public async Task<IActionResult> LoaiTuLieuEdit(DmLoaiTuLieu model)
        {
            var item = await _context.DmLoaiTuLieus.FindAsync(model.LoaiTuLieuId);
            if (item != null)
            {
                item.TenLoaiTuLieu = model.TenLoaiTuLieu;
                item.GhiChu = model.GhiChu;
                item.ngay_sua = DateTime.Now;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(LoaiTuLieu));
        }

        [HttpPost]
        public async Task<IActionResult> LoaiTuLieuToggle(int id)
        {
            var item = await _context.DmLoaiTuLieus.FindAsync(id);
            if (item != null) { item.trang_thai = item.trang_thai == "active" ? "inactive" : "active"; await _context.SaveChangesAsync(); }
            return RedirectToAction(nameof(LoaiTuLieu));
        }

        [HttpPost]
        public async Task<IActionResult> LoaiTuLieuDeleteBulk(List<int> ids)
        {
            if (ids != null && ids.Any())
            {
                var items = await _context.DmLoaiTuLieus.Where(x => ids.Contains(x.LoaiTuLieuId)).ToListAsync();
                _context.DmLoaiTuLieus.RemoveRange(items);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(LoaiTuLieu));
        }
        // ============================================================
        // ĐOÀN THỂ
        // ============================================================
        public async Task<IActionResult> DoanThe(string? search, string? trangThai)
        {
            var query = _context.DmDoanThes.AsQueryable();
            if (!string.IsNullOrEmpty(search)) query = query.Where(d => d.TenDoanThe.Contains(search));
            if (!string.IsNullOrEmpty(trangThai)) query = query.Where(d => d.trang_thai == trangThai);
            ViewBag.Search = search; ViewBag.TrangThai = trangThai;
            var list = await query.OrderBy(d => d.ThuTuHienThi).ThenBy(d => d.TenDoanThe).ToListAsync();
            return View(list);
        }

        [HttpPost]
        public async Task<IActionResult> DoanTheCreate(DmDoanThe model)
        {
            model.trang_thai = "active"; model.ngay_tao = DateTime.Now;
            _context.DmDoanThes.Add(model); await _context.SaveChangesAsync();
            return RedirectToAction(nameof(DoanThe));
        }

        [HttpPost]
        public async Task<IActionResult> DoanTheEdit(DmDoanThe model)
        {
            var item = await _context.DmDoanThes.FindAsync(model.DoanTheId);
            if (item != null)
            {
                item.TenDoanThe = model.TenDoanThe;
                item.GhiChu = model.GhiChu;
                item.ngay_sua = DateTime.Now;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(DoanThe));
        }

        [HttpPost]
        public async Task<IActionResult> DoanTheToggle(int id)
        {
            var item = await _context.DmDoanThes.FindAsync(id);
            if (item != null) { item.trang_thai = item.trang_thai == "active" ? "inactive" : "active"; await _context.SaveChangesAsync(); }
            return RedirectToAction(nameof(DoanThe));
        }

        [HttpPost]
        public async Task<IActionResult> DoanTheDeleteBulk(List<int> ids)
        {
            if (ids != null && ids.Any())
            {
                var items = await _context.DmDoanThes.Where(x => ids.Contains(x.DoanTheId)).ToListAsync();
                _context.DmDoanThes.RemoveRange(items);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(DoanThe));
        }

        // ==========================================
        // QUỐC TỊCH
        // ==========================================
        public async Task<IActionResult> QuocTich(string search, string trangThai)
        {
            ViewBag.Search = search;
            ViewBag.TrangThai = trangThai;

            var query = _context.DmQuocTichs.AsQueryable();

            if (!string.IsNullOrEmpty(search))
                query = query.Where(x => x.TenQuocTich.Contains(search));

            if (!string.IsNullOrEmpty(trangThai))
                query = query.Where(x => x.trang_thai == trangThai);

            var list = await query.OrderByDescending(x => x.QuocTichId).ToListAsync();
            return View(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> QuocTichCreate(string TenQuocTich, string GhiChu)
        {
            if (!string.IsNullOrEmpty(TenQuocTich))
            {
                var item = new DmQuocTich
                {
                    TenQuocTich = TenQuocTich,
                    GhiChu = GhiChu,
                    trang_thai = "active",
                    ngay_tao = DateTime.Now
                };
                _context.DmQuocTichs.Add(item);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(QuocTich));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> QuocTichEdit(int QuocTichId, string TenQuocTich, string GhiChu)
        {
            var item = await _context.DmQuocTichs.FindAsync(QuocTichId);
            if (item != null)
            {
                item.TenQuocTich = TenQuocTich;
                item.GhiChu = GhiChu;
                item.ngay_sua = DateTime.Now;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(QuocTich));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> QuocTichToggle(int id)
        {
            var item = await _context.DmQuocTichs.FindAsync(id);
            if (item != null)
            {
                item.trang_thai = item.trang_thai == "active" ? "inactive" : "active";
                item.ngay_sua = DateTime.Now;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(QuocTich));
        }

        [HttpPost]
        public async Task<IActionResult> QuocTichDeleteBulk(List<int> ids)
        {
            if (ids != null && ids.Any())
            {
                var items = await _context.DmQuocTichs.Where(x => ids.Contains(x.QuocTichId)).ToListAsync();
                _context.DmQuocTichs.RemoveRange(items);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(QuocTich));
        }

        // ==========================================
        // ĐƠN VỊ TÍNH
        // ==========================================
        public async Task<IActionResult> DonViTinh(string? search, string? trangThai)
        {
            ViewBag.Search = search;
            ViewBag.TrangThai = trangThai;

            var query = _context.DmDonViTinhs.AsQueryable();
            if (!string.IsNullOrEmpty(search))
                query = query.Where(x => x.TenDonViTinh.Contains(search));
            if (!string.IsNullOrEmpty(trangThai))
                query = query.Where(x => x.trang_thai == trangThai);

            var list = await query.OrderBy(x => x.TenDonViTinh).ToListAsync();
            return View(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DonViTinhCreate(string TenDonViTinh, string? GhiChu)
        {
            if (!string.IsNullOrEmpty(TenDonViTinh))
            {
                var item = new DmDonViTinh
                {
                    TenDonViTinh = TenDonViTinh,
                    GhiChu = GhiChu,
                    trang_thai = "active",
                    ngay_tao = DateTime.Now
                };
                _context.DmDonViTinhs.Add(item);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(DonViTinh));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DonViTinhEdit(int DonViTinhId, string TenDonViTinh, string? GhiChu)
        {
            var item = await _context.DmDonViTinhs.FindAsync(DonViTinhId);
            if (item != null)
            {
                item.TenDonViTinh = TenDonViTinh;
                item.GhiChu = GhiChu;
                item.ngay_sua = DateTime.Now;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(DonViTinh));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DonViTinhToggle(int id)
        {
            var item = await _context.DmDonViTinhs.FindAsync(id);
            if (item != null)
            {
                item.trang_thai = item.trang_thai == "active" ? "inactive" : "active";
                item.ngay_sua = DateTime.Now;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(DonViTinh));
        }

        [HttpPost]
        public async Task<IActionResult> DonViTinhDeleteBulk(List<int> ids)
        {
            if (ids != null && ids.Any())
            {
                var items = await _context.DmDonViTinhs.Where(x => ids.Contains(x.DonViTinhId)).ToListAsync();
                _context.DmDonViTinhs.RemoveRange(items);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(DonViTinh));
        }

        // ==========================================
        // LOẠI TÀI SẢN
        // ==========================================
        public async Task<IActionResult> LoaiTaiSan(string search, string trangThai)
        {
            ViewBag.Search = search;
            ViewBag.TrangThai = trangThai;
            ViewBag.DsDonViTinh = await _context.DmDonViTinhs
                .Where(d => d.trang_thai == "active")
                .OrderBy(d => d.TenDonViTinh)
                .ToListAsync();

            var query = _context.DmLoaiTaiSans.AsQueryable();

            if (!string.IsNullOrEmpty(search))
                query = query.Where(x => x.TenTaiSan.Contains(search));

            if (!string.IsNullOrEmpty(trangThai))
                query = query.Where(x => x.trang_thai == trangThai);

            var list = await query.OrderByDescending(x => x.LoaiTaiSanId).ToListAsync();
            return View(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LoaiTaiSanCreate(string TenTaiSan, short TaiSan_HienVat, int DonViTinh)
        {
            if (!string.IsNullOrEmpty(TenTaiSan))
            {
                var item = new DmLoaiTaiSan
                {
                    TenTaiSan = TenTaiSan,
                    TaiSan_HienVat = TaiSan_HienVat,
                    DonViTinh = DonViTinh,
                    trang_thai = "active",
                    ngay_tao = DateTime.Now
                };
                _context.DmLoaiTaiSans.Add(item);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(LoaiTaiSan));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LoaiTaiSanEdit(int LoaiTaiSanId, string TenTaiSan, short TaiSan_HienVat, int DonViTinh)
        {
            var item = await _context.DmLoaiTaiSans.FindAsync(LoaiTaiSanId);
            if (item != null)
            {
                item.TenTaiSan = TenTaiSan;
                item.TaiSan_HienVat = TaiSan_HienVat;
                item.DonViTinh = DonViTinh;
                item.ngay_sua = DateTime.Now;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(LoaiTaiSan));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LoaiTaiSanToggle(int id)
        {
            var item = await _context.DmLoaiTaiSans.FindAsync(id);
            if (item != null)
            {
                item.trang_thai = item.trang_thai == "active" ? "inactive" : "active";
                item.ngay_sua = DateTime.Now;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(LoaiTaiSan));
        }

        [HttpPost]
        public async Task<IActionResult> LoaiTaiSanDeleteBulk(List<int> ids)
        {
            if (ids != null && ids.Any())
            {
                var items = await _context.DmLoaiTaiSans.Where(x => ids.Contains(x.LoaiTaiSanId)).ToListAsync();
                _context.DmLoaiTaiSans.RemoveRange(items);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(LoaiTaiSan));
        }

        // ==========================================
        // TÌNH TRẠNG THIỆT HẠI VỀ NGƯỜI
        // ==========================================
        public async Task<IActionResult> TinhTrangThietHaiVeNguoi(string? search, string? trangThai)
        {
            ViewBag.Search = search;
            ViewBag.TrangThai = trangThai;

            var query = _context.DmTinhTrangThietHaiVeNguois.AsQueryable();

            if (!string.IsNullOrEmpty(search))
                query = query.Where(x => x.TenTinhTrang != null && x.TenTinhTrang.Contains(search));

            if (!string.IsNullOrEmpty(trangThai))
                query = query.Where(x => x.trang_thai == trangThai);

            var list = await query.OrderByDescending(x => x.TinhTrangId).ToListAsync();
            return View(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TinhTrangThietHaiVeNguoiCreate(string TenTinhTrang)
        {
            if (!string.IsNullOrEmpty(TenTinhTrang))
            {
                var item = new DmTinhTrangThietHaiVeNguoi
                {
                    TenTinhTrang = TenTinhTrang,
                    trang_thai = "active",
                    ngay_tao = DateTime.Now
                };
                _context.DmTinhTrangThietHaiVeNguois.Add(item);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(TinhTrangThietHaiVeNguoi));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TinhTrangThietHaiVeNguoiEdit(int TinhTrangId, string TenTinhTrang)
        {
            var item = await _context.DmTinhTrangThietHaiVeNguois.FindAsync(TinhTrangId);
            if (item != null)
            {
                item.TenTinhTrang = TenTinhTrang;
                item.ngay_sua = DateTime.Now;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(TinhTrangThietHaiVeNguoi));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TinhTrangThietHaiVeNguoiToggle(int id)
        {
            var item = await _context.DmTinhTrangThietHaiVeNguois.FindAsync(id);
            if (item != null)
            {
                item.trang_thai = item.trang_thai == "active" ? "inactive" : "active";
                item.ngay_sua = DateTime.Now;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(TinhTrangThietHaiVeNguoi));
        }

        [HttpPost]
        public async Task<IActionResult> TinhTrangThietHaiVeNguoiDeleteBulk(List<int> ids)
        {
            if (ids != null && ids.Any())
            {
                var items = await _context.DmTinhTrangThietHaiVeNguois.Where(x => ids.Contains(x.TinhTrangId)).ToListAsync();
                _context.DmTinhTrangThietHaiVeNguois.RemoveRange(items);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(TinhTrangThietHaiVeNguoi));
        }
        // ==========================================
        // PHƯƠNG TIỆN GIAO THÔNG
        // ==========================================
        public async Task<IActionResult> PhuongTienGT(string? search, string? trangThai)
        {
            ViewBag.Search = search;
            ViewBag.TrangThai = trangThai;

            var query = _context.DmPhuongTienGiaoThongs.AsQueryable();

            if (!string.IsNullOrEmpty(search))
                query = query.Where(x => x.TenPhuongTien.Contains(search));

            if (!string.IsNullOrEmpty(trangThai))
                query = query.Where(x => x.trang_thai == trangThai);

            var list = await query.OrderByDescending(x => x.PhuongTienId).ToListAsync();
            return View(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PhuongTienGTCreate(string TenPhuongTien)
        {
            if (!string.IsNullOrEmpty(TenPhuongTien))
            {
                var item = new DmPhuongTienGiaoThong
                {
                    TenPhuongTien = TenPhuongTien,
                    trang_thai = "active",
                    ngay_tao = DateTime.Now
                };
                _context.DmPhuongTienGiaoThongs.Add(item);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(PhuongTienGT));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PhuongTienGTEdit(int PhuongTienId, string TenPhuongTien)
        {
            var item = await _context.DmPhuongTienGiaoThongs.FindAsync(PhuongTienId);
            if (item != null)
            {
                item.TenPhuongTien = TenPhuongTien;
                item.ngay_sua = DateTime.Now;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(PhuongTienGT));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PhuongTienGTToggle(int id)
        {
            var item = await _context.DmPhuongTienGiaoThongs.FindAsync(id);
            if (item != null)
            {
                item.trang_thai = item.trang_thai == "active" ? "inactive" : "active";
                item.ngay_sua = DateTime.Now;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(PhuongTienGT));
        }

        [HttpPost]
        public async Task<IActionResult> PhuongTienGTDeleteBulk(List<int> ids)
        {
            if (ids != null && ids.Any())
            {
                var items = await _context.DmPhuongTienGiaoThongs.Where(x => ids.Contains(x.PhuongTienId)).ToListAsync();
                _context.DmPhuongTienGiaoThongs.RemoveRange(items);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(PhuongTienGT));
        }


    }
}
