using CafeMenu.Application.DTOs.CafeSettings;
using CafeMenu.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
namespace CafeMenu.API.Controllers;

[Authorize(Roles = "Admin")]
public class SettingsController : Controller
{
    private readonly ICafeSettingsService _settingsService;
    private readonly IWebHostEnvironment _environment;

    public SettingsController(
        ICafeSettingsService settingsService,
        IWebHostEnvironment environment)
    {
        _settingsService = settingsService;
        _environment = environment;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var settings = await _settingsService.GetSettingsAsync();

        return View(settings);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(CafeSettingsDto settings, IFormFile? logoFile)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState
                .Where(x => x.Value != null && x.Value.Errors.Count > 0)
                .SelectMany(x => x.Value!.Errors)
                .Select(x => x.ErrorMessage);

            TempData["ErrorMessage"] = string.Join(" | ", errors);

            return View(settings);
        }
        var currentSettings = await _settingsService.GetSettingsAsync();

        settings.LogoUrl = currentSettings.LogoUrl;

        if (logoFile != null && logoFile.Length > 0)
        {
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var extension = Path.GetExtension(logoFile.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
            {
                ModelState.AddModelError("LogoUrl", "فرمت تصویر مجاز نیست.");
                return View(settings);
            }

            if (logoFile.Length > 2 * 1024 * 1024)
            {
                ModelState.AddModelError("LogoUrl", "حجم تصویر نباید بیشتر از ۲ مگابایت باشد.");
                return View(settings);
            }

            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "cafe");
            Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await logoFile.CopyToAsync(stream);
            }

            settings.LogoUrl = $"/uploads/cafe/{fileName}";
        }
        var form = await Request.ReadFormAsync();
        foreach (var item in form)
        {
            Console.WriteLine($"FORM FIELD: {item.Key} = [{item.Value}]");
        }
        settings.PhoneNumber = form["PhoneNumber"].ToString().Trim();
        settings.Address = form["Address"].ToString().Trim();
        settings.InstagramUrl = form["InstagramUrl"].ToString().Trim();
        settings.TelegramUrl = form["TelegramUrl"].ToString().Trim();
        settings.FooterText = form["FooterText"].ToString().Trim();

        await _settingsService.UpdateSettingsAsync(settings);
      
        TempData["SuccessMessage"] = "تنظیمات کافه با موفقیت ذخیره شد.";

        return RedirectToAction(nameof(Index));
    }

}