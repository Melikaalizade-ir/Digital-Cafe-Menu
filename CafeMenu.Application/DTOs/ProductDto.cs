namespace CafeMenu.Application.DTOs;

public class ProductDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public string? ImageUrl { get; set; }

    // وضعیت موجودی
    public bool IsAvailable { get; set; } = true;

    // وضعیت نمایش در منو
    public bool IsActive { get; set; } = true;

    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}