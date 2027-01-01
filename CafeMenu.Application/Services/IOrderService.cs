using CafeMenu.Application.DTOs.Orders;
using CafeMenu.Domain.Enums;

namespace CafeMenu.Application.Services;

public interface IOrderService
{
    // ثبت سفارش جدید
    Task<int> CreateOrderAsync(CreateOrderDto order);

    // دریافت تمام سفارش‌ها برای پنل مدیریت
    Task<List<OrderDto>> GetAllOrdersAsync();

    // دریافت یک سفارش با شناسه
    Task<OrderDto?> GetOrderByIdAsync(int id);

    // دریافت سفارش‌های یک مشتری
    Task<List<OrderDto>> GetOrdersByPhoneAsync(string phone);

    // تغییر وضعیت سفارش
    Task UpdateOrderStatusAsync(int orderId, OrderStatus status);
}