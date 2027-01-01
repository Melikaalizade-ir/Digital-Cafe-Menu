using CafeMenu.Application.DTOs;
using CafeMenu.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace CafeMenu.API.Controllers;
[Authorize(Roles = "Admin")]
public class AdminCategoriesController : Controller
{
    private readonly ICategoryService _categoryService;
    public AdminCategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    // نمایش صفحه مدیریت دسته‌بندی‌ها
    public async Task<IActionResult> Index()
    {
        var categories = await _categoryService.GetAllAsync();

        return View(categories.OrderBy(c => c.DisplayOrder).ToList());
    }

    // افزودن دسته‌بندی
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryDto category)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(category.Name))
                throw new Exception("نام دسته‌بندی الزامی است.");

            if (category.DisplayOrder < 0)
                throw new Exception("ترتیب نمایش نمی‌تواند منفی باشد.");

            category.Name = category.Name.Trim();

            await _categoryService.CreateAsync(category);

            TempData["SuccessMessage"] =
            "دسته‌بندی با موفقیت اضافه شد.";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    // ویرایش دسته‌بندی
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CategoryDto category)
    {
        try
        {
            var existingCategory =
            await _categoryService.GetByIdAsync(category.Id);

            if (existingCategory == null)
                throw new Exception("دسته‌بندی موردنظر پیدا نشد.");

            if (string.IsNullOrWhiteSpace(category.Name))
                throw new Exception("نام دسته‌بندی الزامی است.");

            if (category.DisplayOrder < 0)
                throw new Exception("ترتیب نمایش نمی‌تواند منفی باشد.");

            category.Name = category.Name.Trim();

            await _categoryService.UpdateAsync(category.Id, category);

            TempData["SuccessMessage"] =
            "دسته‌بندی با موفقیت ویرایش شد.";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    // حذف دسته‌بندی
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var category = await _categoryService.GetByIdAsync(id);

            if (category == null)
                throw new Exception("دسته‌بندی موردنظر پیدا نشد.");

            await _categoryService.DeleteAsync(id);

            TempData["SuccessMessage"] =
            "دسته‌بندی با موفقیت حذف شد.";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}
