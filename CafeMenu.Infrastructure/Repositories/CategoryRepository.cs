using CafeMenu.Application.Interfaces; using CafeMenu.Domain.Entities; using CafeMenu.Infrastructure.Data; using Microsoft.EntityFrameworkCore;
namespace CafeMenu.Infrastructure.Repositories;
public class CategoryRepository : ICategoryRepository {
    private readonly CafeMenuDbContext _context;
    public CategoryRepository(CafeMenuDbContext context)
    {
        _context = context;
    }

    public async Task<List<Category>> GetAllAsync()
    {
        return await _context.Categories
            .Include(c => c.Products)
            .ToListAsync();
    }

    public async Task<Category?> GetByIdAsync(int id)
    {
        return await _context.Categories
            .Include(c => c.Products)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task AddAsync(Category category)
    {
        await _context.Categories.AddAsync(category);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Category category)
    {
        _context.Categories.Update(category);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var category = await _context.Categories.FindAsync(id);

        if (category is null)
            return;

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();
    }
}
