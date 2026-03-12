using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using QuanLyAnNinhTratTu.Models;
using QuanLyAnNinhTratTu.Services;

namespace QuanLyAnNinhTratTu.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IAuditLogService _auditLogService;

        public AccountController(SignInManager<ApplicationUser> signInManager, 
            UserManager<ApplicationUser> userManager,
            IAuditLogService auditLogService)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _auditLogService = auditLogService;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (!ModelState.IsValid) return View(model);

            var result = await _signInManager.PasswordSignInAsync(model.UserName, model.Password, model.RememberMe, lockoutOnFailure: true);

            if (result.Succeeded)
            {
                var user = await _userManager.FindByNameAsync(model.UserName);
                await _auditLogService.GhiNhatKy(
                    userId: user?.Id, userName: model.UserName, hoTen: user?.HoTen, donVi: user?.DonVi,
                    hanhDong: "DangNhap", doiTuong: "NguoiDung", doiTuongId: null,
                    chiTiet: "Đăng nhập hệ thống", ip: HttpContext.Connection.RemoteIpAddress?.ToString(),
                    userAgent: Request.Headers["User-Agent"].ToString(), thanhCong: true);

                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);
                return RedirectToAction("Index", "Home");
            }

            if (result.IsLockedOut)
            {
                await _auditLogService.GhiNhatKy(
                    userId: null, userName: model.UserName, hoTen: null, donVi: null,
                    hanhDong: "DangNhap", doiTuong: "NguoiDung", doiTuongId: null,
                    chiTiet: "Tài khoản bị tạm khóa do nhập sai nhiều lần", ip: HttpContext.Connection.RemoteIpAddress?.ToString(),
                    userAgent: Request.Headers["User-Agent"].ToString(), thanhCong: false, lyDoThatBai: "Tài khoản bị khóa (Lockout)");

                ModelState.AddModelError(string.Empty, "Tài khoản của bạn đã bị tạm khóa do nhập sai nhiều lần. Vui lòng thử lại sau 15 phút.");
                return View(model);
            }

            await _auditLogService.GhiNhatKy(
                userId: null, userName: model.UserName, hoTen: null, donVi: null,
                hanhDong: "DangNhap", doiTuong: "NguoiDung", doiTuongId: null,
                chiTiet: "Sai tên đăng nhập hoặc mật khẩu", ip: HttpContext.Connection.RemoteIpAddress?.ToString(),
                userAgent: Request.Headers["User-Agent"].ToString(), thanhCong: false, lyDoThatBai: "Sai thông tin đăng nhập");

            ModelState.AddModelError(string.Empty, "Tên đăng nhập hoặc mật khẩu không đúng.");
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            var userName = User.Identity?.Name;
            var user = await _userManager.GetUserAsync(User);

            await _auditLogService.GhiNhatKy(
                userId: user?.Id, userName: userName, hoTen: user?.HoTen, donVi: user?.DonVi,
                hanhDong: "DangXuat", doiTuong: "NguoiDung", doiTuongId: null,
                chiTiet: "Đăng xuất hệ thống", ip: HttpContext.Connection.RemoteIpAddress?.ToString(),
                userAgent: Request.Headers["User-Agent"].ToString(), thanhCong: true);

            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult CheckSession()
        {
            if (User.Identity?.IsAuthenticated == true)
                return Json(new { isAuthenticated = true });
            return Json(new { isAuthenticated = false });
        }

        public IActionResult AccessDenied() => View();
    }
}
