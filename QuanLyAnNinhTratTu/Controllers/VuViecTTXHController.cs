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
    public class VuViecTTXHController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IDanhMucService _dm;

        public VuViecTTXHController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IDanhMucService danhMucService)
        {
            _context = context;
            _userManager = userManager;
            _dm = danhMucService;
        }

        // =========================================================
        // UC_TTXH_16: Danh sách vụ việc TTXH
        // =========================================================
        public async Task<IActionResult> Index(string? tuKhoa, DateTime? tuNgay, DateTime? denNgay, 
            string? nhomVuViec, string? tenVuViec, string? ketQuaXuLy, string? donVi, 
            string? xaXayRa, string? tenDoiTuong, bool? isPPHS, bool? isVPHC)
        {
            var query = _context.VuViecTTXHs.Include(v => v.DoiTuongCaNhans).AsQueryable();

            if (!string.IsNullOrEmpty(tuKhoa))
                query = query.Where(v => v.TenVuViec.Contains(tuKhoa)
                                      || v.MaVuViec.Contains(tuKhoa)
                                      || (v.NoiDungChiTiet != null && v.NoiDungChiTiet.Contains(tuKhoa)));
            if (tuNgay.HasValue)
                query = query.Where(v => v.NgayTiepNhan >= tuNgay.Value);
            if (denNgay.HasValue)
                query = query.Where(v => v.NgayTiepNhan <= denNgay.Value);

            if (!string.IsNullOrEmpty(nhomVuViec)) query = query.Where(v => v.NhomVuViec == nhomVuViec);
            if (!string.IsNullOrEmpty(tenVuViec)) query = query.Where(v => v.TenVuViec == tenVuViec);
            if (!string.IsNullOrEmpty(ketQuaXuLy)) query = query.Where(v => v.KetQuaXuLy == ketQuaXuLy);
            if (!string.IsNullOrEmpty(donVi)) query = query.Where(v => v.DonViXuLy == donVi);
            if (!string.IsNullOrEmpty(xaXayRa)) query = query.Where(v => v.NoiXayRaXa == xaXayRa);
            
            if (!string.IsNullOrEmpty(tenDoiTuong))
                query = query.Where(v => v.DoiTuongCaNhans.Any(d => d.HoTen != null && d.HoTen.Contains(tenDoiTuong)));

            if (isPPHS == true && isVPHC != true) query = query.Where(v => v.DauHieu == "PhamPhapHinhSu");
            else if (isVPHC == true && isPPHS != true) query = query.Where(v => v.DauHieu == "ViPhamHanhChinh");
            else if (isPPHS == true && isVPHC == true) query = query.Where(v => v.DauHieu == "PhamPhapHinhSu" || v.DauHieu == "ViPhamHanhChinh");

            var list = await query.OrderByDescending(v => v.NgayTiepNhan).ToListAsync();

            ViewBag.TuKhoa = tuKhoa;
            ViewBag.TuNgay = tuNgay?.ToString("yyyy-MM-dd");
            ViewBag.DenNgay = denNgay?.ToString("yyyy-MM-dd");
            ViewBag.NhomVuViec = nhomVuViec;
            ViewBag.TenVuViec = tenVuViec;
            ViewBag.KetQuaXuLy = ketQuaXuLy;
            ViewBag.DonVi = donVi;
            ViewBag.XaXayRa = xaXayRa;
            ViewBag.TenDoiTuong = tenDoiTuong;
            if (isPPHS == true) ViewBag.IsPPHS = true;
            if (isVPHC == true) ViewBag.IsVPHC = true;

            await LoadDanhMucViewBag();

            return View(list);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateTrangThaiBaoCaoNgay(int id, string trangThai)
        {
            var vv = await _context.VuViecTTXHs.FindAsync(id);
            if (vv == null) return NotFound();

            vv.TrangThaiBaoCao = trangThai; // "DaBaoCao", "ChuaBaoCao"
            await _context.SaveChangesAsync();
            return Ok();
        }

        // =========================================================
        // UC_TTXH_01: Chi tiết vụ việc TTXH
        // =========================================================
        public async Task<IActionResult> Details(int id)
        {
            var vv = await _context.VuViecTTXHs
                .Include(v => v.DoiTuongCaNhans)
                .Include(v => v.ThietHaiTaiSans)
                .Include(v => v.DeXuatSuas)
                .Include(v => v.DanhSachThietHai)
                .Include(v => v.DanhSachThuHoi)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (vv == null) return NotFound();
            await LoadDanhMucViewBag(vv);
            return View(vv);
        }

        // =========================================================
        // UC_TTXH_01: Tiếp nhận vụ việc TTXH
        // =========================================================
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new VuViecTTXH
            {
                NgayTiepNhan = DateTime.Now,
                ThoiGianXayRa = DateTime.Now,
                DauHieu = "CoToiDanh",
                TrangThaiBaoCao = "ChuaBaoCao"
            };
            await LoadDanhMucViewBag();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VuViecTTXH model)
        {
            // Xóa các lỗi validation cho các trường không cần thiết ở form thêm mới
            ModelState.Remove(nameof(VuViecTTXH.MaVuViec));              // tự sinh
            ModelState.Remove(nameof(VuViecTTXH.DoiTuongCaNhans));       // navigation
            ModelState.Remove(nameof(VuViecTTXH.ThietHaiTaiSans));       // navigation
            ModelState.Remove(nameof(VuViecTTXH.DeXuatSuas));            // navigation
            ModelState.Remove(nameof(VuViecTTXH.DanhSachThietHai));      // navigation
            ModelState.Remove(nameof(VuViecTTXH.DanhSachThuHoi));        // navigation
            ModelState.Remove(nameof(VuViecTTXH.TrangThaiBaoCao));       // set by server
            ModelState.Remove(nameof(VuViecTTXH.trang_thai));            // set by server
            ModelState.Remove(nameof(VuViecTTXH.TongThietHai));          // tự tính

            if (!ModelState.IsValid)
            {
                await LoadDanhMucViewBag();
                return View(model);
            }

            var userId = _userManager.GetUserId(User);
            model.trang_thai = "active";
            model.NgayTao = DateTime.Now;
            model.NgayCapNhat = DateTime.Now;
            model.TrangThaiBaoCao = "ChuaBaoCao";

            // Tạo mã vụ việc tự động: TTXH-YYYYMMDD-xxxx
            model.MaVuViec = $"TTXH-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString()[..4].ToUpper()}";

            _context.VuViecTTXHs.Add(model);

            // Xử lý thông tin bổ sung nếu có
            try 
            {
                var jsonOptions = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                string? JsonBiHai = Request.Form["JsonBiHai"];
                string? JsonTaiSanThietHai = Request.Form["JsonTaiSanThietHai"];
                string? JsonThuHoi = Request.Form["JsonThuHoi"];
                string? JsonThuGiu = Request.Form["JsonThuGiu"];
                string? JsonDoiTuongCaNhan = Request.Form["JsonDoiTuongCaNhan"];
                string? JsonDoiTuongToChuc = Request.Form["JsonDoiTuongToChuc"];

                if (!string.IsNullOrEmpty(JsonBiHai))
                {
                    var biHais = System.Text.Json.JsonSerializer.Deserialize<List<Dictionary<string, string>>>(JsonBiHai);
                    if (biHais != null)
                    {
                        var listTinhTrang = _context.DmTinhTrangThietHaiVeNguois.ToList();
                        foreach (var item in biHais)
                        {
                            var ttStr = item.GetValueOrDefault("TinhTrang");
                            var ttId = listTinhTrang.FirstOrDefault(x => x.TenTinhTrang == ttStr)?.TinhTrangId;
                            var gtStr = item.GetValueOrDefault("GioiTinh");
                            short gioitinh = 3;
                            if (gtStr == "Nam") gioitinh = 1; else if (gtStr == "Nữ") gioitinh = 2;

                            model.DanhSachThietHai.Add(new ThietHaiVeNguoi
                            {
                                HoTen = item.GetValueOrDefault("HoTen"),
                                NgaySinh = DateTime.TryParse(item.GetValueOrDefault("NgaySinh"), out var ds) ? ds : null,
                                GioiTinh = gioitinh,
                                TinhTrang = ttId,
                                // Assuming missing mapped fields are ignored since UI doesn't provide them initially in Details/Edit lists
                                trang_thai = "active"
                            });
                        }
                    }
                }

                if (!string.IsNullOrEmpty(JsonDoiTuongCaNhan))
                {
                    var dtCaNhans = System.Text.Json.JsonSerializer.Deserialize<List<Dictionary<string, string>>>(JsonDoiTuongCaNhan);
                    if (dtCaNhans != null)
                    {
                        foreach (var item in dtCaNhans)
                        {
                            model.DoiTuongCaNhans.Add(new DoiTuongTTXH
                            {
                                HoTen = item.GetValueOrDefault("HoTen"),
                                SoCMT = item.GetValueOrDefault("SoCccd"),
                                KetQuaXuLy = item.GetValueOrDefault("KetQuaXuLy"),
                                trang_thai = "active"
                            });
                        }
                    }
                }

                if (!string.IsNullOrEmpty(JsonDoiTuongToChuc))
                {
                    var dtToChucs = System.Text.Json.JsonSerializer.Deserialize<List<Dictionary<string, string>>>(JsonDoiTuongToChuc);
                    if (dtToChucs != null)
                    {
                        foreach (var item in dtToChucs)
                        {
                            model.DoiTuongCaNhans.Add(new DoiTuongTTXH
                            {
                                HoTen = item.GetValueOrDefault("TenToChuc") + " (Tổ chức)", // appending indicator because the table is shared
                                DiaChiThuongTru = item.GetValueOrDefault("DiaChiTruSo"),
                                KetQuaXuLy = item.GetValueOrDefault("KetQuaXuLy"),
                                trang_thai = "active"
                            });
                        }
                    }
                }

                if (!string.IsNullOrEmpty(JsonTaiSanThietHai))
                {
                    var tsThietHais = System.Text.Json.JsonSerializer.Deserialize<List<Dictionary<string, string>>>(JsonTaiSanThietHai);
                    if (tsThietHais != null)
                    {
                        foreach (var item in tsThietHais)
                        {
                            model.ThietHaiTaiSans.Add(new ThietHaiTaiSan
                            {
                                LoaiTaiSan = item.GetValueOrDefault("LoaiTaiSan"),
                                SoLuong = int.TryParse(item.GetValueOrDefault("SoLuong"), out var sl) ? sl : 0,
                                GiaTri = decimal.TryParse(item.GetValueOrDefault("GiaTri"), out var gt) ? gt : 0,
                                GhiChu = item.GetValueOrDefault("GhiChu"),
                                trang_thai = "active"
                            });
                        }
                    }
                }
                
                if (!string.IsNullOrEmpty(JsonThuHoi))
                {
                    var thuHois = System.Text.Json.JsonSerializer.Deserialize<List<Dictionary<string, string>>>(JsonThuHoi);
                    if (thuHois != null)
                    {
                        var listDonVi = _context.DmDonVis.ToList();
                        foreach (var item in thuHois)
                        {
                            var cqStr = item.GetValueOrDefault("CoQuanThuHoi");
                            var dvId = listDonVi.FirstOrDefault(x => x.TenDonVi == cqStr || x.TenHienThi == cqStr)?.DonViId;

                            model.DanhSachThuHoi.Add(new ThuHoi
                            {
                                NgayThuHoi = DateTime.TryParse(item.GetValueOrDefault("NgayThuHoi"), out var d) ? d : null,
                                NguoiThuHoi = item.GetValueOrDefault("NguoiThuHoi"),
                                DonViThuHoiId = dvId,
                                ThuHoi_ThuGiu = 1,
                                trang_thai = "active"
                            });
                        }
                    }
                }

                if (!string.IsNullOrEmpty(JsonThuGiu))
                {
                    var thuGius = System.Text.Json.JsonSerializer.Deserialize<List<Dictionary<string, string>>>(JsonThuGiu);
                    if (thuGius != null)
                    {
                        var listDonVi = _context.DmDonVis.ToList();
                        foreach (var item in thuGius)
                        {
                            var cqStr = item.GetValueOrDefault("CoQuanThuGiu");
                            var dvId = listDonVi.FirstOrDefault(x => x.TenDonVi == cqStr || x.TenHienThi == cqStr)?.DonViId;

                            model.DanhSachThuHoi.Add(new ThuHoi
                            {
                                NgayThuHoi = DateTime.TryParse(item.GetValueOrDefault("NgayThuGiu"), out var d) ? d : null,
                                NguoiThuHoi = item.GetValueOrDefault("NguoiThuGiu"),
                                DonViThuHoiId = dvId,
                                ThuHoi_ThuGiu = 2,
                                trang_thai = "active"
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Lỗi lưu thông tin bổ sung: " + ex.Message);
            }

            // Tính lại TongThietHai từ dữ liệu thực tế (backend safety)
            model.TongThietHai = model.ThietHaiTaiSans.Sum(x => x.GiaTri);

            await _context.SaveChangesAsync();
            TempData["Success"] = $"Tiếp nhận vụ việc TTXH thành công! Mã: {model.MaVuViec}";
            return RedirectToAction("Edit", new { id = model.Id });
        }

        // =========================================================
        // UC_TTXH_02: Chỉnh sửa vụ việc TTXH
        // =========================================================
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var vv = await _context.VuViecTTXHs
                .Include(v => v.DoiTuongCaNhans)
                .Include(v => v.ThietHaiTaiSans)
                .Include(v => v.DeXuatSuas)
                .Include(v => v.DanhSachThietHai)
                .Include(v => v.DanhSachThuHoi)
                .FirstOrDefaultAsync(v => v.Id == id);
            if (vv == null) return NotFound();

            // Kiểm tra: nếu đã báo cáo, chỉ TBCAT/QuanTriVien mới được sửa trực tiếp
            if (vv.TrangThaiBaoCao == "DaBaoCao"
                && !User.IsInRole("TBCAT")
                && !User.IsInRole("QuanTriVien"))
            {
                TempData["Error"] = "Vụ việc đã báo cáo lên cấp tỉnh. Bạn cần xin phép chỉnh sửa.";
                return RedirectToAction("Details", new { id });
            }

            await LoadDanhMucViewBag(vv);
            return View(vv);
        }

        // Helper: load tất cả danh mục vào ViewBag
        private async Task LoadDanhMucViewBag(VuViecTTXH? current = null)
        {
            ViewBag.DanhMucNhomVuViec = await _dm.GetNhomVuViecsAsync();
            ViewBag.DanhMucDonVi = await _dm.GetDonVisAsync();
            ViewBag.DanhMucKetQuaXuLy = await _dm.GetKetQuaXuLyVuViecsAsync();
            ViewBag.DanhMucTinh = await _dm.GetTinhsAsync();
            ViewBag.DanhMucThuDoan = await _dm.GetThuDoansAsync();
            ViewBag.DanhMucBienPhapXuLy = await _dm.GetBienPhapXuLysAsync();
            // Xã load qua AJAX theo Tỉnh đã chọn
            ViewBag.DanhMucTenVuViec = await _context.DmTenVuViecs
                .Where(t => t.trang_thai == "active")
                .Select(t => t.TenVuViec)
                .Distinct()
                .Select(t => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Value = t, Text = t })
                .ToListAsync();
                
            ViewBag.DanhMucXa = await _context.DmXas
                .Where(x => x.trang_thai == "active")
                .Select(x => x.TenXa)
                .Distinct()
                .Select(x => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Value = x, Text = x })
                .ToListAsync();

            ViewBag.DanhMucLoaiTuLieu = await _context.DmLoaiTuLieus
                .Where(l => l.trang_thai == "active")
                .Select(l => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem 
                { 
                    Value = l.LoaiTuLieuId.ToString(), 
                    Text = l.TenLoaiTuLieu 
                }).ToListAsync();

            // Loại tài sản (chỉ tài sản)
            ViewBag.DanhMucLoaiTaiSan = await _context.DmLoaiTaiSans
                .Where(l => l.trang_thai == "active" && (l.TaiSan_HienVat == 1 || l.TaiSan_HienVat == null || l.TaiSan_HienVat == 0))
                .Select(l => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem 
                { 
                    Value = l.TenTaiSan, 
                    Text = l.TenTaiSan 
                }).ToListAsync();

            // Loại tang vật/hiện vật (chỉ tang vật)
            ViewBag.DanhMucLoaiTangVat = await _context.DmLoaiTaiSans
                .Where(l => l.trang_thai == "active" && l.TaiSan_HienVat == 2)
                .Select(l => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem 
                { 
                    Value = l.TenTaiSan, 
                    Text = l.TenTaiSan 
                }).ToListAsync();

            // Tình trạng thiệt hại về người
            ViewBag.DanhMucTinhTrangThietHai = await _context.DmTinhTrangThietHaiVeNguois
                .Where(t => t.trang_thai == "active")
                .Select(t => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Value = t.TenTinhTrang,
                    Text = t.TenTinhTrang
                }).ToListAsync();

            // Quốc tịch, Đoàn thể, Nghề nghiệp
            ViewBag.DanhMucQuocTich = await _dm.GetQuocTichsAsync();
            ViewBag.DanhMucNgheNghiep = await _dm.GetNgheNghiepsAsync();
            ViewBag.DanhMucDoanThe = await _context.DmDoanThes
                .Where(d => d.trang_thai == "active")
                .Select(d => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Value = d.TenDoanThe,
                    Text = d.TenDoanThe
                }).ToListAsync();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, VuViecTTXH model)
        {
            if (id != model.Id) return NotFound();
            
            ModelState.Remove("DoiTuongCaNhans");
            ModelState.Remove("ThietHaiTaiSans");
            ModelState.Remove("DeXuatSuas");
            ModelState.Remove("DanhSachThietHai");
            ModelState.Remove("DanhSachThuHoi");
            ModelState.Remove("TongThietHai");

            if (!ModelState.IsValid)
            {
                await LoadDanhMucViewBag();
                return View(model);
            }

            var existing = await _context.VuViecTTXHs.FindAsync(id);
            if (existing == null) return NotFound();

            // Chỉ cập nhật các trường header — dữ liệu tab đã được lưu qua AJAX riêng
            existing.DauHieu           = model.DauHieu;
            existing.KhamPha           = model.KhamPha;
            existing.KetQuaXuLy        = model.KetQuaXuLy;
            existing.NgayRaQuyetDinhXuPhat = model.NgayRaQuyetDinhXuPhat;
            existing.NhomVuViec        = model.NhomVuViec;
            existing.TenVuViec         = model.TenVuViec;
            existing.ThoiGianXayRa     = model.ThoiGianXayRa;
            existing.NoiXayRaTinh      = model.NoiXayRaTinh;
            existing.NoiXayRaXa        = model.NoiXayRaXa;
            existing.NoiXayRaDiaChi    = model.NoiXayRaDiaChi;
            existing.KhomAp            = model.KhomAp;
            existing.KinhDo            = model.KinhDo;
            existing.ViDo              = model.ViDo;
            existing.NgayBaoCao        = model.NgayBaoCao;
            existing.MaVuViec          = model.MaVuViec;
            existing.TinhChatVuViec    = model.TinhChatVuViec;
            existing.ThuDoan           = model.ThuDoan;
            existing.BienPhapXuLyBanDau= model.BienPhapXuLyBanDau;
            existing.DonViXuLy         = model.DonViXuLy;
            existing.DonViThuLy        = model.DonViThuLy;
            existing.DonViPhoiHop      = model.DonViPhoiHop;
            existing.HiemNghiChuyenAn  = model.HiemNghiChuyenAn;
            existing.LienQuanCanBoCAX  = model.LienQuanCanBoCAX;
            existing.DieuTraMoRong     = model.DieuTraMoRong;
            existing.NoiDungChiTiet    = model.NoiDungChiTiet;
            existing.BienPhapDaThucHien= model.BienPhapDaThucHien;
            existing.DuBaoKhaNangDienBien = model.DuBaoKhaNangDienBien;
            existing.ChuTruongBienPhap = model.ChuTruongBienPhap;
            existing.DeXuatKienNghi    = model.DeXuatKienNghi;
            existing.NgayCapNhat       = DateTime.Now;

            // Đồng bộ TongThietHai từ DB (an toàn)
            existing.TongThietHai = await _context.ThietHaiTaiSans
                .Where(x => x.VuViecTTXHId == id && x.trang_thai == "active")
                .SumAsync(x => x.GiaTri);

            await _context.SaveChangesAsync();
            TempData["Success"] = "Cập nhật thông tin vụ việc thành công!";
            return RedirectToAction("Edit", new { id = model.Id });
        }

        // =========================================================
        // AJAX: Helper tính lại TongThietHai
        // =========================================================
        private async Task RecalcTongThietHai(int vuViecId)
        {
            var vv = await _context.VuViecTTXHs.FindAsync(vuViecId);
            if (vv == null) return;
            vv.TongThietHai = await _context.ThietHaiTaiSans
                .Where(x => x.VuViecTTXHId == vuViecId && x.trang_thai == "active")
                .SumAsync(x => x.GiaTri);
            await _context.SaveChangesAsync();
        }

        // =========================================================
        // AJAX: THIỆT HẠI VỀ NGƯỜI (Bị hại)
        // =========================================================
        [HttpGet]
        public async Task<IActionResult> GetDsBiHai(int vuViecId)
        {
            var list = await _context.ThietHaiVeNguois
                .Where(x => x.VuViecId == vuViecId && x.trang_thai == "active")
                .OrderBy(x => x.NguoiThietHaiId)
                .Select(x => new {
                    x.NguoiThietHaiId,
                    x.HoTen,
                    NgaySinh = x.NgaySinh.HasValue ? x.NgaySinh.Value.ToString("dd/MM/yyyy") : "",
                    GioiTinh = x.GioiTinh == 1 ? "Nam" : x.GioiTinh == 2 ? "Nữ" : "Khác",
                    TinhTrangId = x.TinhTrang,
                    x.SoCMT,
                    x.NguyenNhan
                }).ToListAsync();

            // Lấy tên tình trạng
            var allTT = await _context.DmTinhTrangThietHaiVeNguois.ToListAsync();
            var result = list.Select(x => new {
                x.NguoiThietHaiId, x.HoTen, x.NgaySinh, x.GioiTinh, x.SoCMT, x.NguyenNhan,
                TinhTrang = allTT.FirstOrDefault(t => t.TinhTrangId == x.TinhTrangId)?.TenTinhTrang ?? ""
            });
            return Json(result);
        }

        [HttpPost]
        public async Task<IActionResult> ThemBiHai(int vuViecId, string? hoTen, string? ngaySinh,
            short? gioiTinh, int? tinhTrangId, string? soCmt, string? nguyenNhan)
        {
            if (string.IsNullOrWhiteSpace(hoTen))
                return Json(new { success = false, message = "Vui lòng nhập họ tên bị hại!" });
            var vv = await _context.VuViecTTXHs.FindAsync(vuViecId);
            if (vv == null) return Json(new { success = false, message = "Không tìm thấy vụ việc!" });

            var bh = new ThietHaiVeNguoi
            {
                VuViecId  = vuViecId,
                HoTen     = hoTen,
                NgaySinh  = DateTime.TryParse(ngaySinh, out var ns) ? ns : (DateTime?)null,
                GioiTinh  = gioiTinh,
                TinhTrang = tinhTrangId,
                SoCMT     = soCmt,
                NguyenNhan= nguyenNhan,
                trang_thai= "active",
                ngay_tao  = DateTime.Now
            };
            _context.ThietHaiVeNguois.Add(bh);
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Thêm bị hại thành công!", newId = bh.NguoiThietHaiId });
        }

        [HttpPost]
        public async Task<IActionResult> XoaBiHai(int id)
        {
            var bh = await _context.ThietHaiVeNguois.FindAsync(id);
            if (bh == null) return Json(new { success = false, message = "Không tìm thấy bản ghi!" });
            _context.ThietHaiVeNguois.Remove(bh);
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Xóa bị hại thành công!" });
        }

        // =========================================================
        // AJAX: THIỆT HẠI TÀI SẢN
        // =========================================================
        [HttpGet]
        public async Task<IActionResult> GetDsTaiSanThietHai(int vuViecId)
        {
            var list = await _context.ThietHaiTaiSans
                .Where(x => x.VuViecTTXHId == vuViecId && x.trang_thai == "active")
                .OrderBy(x => x.Id)
                .Select(x => new { x.Id, x.LoaiTaiSan, x.SoLuong, x.GiaTri, x.GhiChu })
                .ToListAsync();
            return Json(list);
        }

        [HttpPost]
        public async Task<IActionResult> ThemTaiSanThietHai(int vuViecId, string? loaiTaiSan,
            int soLuong, decimal giaTri, string? ghiChu)
        {
            if (string.IsNullOrWhiteSpace(loaiTaiSan))
                return Json(new { success = false, message = "Vui lòng chọn loại tài sản!" });
            var vv = await _context.VuViecTTXHs.FindAsync(vuViecId);
            if (vv == null) return Json(new { success = false, message = "Không tìm thấy vụ việc!" });

            var ts = new ThietHaiTaiSan
            {
                VuViecTTXHId = vuViecId,
                LoaiTaiSan   = loaiTaiSan,
                SoLuong      = soLuong > 0 ? soLuong : 1,
                GiaTri       = giaTri,
                GhiChu       = ghiChu,
                trang_thai   = "active",
                ngay_tao     = DateTime.Now
            };
            _context.ThietHaiTaiSans.Add(ts);
            await _context.SaveChangesAsync();
            await RecalcTongThietHai(vuViecId);

            decimal tongThietHai = await _context.ThietHaiTaiSans
                .Where(x => x.VuViecTTXHId == vuViecId && x.trang_thai == "active")
                .SumAsync(x => x.GiaTri);

            return Json(new { success = true, message = "Thêm tài sản thành công!",
                newId = ts.Id, tongThietHai = tongThietHai });
        }

        [HttpPost]
        public async Task<IActionResult> XoaTaiSanThietHai(int id)
        {
            var ts = await _context.ThietHaiTaiSans.FindAsync(id);
            if (ts == null) return Json(new { success = false, message = "Không tìm thấy bản ghi!" });
            int vuViecId = ts.VuViecTTXHId;
            _context.ThietHaiTaiSans.Remove(ts);
            await _context.SaveChangesAsync();
            await RecalcTongThietHai(vuViecId);

            decimal tongThietHai = await _context.ThietHaiTaiSans
                .Where(x => x.VuViecTTXHId == vuViecId && x.trang_thai == "active")
                .SumAsync(x => x.GiaTri);

            return Json(new { success = true, message = "Xóa tài sản thành công!", tongThietHai = tongThietHai });
        }

        // =========================================================
        // AJAX: THU HỒI
        // =========================================================
        [HttpGet]
        public async Task<IActionResult> GetDsThuHoi(int vuViecId)
        {
            var allDV = await _context.DmDonVis.ToDictionaryAsync(d => d.DonViId, d => d.TenHienThi ?? d.TenDonVi);
            var list = await _context.ThuHois
                .Where(x => x.VuViecId == vuViecId && x.ThuHoi_ThuGiu == 1 && x.trang_thai == "active")
                .OrderBy(x => x.ThuHoiId)
                .ToListAsync();
            var result = list.Select(x => new {
                x.ThuHoiId,
                NgayThuHoi = x.NgayThuHoi.HasValue ? x.NgayThuHoi.Value.ToString("dd/MM/yyyy") : "",
                x.NguoiThuHoi,
                DonViThuHoi = x.DonViThuHoiId.HasValue && allDV.ContainsKey(x.DonViThuHoiId.Value)
                    ? allDV[x.DonViThuHoiId.Value] : ""
            });
            return Json(result);
        }

        [HttpPost]
        public async Task<IActionResult> ThemThuHoi(int vuViecId, string? ngayThuHoi,
            string? nguoiThuHoi, int? donViThuHoiId)
        {
            if (string.IsNullOrWhiteSpace(ngayThuHoi))
                return Json(new { success = false, message = "Vui lòng chọn ngày thu hồi!" });
            var vv = await _context.VuViecTTXHs.FindAsync(vuViecId);
            if (vv == null) return Json(new { success = false, message = "Không tìm thấy vụ việc!" });

            var th = new ThuHoi
            {
                VuViecId      = vuViecId,
                NgayThuHoi    = DateTime.TryParse(ngayThuHoi, out var d) ? d : (DateTime?)null,
                NguoiThuHoi   = nguoiThuHoi,
                DonViThuHoiId = donViThuHoiId,
                ThuHoi_ThuGiu = 1,
                trang_thai    = "active",
                ngay_tao      = DateTime.Now
            };
            _context.ThuHois.Add(th);
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Thêm lần thu hồi thành công!", newId = th.ThuHoiId });
        }

        [HttpPost]
        public async Task<IActionResult> XoaThuHoi(int id)
        {
            var th = await _context.ThuHois.FindAsync(id);
            if (th == null) return Json(new { success = false, message = "Không tìm thấy bản ghi!" });
            _context.ThuHois.Remove(th);
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Xóa lần thu hồi thành công!" });
        }

        // =========================================================
        // AJAX: THU GIỮ
        // =========================================================
        [HttpGet]
        public async Task<IActionResult> GetDsThuGiu(int vuViecId)
        {
            var allDV = await _context.DmDonVis.ToDictionaryAsync(d => d.DonViId, d => d.TenHienThi ?? d.TenDonVi);
            var list = await _context.ThuHois
                .Where(x => x.VuViecId == vuViecId && x.ThuHoi_ThuGiu == 2 && x.trang_thai == "active")
                .OrderBy(x => x.ThuHoiId)
                .ToListAsync();
            var result = list.Select(x => new {
                x.ThuHoiId,
                NgayThuGiu = x.NgayThuHoi.HasValue ? x.NgayThuHoi.Value.ToString("dd/MM/yyyy") : "",
                x.NguoiThuHoi,
                DonViThuGiu = x.DonViThuHoiId.HasValue && allDV.ContainsKey(x.DonViThuHoiId.Value)
                    ? allDV[x.DonViThuHoiId.Value] : ""
            });
            return Json(result);
        }

        [HttpPost]
        public async Task<IActionResult> ThemThuGiu(int vuViecId, string? ngayThuGiu,
            string? nguoiThuGiu, int? donViThuGiuId)
        {
            if (string.IsNullOrWhiteSpace(ngayThuGiu))
                return Json(new { success = false, message = "Vui lòng chọn ngày thu giữ!" });
            var vv = await _context.VuViecTTXHs.FindAsync(vuViecId);
            if (vv == null) return Json(new { success = false, message = "Không tìm thấy vụ việc!" });

            var tg = new ThuHoi
            {
                VuViecId      = vuViecId,
                NgayThuHoi    = DateTime.TryParse(ngayThuGiu, out var d) ? d : (DateTime?)null,
                NguoiThuHoi   = nguoiThuGiu,
                DonViThuHoiId = donViThuGiuId,
                ThuHoi_ThuGiu = 2,
                trang_thai    = "active",
                ngay_tao      = DateTime.Now
            };
            _context.ThuHois.Add(tg);
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Thêm lần thu giữ thành công!", newId = tg.ThuHoiId });
        }

        [HttpPost]
        public async Task<IActionResult> XoaThuGiu(int id)
        {
            var tg = await _context.ThuHois.FindAsync(id);
            if (tg == null) return Json(new { success = false, message = "Không tìm thấy bản ghi!" });
            _context.ThuHois.Remove(tg);
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Xóa lần thu giữ thành công!" });
        }

        // =========================================================
        // AJAX: ĐỐI TƯỢNG CÁ NHÂN
        // =========================================================
        [HttpGet]
        public async Task<IActionResult> GetDsDoiTuongCaNhan(int vuViecId)
        {
            var list = await _context.DoiTuongTTXHs
                .Where(x => x.VuViecTTXHId == vuViecId && x.trang_thai == "active"
                    && (x.HoTen == null || !x.HoTen.EndsWith(" (Tổ chức)")))
                .OrderBy(x => x.Id)
                .Select(x => new { x.Id, x.HoTen, NgaySinh = x.NgaySinh != null ? x.NgaySinh.Value.ToString("dd/MM/yyyy") : "",
                    x.GioiTinh, x.KetQuaXuLy, x.SoCMT, x.DiaChiThuongTru })
                .ToListAsync();
            return Json(list);
        }

        [HttpPost]
        public async Task<IActionResult> ThemDoiTuongCaNhan(int vuViecId, string? hoTen,
            string? gioiTinh, string? ngaySinh, string? soCmt, string? diaChiThuongTru, string? ketQuaXuLy)
        {
            if (string.IsNullOrWhiteSpace(hoTen))
                return Json(new { success = false, message = "Vui lòng nhập họ tên đối tượng!" });
            var vv = await _context.VuViecTTXHs.FindAsync(vuViecId);
            if (vv == null) return Json(new { success = false, message = "Không tìm thấy vụ việc!" });

            var dt = new DoiTuongTTXH
            {
                VuViecTTXHId    = vuViecId,
                HoTen           = hoTen,
                GioiTinh        = gioiTinh,
                NgaySinh        = DateTime.TryParse(ngaySinh, out var ns) ? ns : (DateTime?)null,
                SoCMT           = soCmt,
                DiaChiThuongTru = diaChiThuongTru,
                KetQuaXuLy      = ketQuaXuLy,
                trang_thai      = "active",
                ngay_tao        = DateTime.Now
            };
            _context.DoiTuongTTXHs.Add(dt);
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Thêm đối tượng thành công!", newId = dt.Id });
        }

        [HttpPost]
        public async Task<IActionResult> XoaDoiTuongCaNhan(int id)
        {
            var dt = await _context.DoiTuongTTXHs.FindAsync(id);
            if (dt == null) return Json(new { success = false, message = "Không tìm thấy bản ghi!" });
            _context.DoiTuongTTXHs.Remove(dt);
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Xóa đối tượng thành công!" });
        }

        // =========================================================
        // AJAX: ĐỐI TƯỢNG TỔ CHỨC
        // =========================================================
        [HttpGet]
        public async Task<IActionResult> GetDsDoiTuongToChuc(int vuViecId)
        {
            var list = await _context.DoiTuongTTXHs
                .Where(x => x.VuViecTTXHId == vuViecId && x.trang_thai == "active"
                    && x.HoTen != null && x.HoTen.EndsWith(" (Tổ chức)"))
                .OrderBy(x => x.Id)
                .Select(x => new { x.Id,
                    TenToChuc = x.HoTen != null ? x.HoTen.Replace(" (Tổ chức)", "") : "",
                    DiaChiTruSo = x.DiaChiThuongTru, x.KetQuaXuLy })
                .ToListAsync();
            return Json(list);
        }

        [HttpPost]
        public async Task<IActionResult> ThemDoiTuongToChuc(int vuViecId, string? tenToChuc,
            string? diaChiTruSo, string? ketQuaXuLy)
        {
            if (string.IsNullOrWhiteSpace(tenToChuc))
                return Json(new { success = false, message = "Vui lòng nhập tên tổ chức!" });
            var vv = await _context.VuViecTTXHs.FindAsync(vuViecId);
            if (vv == null) return Json(new { success = false, message = "Không tìm thấy vụ việc!" });

            var dt = new DoiTuongTTXH
            {
                VuViecTTXHId    = vuViecId,
                HoTen           = tenToChuc.Trim() + " (Tổ chức)",
                DiaChiThuongTru = diaChiTruSo,
                KetQuaXuLy      = ketQuaXuLy,
                trang_thai      = "active",
                ngay_tao        = DateTime.Now
            };
            _context.DoiTuongTTXHs.Add(dt);
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Thêm tổ chức thành công!", newId = dt.Id });
        }

        [HttpPost]
        public async Task<IActionResult> XoaDoiTuongToChuc(int id)
        {
            var dt = await _context.DoiTuongTTXHs.FindAsync(id);
            if (dt == null) return Json(new { success = false, message = "Không tìm thấy bản ghi!" });
            _context.DoiTuongTTXHs.Remove(dt);
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Xóa tổ chức thành công!" });
        }

        // =========================================================
        // UC_TTXH_03: Xóa vụ việc TTXH (soft delete)
        // =========================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var vv = await _context.VuViecTTXHs.FindAsync(id);
            if (vv == null) return NotFound();

            if (vv.TrangThaiBaoCao == "DaBaoCao"
                && !User.IsInRole("TBCAT")
                && !User.IsInRole("QuanTriVien"))
            {
                TempData["Error"] = "Không thể xóa vụ việc đã báo cáo lên cấp tỉnh!";
                return RedirectToAction("Index");
            }

            _context.VuViecTTXHs.Remove(vv);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Đã xóa vụ việc thành công!";
            return RedirectToAction("Index");
        }

        // =========================================================
        // UC_TTXH: Báo cáo lên cấp tỉnh
        // =========================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "TBCAX,TBCAT,QuanTriVien")]
        public async Task<IActionResult> BaoCaoLenCapTinh(int id)
        {
            var vv = await _context.VuViecTTXHs.FindAsync(id);
            if (vv == null) return NotFound();

            vv.TrangThaiBaoCao = "DaBaoCao";
            vv.NgayCapNhat = DateTime.Now;
            await _context.SaveChangesAsync();
            TempData["Success"] = "Đã báo cáo vụ việc lên cấp tỉnh thành công!";
            return RedirectToAction("Details", new { id });
        }

        // =========================================================
        // UC_TTXH_24: Xin phép chỉnh sửa vụ việc đã báo cáo
        // =========================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "TBCAX,CHTTCH,CHPTM")]
        public async Task<IActionResult> XinPhepSua(int vvId, string noiDungCanSua, string? giaiTrinhLyDo)
        {
            var vv = await _context.VuViecTTXHs.FindAsync(vvId);
            if (vv == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            var deXuat = new DeXuatSuaVuViecTTXH
            {
                VuViecTTXHId = vvId,
                NoiDungCanSua = noiDungCanSua,
                GiaiTrinhLyDo = giaiTrinhLyDo,
                TrangThai = "DangYeuCau",
                NgayDeXuat = DateTime.Now,
                trang_thai = "active"
            };
            _context.DeXuatSuaVuViecTTXHs.Add(deXuat);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Đã gửi đề xuất chỉnh sửa. Vui lòng chờ phê duyệt.";
            return RedirectToAction("Details", new { id = vvId });
        }

        // =========================================================
        // UC_TTXH_13: Phê duyệt/Từ chối đề xuất chỉnh sửa (TBCAT)
        // =========================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "TBCAT,QuanTriVien")]
        public async Task<IActionResult> PheDuyetSua(int deXuatId, bool dongY, string? lyDoTuChoi)
        {
            var deXuat = await _context.DeXuatSuaVuViecTTXHs.FindAsync(deXuatId);
            if (deXuat == null) return NotFound();

            deXuat.TrangThai = dongY ? "DaDuyet" : "TuChoi";
            deXuat.LyDoTuChoi = dongY ? null : lyDoTuChoi;
            deXuat.NgayPheDuyet = DateTime.Now;

            await _context.SaveChangesAsync();
            TempData["Success"] = dongY ? "Đã đồng ý cho chỉnh sửa." : "Đã từ chối đề xuất chỉnh sửa.";
            return RedirectToAction("Details", new { id = deXuat.VuViecTTXHId });
        }

        // =========================================================
        // QUẢN LÝ HỒ SƠ TÀI LIỆU
        // =========================================================
        [HttpGet]
        public async Task<IActionResult> GetTuLieu(int vuViecId)
        {
            try 
            {
                var tuLieus = await _context.TuLieus
                    .Where(t => t.BangDuLieu == "VuViecTTXH" && t.BanGhiId == vuViecId && t.TrangThai == "active")
                    .ToListAsync();
                
                var loaiTuLieuIds = tuLieus.Select(t => t.LoaiTuLieuId).Distinct().ToList();
                var danhMucLoai = await _context.DmLoaiTuLieus
                    .Where(l => loaiTuLieuIds.Contains(l.LoaiTuLieuId))
                    .ToDictionaryAsync(l => l.LoaiTuLieuId, l => l.TenLoaiTuLieu);

                var list = tuLieus.Select(t => new {
                    t.TuLieuId,
                    t.TenTuLieu,
                    t.MoTa,
                    t.TenAnh,
                    NgayTao = t.NgayTao.HasValue ? t.NgayTao.Value.ToString("dd/MM/yyyy HH:mm") : "",
                    LoaiTuLieu = t.LoaiTuLieuId.HasValue && danhMucLoai.ContainsKey(t.LoaiTuLieuId.Value) 
                        ? danhMucLoai[t.LoaiTuLieuId.Value] 
                        : ""
                }).ToList();

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> ThemTuLieu(int vuViecId, string tenTuLieu, int loaiTuLieuId, string? moTa, IFormFile? fileUpload)
        {
            var tuLieu = new TuLieu
            {
                BangDuLieu = "VuViecTTXH",
                BanGhiId = vuViecId,
                TenTuLieu = tenTuLieu,
                LoaiTuLieuId = loaiTuLieuId,
                MoTa = moTa,
                NgayTao = DateTime.Now,
                NguoiTao = int.TryParse(_userManager.GetUserId(User), out int uId) ? uId : null,
                TrangThai = "active"
            };

            if (fileUpload != null && fileUpload.Length > 0)
            {
                var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "TTXH");
                if (!Directory.Exists(uploadPath)) Directory.CreateDirectory(uploadPath);

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(fileUpload.FileName);
                var filePath = Path.Combine(uploadPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await fileUpload.CopyToAsync(stream);
                }
                tuLieu.TenAnh = $"/uploads/TTXH/{fileName}";
            }

            _context.TuLieus.Add(tuLieu);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> XoaTuLieu(int id)
        {
            var t = await _context.TuLieus.FindAsync(id);
            if (t != null)
            {
                _context.TuLieus.Remove(t);
                await _context.SaveChangesAsync();
                return Ok();
            }
            return NotFound();
        }

        [HttpGet]
        public async Task<IActionResult> GetDoiTuongCu(string loai)
        {
            try
            {
                var query = _context.DoiTuongCaNhans.AsQueryable();
                if (loai == "CaNhan")
                {
                    query = query.Where(x => x.HoTen != null && !x.HoTen.Contains("(Tổ chức)"));
                }
                else if (loai == "ToChuc")
                {
                    query = query.Where(x => x.HoTen != null && x.HoTen.Contains("(Tổ chức)"));
                }

                // Nhóm theo Cccd hoặc Tên tổ chức để không bị trùng lặp nhiều vụ việc (lấy mới nhất)
                var list = await query.ToListAsync();
                var distinctList = list.GroupBy(x => string.IsNullOrEmpty(x.SoCMT) ? x.HoTen : x.SoCMT)
                                    .Select(g => g.OrderByDescending(x => x.DoiTuongId).First())
                                    .Select(x => new
                                    {
                                        Id = x.DoiTuongId,
                                        x.HoTen, // Cả tổ chức (đã dính chuỗi (Tổ chức) hoặc Tên cá nhân)
                                        x.GioiTinh,
                                        NgaySinh = x.NgaySinh?.ToString("yyyy-MM-dd"), // Format for input type="date"
                                        SoCccd = x.SoCMT,
                                        NgayCapCccd = x.NgayCapCMT?.ToString("yyyy-MM-dd"), // Format for input type="date"
                                        NoiCapCccd = x.NoiCapCMT,
                                        QuocTich = x.QuocTichId,
                                        DoanThe = x.DoanTheId,
                                        NgheNghiep = x.NgheNghiepId,
                                        DienQuanLy = x.dienquanly,
                                        x.CoTienAnTienSu,
                                        x.CoSuDungMaTuy,
                                        MaTinhQueQuan = x.QueQuan_TinhId,
                                        MaXaQueQuan = x.QueQuan_XaId,
                                        x.DiaChiThuongTru,
                                        MaTinhThuongTru = x.NoiThuongTru_TinhId,
                                        MaXaThuongTru = x.NoiThuongTru_XaId
                                    })
                                    .OrderBy(x => x.HoTen)
                                    .ToList();

                return Json(distinctList);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}
