using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using QuanLyAnNinhTratTu.Data;
using QuanLyAnNinhTratTu.Models;
using QuanLyAnNinhTratTu.Services;

namespace QuanLyAnNinhTratTu.Controllers
{
    [Authorize(Roles = "QuanTriVien")]
    public class QuanTriController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _context;
        private readonly IAuditLogService _auditLogService;

        public QuanTriController(UserManager<ApplicationUser> userManager, 
            RoleManager<IdentityRole> roleManager, 
            ApplicationDbContext context,
            IAuditLogService auditLogService)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
            _auditLogService = auditLogService;
        }

        // === QUẢN LÝ NGƯỜI DÙNG ===
        public async Task<IActionResult> NguoiDung()
        {
            var users = _userManager.Users.ToList();
            var userRoles = new Dictionary<string, IList<string>>();
            foreach (var u in users)
                userRoles[u.Id] = await _userManager.GetRolesAsync(u);
            ViewBag.UserRoles = userRoles;
            return View(users);
        }

        [HttpGet]
        public async Task<IActionResult> TaoNguoiDung()
        {
            ViewBag.Roles = _roleManager.Roles.Select(r => r.Name).ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TaoNguoiDung(string userName, string email, string hoTen,
            string donVi, string cap, string role, string password)
        {
            var user = new ApplicationUser
            {
                UserName = userName, Email = email, HoTen = hoTen,
                DonVi = donVi, Cap = cap, IsActive = true, EmailConfirmed = true
            };
            var result = await _userManager.CreateAsync(user, password);
            if (result.Succeeded)
            {
                if (!string.IsNullOrEmpty(role))
                    await _userManager.AddToRoleAsync(user, role);
                TempData["Success"] = $"Đã tạo tài khoản '{userName}' thành công!";
            }
            else
            {
                TempData["Error"] = string.Join(", ", result.Errors.Select(e => e.Description));
            }
            return RedirectToAction("NguoiDung");
        }

        [HttpPost]
        public async Task<IActionResult> KhoaNguoiDung(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();
            user.IsActive = !user.IsActive;
            await _userManager.UpdateAsync(user);
            TempData["Success"] = user.IsActive ? "Đã mở khóa tài khoản." : "Đã khóa tài khoản.";
            return RedirectToAction("NguoiDung");
        }

        [HttpPost]
        public async Task<IActionResult> DoiMatKhau(string userId, string matKhauMoi)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, matKhauMoi);
            TempData[result.Succeeded ? "Success" : "Error"] = result.Succeeded
                ? "Đã đổi mật khẩu thành công!" : string.Join(", ", result.Errors.Select(e => e.Description));
            return RedirectToAction("NguoiDung");
        }

        // === PHÂN QUYỀN ===
        public IActionResult PhanQuyen()
        {
            ViewBag.Roles = _roleManager.Roles.ToList();
            return View();
        }

        public IActionResult NhomNguoiDung()
        {
            var roles = _roleManager.Roles.ToList();
            return View(roles);
        }

        // === NHẬT KÝ HỆ THỐNG ===
        public async Task<IActionResult> NhatKyHeThong(DateTime? tuNgay, DateTime? denNgay, string? userName, string? hanhDong, int trang = 1)
        {
            int soLuong = 50;
            var logs = await _auditLogService.LayNhatKy(tuNgay, denNgay, userName, hanhDong, trang, soLuong);
            var total = await _auditLogService.DemNhatKy(tuNgay, denNgay, userName, hanhDong);

            ViewBag.TuNgay = tuNgay?.ToString("yyyy-MM-dd");
            ViewBag.DenNgay = denNgay?.ToString("yyyy-MM-dd");
            ViewBag.UserName = userName;
            ViewBag.HanhDong = hanhDong;
            ViewBag.TrangHienTai = trang;
            ViewBag.TongSoTrang = (int)Math.Ceiling((double)total / soLuong);

            return View(logs);
        }
    }
}
