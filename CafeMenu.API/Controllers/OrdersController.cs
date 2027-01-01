using CafeMenu.Application.DTOs.Orders;
using CafeMenu.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace CafeMenu.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    // ثبت سفارش جدید توسط مشتری
    [HttpPost]
    public async Task<IActionResult> CreateOrder(
        [FromBody] CreateOrderDto orderDto)
    {
        try
        {
            var orderId = await _orderService.CreateOrderAsync(orderDto);

            return CreatedAtAction(
                nameof(GetOrderById),
                new { id = orderId },
                new
                {
                    message = "سفارش شما با موفقیت ثبت شد.",
                    orderId = orderId
                });
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }

    // دریافت جزئیات سفارش
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetOrderById(int id)
    {
        var order = await _orderService.GetOrderByIdAsync(id);

        if (order == null)
            return NotFound(new
            {
                message = "سفارش مورد نظر پیدا نشد."
            });

        return Ok(order);
    }
}