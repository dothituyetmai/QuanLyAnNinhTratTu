using Microsoft.AspNetCore.Identity;
using QuanLyAnNinhTratTu.Data;
using QuanLyAnNinhTratTu.Models;
using QuanLyAnNinhTratTu.Services;

namespace QuanLyAnNinhTratTu.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

            // === Seed dữ liệu danh mục hành chính ===
            await DanhMucSeeder.SeedAsync(context);

            // Tạo các vai trò
            string[] roles = { "TBCAT", "TBCAX", "CHTTCH", "CHPTM", "LDCAT", "TT", "QuanTriVien" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // Tạo tài khoản Admin
            var adminEmail = "admin@antt.gov.vn";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = "admin",
                    Email = adminEmail,
                    HoTen = "Quản trị viên",
                    DonVi = "CAT",
                    Cap = "Tinh",
                    IsActive = true,
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(adminUser, "Admin@123");
                await userManager.AddToRoleAsync(adminUser, "QuanTriVien");
            }

            // Tạo tài khoản TBCAT mẫu
            var tbcatEmail = "tbcat@antt.gov.vn";
            var tbcatUser = await userManager.FindByEmailAsync(tbcatEmail);
            if (tbcatUser == null)
            {
                tbcatUser = new ApplicationUser
                {
                    UserName = "tbcat",
                    Email = tbcatEmail,
                    HoTen = "Trực ban CAT",
                    DonVi = "CAT",
                    Cap = "Tinh",
                    IsActive = true,
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(tbcatUser, "Tbcat@123");
                await userManager.AddToRoleAsync(tbcatUser, "TBCAT");
            }

            // Tạo tài khoản TBCAX mẫu
            var tbcaxEmail = "tbcax@antt.gov.vn";
            var tbcaxUser = await userManager.FindByEmailAsync(tbcaxEmail);
            if (tbcaxUser == null)
            {
                tbcaxUser = new ApplicationUser
                {
                    UserName = "tbcax",
                    Email = tbcaxEmail,
                    HoTen = "Trực ban CA Xã",
                    DonVi = "Xã Phước Long",
                    Cap = "Xa",
                    IsActive = true,
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(tbcaxUser, "Tbcax@123");
                await userManager.AddToRoleAsync(tbcaxUser, "TBCAX");
            }
        }
    }
}
