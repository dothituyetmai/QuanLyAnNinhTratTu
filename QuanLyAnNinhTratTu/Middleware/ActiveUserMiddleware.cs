using Microsoft.AspNetCore.Identity;
using QuanLyAnNinhTratTu.Models;

namespace QuanLyAnNinhTratTu.Middleware
{
    public class ActiveUserMiddleware
    {
        private readonly RequestDelegate _next;

        public ActiveUserMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            if (context.User.Identity?.IsAuthenticated == true)
            {
                var user = await userManager.GetUserAsync(context.User);
                if (user != null && !user.IsActive)
                {
                    // Tài khoản bị khóa -> buộc đăng xuất
                    await signInManager.SignOutAsync();
                    context.Response.Redirect("/Account/Login?locked=true");
                    return;
                }
            }

            await _next(context);
        }
    }
}
