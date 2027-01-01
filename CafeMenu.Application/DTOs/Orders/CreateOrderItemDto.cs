using System.ComponentModel.DataAnnotations;

namespace CafeMenu.Application.DTOs.Orders;

public class CreateOrderItemDto
{
    [Required]
    public int ProductId { get; set; }

    [Range(1, 100)]
    public int Quantity { get; set; }
}