using CafeMenu.Application.Interfaces;
using CafeMenu.Domain.Entities;
using CafeMenu.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CafeMenu.Infrastructure.Repositories;

public class CafeSettingsRepository : ICafeSettingsRepository
{
    private readonly CafeMenuDbContext _context;

    public CafeSettingsRepository(CafeMenuDbContext context)
    {
        _context = context;
    }

    public async Task<CafeSettings?> GetSettingsAsync()
    {
        return await _context.CafeSettings
            .FirstOrDefaultAsync();
    }

    public async Task AddAsync(CafeSettings settings)
    {
        await _context.CafeSettings.AddAsync(settings);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(CafeSettings settings)
    {
        _context.CafeSettings.Update(settings);
        await _context.SaveChangesAsync();
    }
}