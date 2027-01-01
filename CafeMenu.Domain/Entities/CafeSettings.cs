using System.ComponentModel.DataAnnotations;
namespace CafeMenu.Domain.Entities;
public class CafeSettings {
    public int Id { get; set; }
    [Required]
    [MaxLength(150)]
    public string CafeName { get; set; } = "Cafe Menu";

    [MaxLength(500)]
    public string? LogoUrl { get; set; }

    [MaxLength(20)]
    public string? PhoneNumber { get; set; }

    [MaxLength(500)]
    public string? Address { get; set; }

    [MaxLength(300)]
    public string? InstagramUrl { get; set; }

    [MaxLength(300)]
    public string? TelegramUrl { get; set; }

    [MaxLength(1000)]
    public string? FooterText { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
