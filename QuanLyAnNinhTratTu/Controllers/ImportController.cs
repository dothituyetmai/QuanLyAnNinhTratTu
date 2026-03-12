
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using QuanLyAnNinhTratTu.Data;
using QuanLyAnNinhTratTu.Models;
using QuanLyAnNinhTratTu.Services;

namespace QuanLyAnNinhTratTu.Controllers
{
    [Authorize(Roles = "QuanTriVien")]
    public class ImportController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ImportController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ============================================================
        // TRANG NHẬP LIỆU HỆ THỐNG
        // ============================================================
        public async Task<IActionResult> Index()
        {
            ViewBag.SoTinh = await _context.DmTinhs.Where(t => t.trang_thai == "active").CountAsync();
            ViewBag.SoXa = await _context.DmXas.Where(x => x.trang_thai == "active").CountAsync();
            ViewBag.SoNhomVV = await _context.DmNhomVuViecs.Where(n => n.trang_thai == "active").CountAsync();
            ViewBag.SoToiDanh = await _context.DmTenVuViecs.Where(t => t.trang_thai == "active").CountAsync();
            return View();
        }

        // ============================================================
        // SEED 34 TỈNH/THÀNH (MANUAL TRIGGER)
        // ============================================================
        [HttpPost]
        public async Task<IActionResult> SeedTinh()
        {
            int before = await _context.DmTinhs.CountAsync();
            await DanhMucSeeder.SeedAsync(_context);
            int after = await _context.DmTinhs.CountAsync();
            int added = after - before;
            TempData["Success"] = added > 0
                ? $"✅ Đã thêm {added} tỉnh/thành phố! Hiện có {after} tỉnh trong hệ thống."
                : $"ℹ️ Không có tỉnh nào mới (hiện có {after} tỉnh, tất cả đã có sẵn).";
            return RedirectToAction(nameof(Index));
        }

        // ============================================================
        // IMPORT XÃ/PHƯỜNG TỪ EXCEL
        // Format Excel: Cột A=TênTỉnh, Cột B=TênXã
        // ============================================================
        [HttpPost]
        public async Task<IActionResult> ImportXa(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                TempData["Error"] = "Vui lòng chọn file Excel!";
                return RedirectToAction(nameof(Index));
            }

            var ext = Path.GetExtension(file.FileName).ToLower();
            if (ext != ".xlsx" && ext != ".xls")
            {
                TempData["Error"] = "Chỉ hỗ trợ file Excel (.xlsx, .xls)!";
                return RedirectToAction(nameof(Index));
            }

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            int them = 0, boQua = 0, loi = 0;
            var dsLoi = new List<string>();

            // Load danh sách tỉnh để map
            var dsTinh = await _context.DmTinhs.Where(t => t.trang_thai == "active").ToListAsync();

            using var stream = new MemoryStream();
            await file.CopyToAsync(stream);
            using var package = new ExcelPackage(stream);
            var ws = package.Workbook.Worksheets[0];
            int rowCount = ws.Dimension?.Rows ?? 0;

            for (int row = 2; row <= rowCount; row++) // Bỏ qua hàng tiêu đề
            {
                try
                {
                    var tenTinh = ws.Cells[row, 1].Text?.Trim();
                    var tenXa = ws.Cells[row, 2].Text?.Trim();

                    if (string.IsNullOrEmpty(tenTinh) || string.IsNullOrEmpty(tenXa))
                    { boQua++; continue; }

                    // Tìm tỉnh (tìm gần đúng: chứa tên)
                    var tinh = dsTinh.FirstOrDefault(t =>
                        t.TenTinh!.Contains(tenTinh, StringComparison.OrdinalIgnoreCase)
                        || tenTinh.Contains(t.TenTinh!, StringComparison.OrdinalIgnoreCase));

                    if (tinh == null)
                    {
                        dsLoi.Add($"Hàng {row}: Không tìm thấy tỉnh '{tenTinh}'");
                        loi++; continue;
                    }

                    // Kiểm tra trùng
                    bool exists = await _context.DmXas.AnyAsync(x =>
                        x.TinhId == tinh.TinhId && x.TenXa == tenXa);
                    if (exists) { boQua++; continue; }

                    _context.DmXas.Add(new DmXa
                    {
                        TinhId = tinh.TinhId,
                        TenXa = tenXa,
                        trang_thai = "active",
                        ngay_tao = DateTime.Now
                    });
                    them++;

                    // Lưu theo batch 100 dòng
                    if (them % 100 == 0) await _context.SaveChangesAsync();
                }
                catch (Exception ex) { dsLoi.Add($"Hàng {row}: {ex.Message}"); loi++; }
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = $"Import hoàn tất! Thêm mới: {them} | Bỏ qua (trùng): {boQua} | Lỗi: {loi}";
            if (dsLoi.Any())
                TempData["ImportErrors"] = string.Join("<br/>", dsLoi.Take(20));

            return RedirectToAction(nameof(Index));
        }

