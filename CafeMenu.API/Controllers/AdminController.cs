using CafeMenu.Application.Interfaces;
using CafeMenu.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CafeMenu.API.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;

    public AdminController(
        IProductService productService,
        ICategoryService categoryService)
    {
        _productService = productService;
        _categoryService = categoryService;
    }
    public async Task<IActionResult> Index()
    {
        var products = await _productService.GetAllAsync();
        var categories = await _categoryService.GetAllAsync();
        ViewBag.ProductCount = products.Count;
        ViewBag.CategoryCount = categories.Count;
        ViewBag.UnavailableCount = products.Count(p => !p.IsAvailable);
        var latestProducts = products
            .OrderByDescending(p => p.UpdatedAt ?? p.CreatedAt)
            .Take(5)
            .ToList();
        return View(latestProducts);
    }

}