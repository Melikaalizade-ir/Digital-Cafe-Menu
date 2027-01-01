using System.ComponentModel.DataAnnotations;

namespace CafeMenu.Application.DTOs.CafeSettings;

public class CafeSettingsDto
{
    [Required]
    [MaxLength(150)]
    public string CafeName { get; set; } = string.Empty;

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
}