        // ============================================================
        // IMPORT NHÓM VỤ VIỆC + TÊN TỘI DANH TỪ EXCEL
        // Format: Cột A=TênNhóm, Cột B=TênVụViệc/TộiDanh, Cột C=Điều
        // ============================================================
        [HttpPost]
        public async Task<IActionResult> ImportToiDanh(IFormFile file)
        {
            if (file == null || file.Length == 0)
            { TempData["Error"] = "Vui lòng chọn file!"; return RedirectToAction(nameof(Index)); }

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            int them = 0, boQua = 0;

            var dsNhom = await _context.DmNhomVuViecs.Where(n => n.trang_thai == "active").ToListAsync();

            using var stream = new MemoryStream();
            await file.CopyToAsync(stream);
            using var package = new ExcelPackage(stream);
            var ws = package.Workbook.Worksheets[0];
            int rowCount = ws.Dimension?.Rows ?? 0;

            for (int row = 2; row <= rowCount; row++)
            {
                var tenNhom = ws.Cells[row, 1].Text?.Trim();
                var tenVV = ws.Cells[row, 2].Text?.Trim();
                var dieu = ws.Cells[row, 3].Text?.Trim();

                if (string.IsNullOrEmpty(tenNhom) || string.IsNullOrEmpty(tenVV)) { boQua++; continue; }

                // Tìm hoặc tạo nhóm
                var nhom = dsNhom.FirstOrDefault(n =>
                    n.TenNhom!.Equals(tenNhom, StringComparison.OrdinalIgnoreCase));
                if (nhom == null)
                {
                    nhom = new DmNhomVuViec { TenNhom = tenNhom, trang_thai = "active", ngay_tao = DateTime.Now };
                    _context.DmNhomVuViecs.Add(nhom);
                    await _context.SaveChangesAsync();
                    dsNhom.Add(nhom);
                }

                bool exists = await _context.DmTenVuViecs.AnyAsync(t =>
                    t.NhomVuViecId == nhom.NhomVuViecId && t.TenVuViec == tenVV);
                if (exists) { boQua++; continue; }

                _context.DmTenVuViecs.Add(new DmTenVuViec
                {
                    NhomVuViecId = nhom.NhomVuViecId,
                    TenVuViec = tenVV,
                    Dieu = string.IsNullOrEmpty(dieu) ? null : dieu,
                    trang_thai = "active",
                    ngay_tao = DateTime.Now
                });
                them++;
                if (them % 100 == 0) await _context.SaveChangesAsync();
            }
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Import tội danh hoàn tất! Thêm mới: {them} | Bỏ qua: {boQua}";
            return RedirectToAction(nameof(Index));
        }

        // ============================================================
        // TẢI FILE MẪU EXCEL
        // ============================================================
        [HttpGet]
        public IActionResult DownloadMauXa()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using var package = new ExcelPackage();
            var ws = package.Workbook.Worksheets.Add("Danh sach xa");
            // Header
            ws.Cells[1, 1].Value = "Tên Tỉnh/Thành phố";
            ws.Cells[1, 2].Value = "Tên Xã/Phường/Thị trấn";
            ws.Cells["A1:B1"].Style.Font.Bold = true;
            ws.Cells["A1:B1"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
            ws.Cells["A1:B1"].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(30, 115, 190));
            ws.Cells["A1:B1"].Style.Font.Color.SetColor(System.Drawing.Color.White);
            // Dữ liệu mẫu
            ws.Cells[2, 1].Value = "Thành phố Hà Nội";
            ws.Cells[2, 2].Value = "Phường Hoàn Kiếm";
            ws.Cells[3, 1].Value = "Thành phố Hà Nội";
            ws.Cells[3, 2].Value = "Phường Ba Đình";
            ws.Columns.AutoFit();
            var bytes = package.GetAsByteArray();
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "mau_import_xa.xlsx");
        }

        [HttpGet]
        public IActionResult DownloadMauToiDanh()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using var package = new ExcelPackage();
            var ws = package.Workbook.Worksheets.Add("Toi danh");
            ws.Cells[1, 1].Value = "Nhóm vụ việc";
            ws.Cells[1, 2].Value = "Tên tội danh";
            ws.Cells[1, 3].Value = "Điều luật";
            ws.Cells["A1:C1"].Style.Font.Bold = true;
            ws.Cells["A1:C1"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
            ws.Cells["A1:C1"].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(30, 115, 190));
            ws.Cells["A1:C1"].Style.Font.Color.SetColor(System.Drawing.Color.White);
            ws.Cells[2, 1].Value = "Xâm phạm tính mạng, sức khỏe";
            ws.Cells[2, 2].Value = "Tội giết người";
            ws.Cells[2, 3].Value = "Điều 123 BLHS 2015";
            ws.Columns.AutoFit();
            var bytes = package.GetAsByteArray();
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "mau_import_toidanh.xlsx");
        }
    }
}
