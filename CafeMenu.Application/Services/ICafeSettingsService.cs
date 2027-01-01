using CafeMenu.Application.DTOs.CafeSettings;

namespace CafeMenu.Application.Services;

public interface ICafeSettingsService
{
    Task<CafeSettingsDto> GetSettingsAsync();

    Task UpdateSettingsAsync(CafeSettingsDto settings);
}