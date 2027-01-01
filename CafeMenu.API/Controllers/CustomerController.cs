using Microsoft.AspNetCore.Mvc;
using CafeMenu.Application.Services;
namespace CafeMenu.API.Controllers
{
    public class CustomerController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        public CustomerController(
        IProductService productService,
        ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        // صفحه خانه مشتری
        public async Task<IActionResult> Index()
        {
            var products = await _productService.GetAllAsync();
            var categories = await _categoryService.GetAllAsync();

            ViewBag.Products = products
            .Where(p => p.IsActive)
            .ToList();

            ViewBag.Categories = categories
            .Where(c => c.IsActive)
            .OrderBy(c => c.DisplayOrder)
            .ToList();

            return View();
        }

        // صفحه منوی کامل کافه
        public async Task<IActionResult> Menu()
        {
            var products = await _productService.GetAllAsync();
            var categories = await _categoryService.GetAllAsync();

            ViewBag.Products = products
            .Where(p => p.IsActive)
            .ToList();

            ViewBag.Categories = categories
            .Where(c => c.IsActive)
            .OrderBy(c => c.DisplayOrder)
            .ToList();

            return View();
        }

        // صفحه سبد خرید
        public IActionResult Cart()
        {
            return View();
        }

        // صفحه تسویه حساب
        public IActionResult Checkout()
        {
            return View();
        }
    }
}
