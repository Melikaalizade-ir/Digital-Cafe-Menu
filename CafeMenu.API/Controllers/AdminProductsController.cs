using CafeMenu.Application.DTOs;
using CafeMenu.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CafeMenu.API.Controllers;

[Authorize(Roles = "Admin")]
public class AdminProductsController : Controller
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;
    private readonly IWebHostEnvironment _environment;

    public AdminProductsController(
        IProductService productService,
        ICategoryService categoryService,
        IWebHostEnvironment environment)
    {
        _productService = productService;
        _categoryService = categoryService;
        _environment = environment;
    }

    // نمایش صفحه مدیریت محصولات
    public async Task<IActionResult> Index()
    {
        var products = await _productService.GetAllAsync();
        var categories = await _categoryService.GetAllAsync();

        ViewBag.Categories = categories
            .Where(c => c.IsActive)
            .OrderBy(c => c.DisplayOrder)
            .ToList();

        return View(products);
    }

    // افزودن محصول
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        ProductDto product,
        IFormFile? image)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(product.Name))
                throw new Exception("نام محصول الزامی است.");

            if (product.Price <= 0)
                throw new Exception("قیمت محصول باید بیشتر از صفر باشد.");

            var category = await _categoryService
                .GetByIdAsync(product.CategoryId);

            if (category == null || !category.IsActive)
                throw new Exception("دسته‌بندی انتخاب‌شده معتبر نیست.");

            if (image != null)
                product.ImageUrl = await SaveImageAsync(image);

            await _productService.CreateAsync(product);

            TempData["SuccessMessage"] =
                "محصول با موفقیت اضافه شد.";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    // ویرایش محصول
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        ProductDto product,
        IFormFile? image)
    {
        try
        {
            var existingProduct =
                await _productService.GetByIdAsync(product.Id);

            if (existingProduct == null)
                throw new Exception("محصول موردنظر پیدا نشد.");

            if (string.IsNullOrWhiteSpace(product.Name))
                throw new Exception("نام محصول الزامی است.");

            if (product.Price <= 0)
                throw new Exception("قیمت محصول باید بیشتر از صفر باشد.");

            var category = await _categoryService
                .GetByIdAsync(product.CategoryId);

            if (category == null || !category.IsActive)
                throw new Exception("دسته‌بندی انتخاب‌شده معتبر نیست.");

            // حفظ تصویر قبلی در صورت انتخاب نکردن تصویر جدید
            product.ImageUrl = existingProduct.ImageUrl;

            if (image != null)
                product.ImageUrl = await SaveImageAsync(image);

            await _productService.UpdateAsync(product.Id, product);

            TempData["SuccessMessage"] =
                "محصول با موفقیت ویرایش شد.";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    // حذف محصول
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var product = await _productService.GetByIdAsync(id);

            if (product == null)
                throw new Exception("محصول موردنظر پیدا نشد.");

            await _productService.DeleteAsync(id);

            TempData["SuccessMessage"] =
                "محصول با موفقیت حذف شد.";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    // ذخیره تصویر محصول
    private async Task<string> SaveImageAsync(IFormFile image)
    {
        if (image.Length == 0)
            throw new Exception("فایل تصویر معتبر نیست.");

        const long maxFileSize = 2 * 1024 * 1024;

        if (image.Length > maxFileSize)
            throw new Exception("حجم تصویر نباید بیشتر از ۲ مگابایت باشد.");

        var allowedExtensions = new[]
        {
            ".jpg",
            ".jpeg",
            ".png",
            ".webp"
        };

        var extension = Path.GetExtension(image.FileName)
            .ToLowerInvariant();

        if (!allowedExtensions.Contains(extension))
            throw new Exception("فرمت تصویر مجاز نیست.");

        var uploadsFolder = Path.Combine(
            _environment.WebRootPath,
            "uploads",
            "products");

        Directory.CreateDirectory(uploadsFolder);

        var fileName = $"{Guid.NewGuid()}{extension}";

        var filePath = Path.Combine(uploadsFolder, fileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await image.CopyToAsync(stream);
        }

        return $"/uploads/products/{fileName}";
    }
}