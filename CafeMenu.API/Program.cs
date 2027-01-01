using CafeMenu.Infrastructure.Data;
using CafeMenu.Infrastructure.Identity;
using CafeMenu.Application.Interfaces;
using CafeMenu.Infrastructure.Repositories;
using CafeMenu.Application.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using CafeMenu.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;
using CafeMenu.API.Filters;

var builder = WebApplication.CreateBuilder(args);

// اتصال به SQL Server
builder.Services.AddDbContext<CafeMenuDbContext>(options =>
options.UseSqlServer(
builder.Configuration.GetConnectionString("DefaultConnection")
));

// تنظیم ASP.NET Core Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;

    options.User.RequireUniqueEmail = false;

})
.AddEntityFrameworkStores<CafeMenuDbContext>()
.AddDefaultTokenProviders();

// تنظیم Cookie Authentication
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.Cookie.Name = "CafeMenu.Admin";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
});

// ثبت MVC و API
builder.Services.AddControllersWithViews(options => { options.Filters.AddService<CafeSettingsFilter>(); });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// ثبت Repositoryها
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ICafeSettingsRepository, CafeSettingsRepository>();

// ثبت Serviceها
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ICafeSettingsService, CafeSettingsService>();
builder.Services.AddScoped<CafeSettingsFilter>();
// ثبت Admin Seeder
builder.Services.AddScoped<AdminSeeder>(); 
var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var adminSeeder = scope.ServiceProvider
        .GetRequiredService<AdminSeeder>();

    await adminSeeder.SeedAsync();
}
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// ترتیب این دو مهم است
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapDefaultControllerRoute();

app.Run();