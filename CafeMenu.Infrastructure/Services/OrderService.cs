using CafeMenu.Application.DTOs.Orders;
using CafeMenu.Application.Services;
using CafeMenu.Domain.Entities;
using CafeMenu.Domain.Enums;
using CafeMenu.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CafeMenu.Infrastructure.Services;

public class OrderService : IOrderService
{
    private readonly CafeMenuDbContext _context;

    public OrderService(CafeMenuDbContext context)
    {
        _context = context;
    }

    // ثبت سفارش جدید
    public async Task<int> CreateOrderAsync(CreateOrderDto orderDto)
    {
        if (orderDto.Items == null || !orderDto.Items.Any())
            throw new Exception("سبد خرید خالی است.");

        if (orderDto.TableNumber <= 0)
            throw new Exception("شماره میز معتبر نیست.");

        if (orderDto.Items.Any(i => i.ProductId <= 0))
            throw new Exception("شناسه محصول معتبر نیست.");

        if (orderDto.Items.Any(i => i.Quantity < 1 || i.Quantity > 100))
            throw new Exception("تعداد محصولات معتبر نیست.");

        // ادغام محصولات تکراری
        var requestedItems = orderDto.Items
            .GroupBy(i => i.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                Quantity = g.Sum(i => i.Quantity)
            })
            .ToList();

        if (requestedItems.Any(i => i.Quantity > 100))
            throw new Exception("حداکثر تعداد هر محصول ۱۰۰ عدد است.");

        var productIds = requestedItems
            .Select(i => i.ProductId)
            .ToList();

        // دریافت محصولات فعال و موجود از دیتابیس
        var products = await _context.Products
            .Where(p =>
                productIds.Contains(p.Id) &&
                p.IsActive &&
                p.IsAvailable)
            .ToListAsync();

        if (products.Count != productIds.Count)
            throw new Exception(
                "یک یا چند محصول دیگر موجود نیستند. لطفاً سبد خرید را به‌روزرسانی کنید.");

        // ساخت سفارش
        var order = new Order
        {
            CustomerName = string.Empty,
            CustomerPhone = string.Empty,
            TableNumber = orderDto.TableNumber,
            Description = null,
            Status = OrderStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        decimal totalAmount = 0;

        // محاسبه قیمت فقط با اطلاعات دیتابیس
        foreach (var requestedItem in requestedItems)
        {
            var product = products.First(
                p => p.Id == requestedItem.ProductId);

            decimal subtotal =
                product.Price * requestedItem.Quantity;

            var orderItem = new OrderItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                UnitPrice = product.Price,
                Quantity = requestedItem.Quantity,
                Subtotal = subtotal
            };

            order.Items.Add(orderItem);

            totalAmount += subtotal;
        }

        order.TotalAmount = totalAmount;

        // ذخیره سفارش
        await _context.Orders.AddAsync(order);

        await _context.SaveChangesAsync();

        return order.Id;
    }

    // دریافت تمام سفارش‌ها
    public async Task<List<OrderDto>> GetAllOrdersAsync()
    {
        var orders = await _context.Orders
            .Include(o => o.Items)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        return orders.Select(MapToDto).ToList();
    }

    // دریافت سفارش با شناسه
    public async Task<OrderDto?> GetOrderByIdAsync(int id)
    {
        var order = await _context.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null)
            return null;

        return MapToDto(order);
    }

    // دریافت سفارش‌ها با شماره تلفن (برای سازگاری با ساختار قبلی)
    public async Task<List<OrderDto>> GetOrdersByPhoneAsync(string phone)
    {
        var orders = await _context.Orders
            .Include(o => o.Items)
            .Where(o => o.CustomerPhone == phone)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        return orders.Select(MapToDto).ToList();
    }

    // تغییر وضعیت سفارش
    public async Task UpdateOrderStatusAsync(
        int orderId,
        OrderStatus status)
    {
        if (!Enum.IsDefined(typeof(OrderStatus), status))
            throw new Exception("وضعیت سفارش معتبر نیست.");

        var order = await _context.Orders
            .FirstOrDefaultAsync(o => o.Id == orderId);

        if (order == null)
            throw new Exception("سفارش پیدا نشد.");

        // فقط سفارش جدید می‌تواند تکمیل شود
        if (order.Status != OrderStatus.Pending)
            throw new Exception("این سفارش قبلاً انجام شده است.");

        // در این سیستم فقط انتقال به Completed مجاز است
        if (status != OrderStatus.Completed)
            throw new Exception("وضعیت درخواستی مجاز نیست.");

        order.Status = OrderStatus.Completed;
        order.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
    }

    // تبدیل Entity به DTO
    private static OrderDto MapToDto(Order order)
    {
        return new OrderDto
        {
            Id = order.Id,
            CustomerName = order.CustomerName,
            CustomerPhone = order.CustomerPhone,
            TableNumber = order.TableNumber,
            TotalAmount = order.TotalAmount,
            Status = order.Status,
            Description = order.Description,
            CreatedAt = order.CreatedAt,

            Items = order.Items.Select(item => new OrderItemDto
            {
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                UnitPrice = item.UnitPrice,
                Quantity = item.Quantity,
                Subtotal = item.Subtotal
            }).ToList()
        };
    }
}