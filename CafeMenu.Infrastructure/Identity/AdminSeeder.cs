using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace CafeMenu.Infrastructure.Identity;

public class AdminSeeder
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IConfiguration _configuration;

    public AdminSeeder(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _configuration = configuration;
    }

    public async Task SeedAsync()
    {
        const string roleName = "Admin";

        // ساخت نقش Admin در صورت نبودن
        if (!await _roleManager.RoleExistsAsync(roleName))
        {
            var roleResult = await _roleManager.CreateAsync(
                new IdentityRole(roleName));

            if (!roleResult.Succeeded)
            {
                throw new Exception(
                    "Failed to create Admin role: " +
                    string.Join(", ", roleResult.Errors.Select(e => e.Description)));
            }
        }

        // دریافت اطلاعات حساب مدیر از تنظیمات برنامه
        var username = _configuration["InitialAdmin:UserName"];
        var password = _configuration["InitialAdmin:Password"];
        var fullName = _configuration["InitialAdmin:FullName"];

        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new Exception(
                "Initial admin username or password is not configured.");
        }

        var adminUser = await _userManager.FindByNameAsync(username);

        // ساخت حساب مدیر در صورت نبودن
        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = username,
                FullName = fullName ?? "مدیر کافه"
            };

            var userResult = await _userManager.CreateAsync(
                adminUser, password);

            if (!userResult.Succeeded)
            {
                throw new Exception(
                    "Failed to create admin user: " +
                    string.Join(", ", userResult.Errors.Select(e => e.Description)));
            }
        }

        // اختصاص نقش Admin به حساب
        if (!await _userManager.IsInRoleAsync(adminUser, roleName))
        {
            var roleResult = await _userManager.AddToRoleAsync(
                adminUser, roleName);

            if (!roleResult.Succeeded)
            {
                throw new Exception(
                    "Failed to assign Admin role: " +
                    string.Join(", ", roleResult.Errors.Select(e => e.Description)));
            }
        }
    }
}