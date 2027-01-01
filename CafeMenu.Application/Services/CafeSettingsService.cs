using CafeMenu.Application.DTOs.CafeSettings;
using CafeMenu.Application.Interfaces;
using CafeMenu.Application.Services;
using CafeMenu.Domain.Entities;

namespace CafeMenu.Application.Services;

public class CafeSettingsService : ICafeSettingsService
{
    private readonly ICafeSettingsRepository _repository;

    public CafeSettingsService(ICafeSettingsRepository repository)
    {
        _repository = repository;
    }

    public async Task<CafeSettingsDto> GetSettingsAsync()
    {
        var settings = await _repository.GetSettingsAsync();

        if (settings == null)
        {
            return new CafeSettingsDto
            {
                CafeName = "کافه مدام",
                FooterText = "با عشق برای شما"
            };
        }

        return new CafeSettingsDto
        {
            CafeName = settings.CafeName,
            LogoUrl = settings.LogoUrl,
            PhoneNumber = settings.PhoneNumber,
            Address = settings.Address,
            InstagramUrl = settings.InstagramUrl,
            TelegramUrl = settings.TelegramUrl,
            FooterText = settings.FooterText
        };
    }

    public async Task UpdateSettingsAsync(CafeSettingsDto settingsDto)
    {
        var settings = await _repository.GetSettingsAsync();

        if (settings == null)
        {
            settings = new CafeSettings
            {
                CafeName = settingsDto.CafeName,
                LogoUrl = settingsDto.LogoUrl,
                PhoneNumber = settingsDto.PhoneNumber,
                Address = settingsDto.Address,
                InstagramUrl = settingsDto.InstagramUrl,
                TelegramUrl = settingsDto.TelegramUrl,
                FooterText = settingsDto.FooterText,
                UpdatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(settings);
            return;
        }

        settings.CafeName = settingsDto.CafeName;
        settings.LogoUrl = settingsDto.LogoUrl;
        settings.PhoneNumber = settingsDto.PhoneNumber;
        settings.Address = settingsDto.Address;
        settings.InstagramUrl = settingsDto.InstagramUrl;
        settings.TelegramUrl = settingsDto.TelegramUrl;
        settings.FooterText = settingsDto.FooterText;
        settings.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(settings);
    }
}