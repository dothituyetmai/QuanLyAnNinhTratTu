using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLyAnNinhTratTu.Data;

namespace QuanLyAnNinhTratTu.Services
{
    public class DanhMucService : IDanhMucService
    {
        private readonly ApplicationDbContext _context;

        public DanhMucService(ApplicationDbContext context)
        {
            _context = context;
        }

        // ====== ĐỊA LÝ ======
        public async Task<List<SelectListItem>> GetTinhsAsync()
        {
            return await _context.DmTinhs
                .Where(t => t.trang_thai == "active")
                .OrderBy(t => t.TenTinh)
                .Select(t => new SelectListItem { Value = t.TinhId.ToString(), Text = t.TenTinh })
                .ToListAsync();
        }

        public async Task<List<SelectListItem>> GetXasByTinhAsync(int tinhId)
        {
            return await _context.DmXas
                .Where(x => x.TinhId == tinhId && x.trang_thai == "active")
                .OrderBy(x => x.TenXa)
                .Select(x => new SelectListItem { Value = x.XaId.ToString(), Text = x.TenXa })
                .ToListAsync();
        }

        // ====== VỤ VIỆC ======
        public async Task<List<SelectListItem>> GetNhomVuViecsAsync()
        {
            return await _context.DmNhomVuViecs
                .Where(n => n.trang_thai == "active")
                .OrderBy(n => n.ThuTuHienThi).ThenBy(n => n.TenNhom)
                .Select(n => new SelectListItem { Value = n.NhomVuViecId.ToString(), Text = n.TenNhom })
                .ToListAsync();
        }

        public async Task<List<SelectListItem>> GetTenVuViecsByNhomAsync(int nhomId)
        {
            return await _context.DmTenVuViecs
                .Where(t => t.NhomVuViecId == nhomId && t.trang_thai == "active")
                .OrderBy(t => t.ThuTuHienThi).ThenBy(t => t.TenVuViec)
                .Select(t => new SelectListItem
                {
                    Value = t.TenVuViecId.ToString(),
                    Text = t.TenVuViec + (t.Dieu != null ? $" ({t.Dieu})" : "")
                })
                .ToListAsync();
        }

        // ====== ĐƠN VỊ ======
        public async Task<List<SelectListItem>> GetDonVisAsync()
        {
            return await _context.DmDonVis
                .Where(d => d.TrangThai == "active")
                .OrderBy(d => d.ThuTuHienThi).ThenBy(d => d.TenDonVi)
                .Select(d => new SelectListItem { Value = d.DonViId.ToString(), Text = d.TenDonVi })
                .ToListAsync();
        }

        public async Task<List<SelectListItem>> GetDonVisByCapAsync(string cap)
        {
            // filter by KyHieuDonVi pattern or store cap in model
            return await _context.DmDonVis
                .Where(d => d.TrangThai == "active")
                .OrderBy(d => d.ThuTuHienThi).ThenBy(d => d.TenDonVi)
                .Select(d => new SelectListItem { Value = d.DonViId.ToString(), Text = d.TenDonVi })
                .ToListAsync();
        }

        // ====== NGHIỆP VỤ ======
        public async Task<List<SelectListItem>> GetBienPhapXuLysAsync()
        {
            return await _context.DmBienPhapXuLys
                .Where(b => b.trang_thai == "active")
                .OrderBy(b => b.TenBienPhap)
                .Select(b => new SelectListItem { Value = b.BienPhapXuLyId.ToString(), Text = b.TenBienPhap })
                .ToListAsync();
        }

        public async Task<List<SelectListItem>> GetKetQuaXuLyVuViecsAsync()
        {
            return await _context.DmKetQuaXuLyVuViecs
                .Where(k => k.trang_thai == "active")
                .OrderBy(k => k.TenKetQuaXuLy)
                .Select(k => new SelectListItem { Value = k.KetQuaXuLyId.ToString(), Text = k.TenKetQuaXuLy })
                .ToListAsync();
        }

        public async Task<List<SelectListItem>> GetNguonTinsAsync()
        {
            return await _context.DmNguonTins
                .Where(n => n.trang_thai == "active")
                .OrderBy(n => n.TenNguonTin)
                .Select(n => new SelectListItem { Value = n.NguonTinId.ToString(), Text = n.TenNguonTin })
                .ToListAsync();
        }

        public async Task<List<SelectListItem>> GetThuDoansAsync()
        {
            return await _context.DmThuDoans
                .Where(t => t.trang_thai == "active")
                .OrderBy(t => t.ThuTuHienThi).ThenBy(t => t.TenThuDoan)
                .Select(t => new SelectListItem { Value = t.ThuDoanId.ToString(), Text = t.TenThuDoan })
                .ToListAsync();
        }

        public async Task<List<SelectListItem>> GetLoaiTaiSansAsync()
        {
            return await _context.DmLoaiTaiSans
                .Where(l => l.trang_thai == "active")
                .OrderBy(l => l.TenTaiSan)
                .Select(l => new SelectListItem { Value = l.LoaiTaiSanId.ToString(), Text = l.TenTaiSan })
                .ToListAsync();
        }

        public async Task<List<SelectListItem>> GetQuocTichsAsync()
        {
            return await _context.DmQuocTichs
                .Where(q => q.trang_thai == "active")
                .OrderBy(q => q.TenQuocTich)
                .Select(q => new SelectListItem { Value = q.QuocTichId.ToString(), Text = q.TenQuocTich })
                .ToListAsync();
        }

        public async Task<List<SelectListItem>> GetNgheNghiepsAsync()
        {
            return await _context.DmNgheNghieps
                .Where(n => n.trang_thai == "active")
                .OrderBy(n => n.TenNgheNghiep)
                .Select(n => new SelectListItem { Value = n.NgheNghiepId.ToString(), Text = n.TenNgheNghiep })
                .ToListAsync();
        }

        public async Task<List<SelectListItem>> GetBienPhapNganChansAsync()
        {
            return await _context.DmBienPhapNganChans
                .Where(b => b.trang_thai == "active")
                .OrderBy(b => b.TenBienPhap)
                .Select(b => new SelectListItem { Value = b.BienPhapNganChanId.ToString(), Text = b.TenBienPhap })
                .ToListAsync();
        }

        public async Task<List<SelectListItem>> GetKetQuaXuLyDoiTuongsAsync()
        {
            return await _context.DmKetQuaXuLyDoiTuongs
                .Where(k => k.trang_thai == "active")
                .OrderBy(k => k.ThuTuHienThi).ThenBy(k => k.TenKetQuaXuLy)
                .Select(k => new SelectListItem { Value = k.KetQuaXuLyId.ToString(), Text = k.TenKetQuaXuLy })
                .ToListAsync();
        }

        public async Task<List<SelectListItem>> GetLyDoDinhChisAsync()
        {
            return await _context.DmLyDoDinhChis
                .Where(l => l.trang_thai == "active")
                .OrderBy(l => l.TenLyDo)
                .Select(l => new SelectListItem { Value = l.Id.ToString(), Text = l.TenLyDo })
                .ToListAsync();
        }
    }
}
