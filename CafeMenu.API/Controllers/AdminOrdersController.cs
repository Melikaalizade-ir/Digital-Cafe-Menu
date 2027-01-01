using CafeMenu.Application.Services;
using CafeMenu.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CafeMenu.API.Controllers;

[Authorize(Roles = "Admin")]
public class AdminOrdersController : Controller
{
    private readonly IOrderService _orderService;

    public AdminOrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    // نمایش سفارش‌ها
    public async Task<IActionResult> Index()
    {
        var orders = await _orderService.GetAllOrdersAsync();

        return View(orders);
    }

    // تغییر وضعیت سفارش به انجام‌شده
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkCompleted(int id)
    {
        try
        {
            await _orderService.UpdateOrderStatusAsync(
                id,
                OrderStatus.Completed);

            TempData["SuccessMessage"] = "سفارش با موفقیت انجام‌شده ثبت شد.";
        }
        catch (Exception)
        {
            TempData["ErrorMessage"] = "تغییر وضعیت سفارش انجام نشد.";
        }

        return RedirectToAction(nameof(Index));
    }
}