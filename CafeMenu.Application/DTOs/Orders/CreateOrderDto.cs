using System.ComponentModel.DataAnnotations;

namespace CafeMenu.Application.DTOs.Orders;

public class CreateOrderDto
{
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "شماره میز معتبر نیست.")]
    public int TableNumber { get; set; }

    [Required]
    [MinLength(1, ErrorMessage = "سفارش باید حداقل یک محصول داشته باشد.")]
    public List<CreateOrderItemDto> Items { get; set; } = new();
}