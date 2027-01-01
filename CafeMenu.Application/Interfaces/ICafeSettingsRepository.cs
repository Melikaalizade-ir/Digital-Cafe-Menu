using CafeMenu.Domain.Entities;

namespace CafeMenu.Application.Interfaces;

public interface ICafeSettingsRepository
{
    Task<CafeSettings?> GetSettingsAsync();

    Task UpdateAsync(CafeSettings settings);

    Task AddAsync(CafeSettings settings);
}