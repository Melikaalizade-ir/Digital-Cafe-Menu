using CafeMenu.Application.DTOs; using CafeMenu.Application.Interfaces; using CafeMenu.Domain.Entities;
namespace CafeMenu.Application.Services;
public class CategoryService : ICategoryService {
    private readonly ICategoryRepository _categoryRepository;
    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<List<CategoryDto>> GetAllAsync()
    {
        var categories = await _categoryRepository.GetAllAsync();

        return categories.Select(c => new CategoryDto
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description,
            DisplayOrder = c.DisplayOrde,
            IsActive = c.IsActive
        }).ToList();
    }

    public async Task<CategoryDto?> GetByIdAsync(int id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);

        if (category == null)
            return null;

        return new CategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            DisplayOrder = category.DisplayOrde,
            IsActive = category.IsActive
        };
    }

    public async Task CreateAsync(CategoryDto category)
    {
        var newCategory = new Category
        {
            Name = category.Name,
            Description = category.Description,
            DisplayOrde = category.DisplayOrder,
            IsActive = category.IsActive
        };

        await _categoryRepository.AddAsync(newCategory);
    }

    public async Task UpdateAsync(int id, CategoryDto category)
    {
        var existingCategory = await _categoryRepository.GetByIdAsync(id);

        if (existingCategory == null)
            throw new Exception("Category not found.");

        existingCategory.Name = category.Name;
        existingCategory.Description = category.Description;
        existingCategory.DisplayOrde = category.DisplayOrder;
        existingCategory.IsActive = category.IsActive;

        await _categoryRepository.UpdateAsync(existingCategory);
    }

    public async Task DeleteAsync(int id)
    {
        var existingCategory = await _categoryRepository.GetByIdAsync(id);

        if (existingCategory == null)
            throw new Exception("Category not found.");

        if (existingCategory.Products.Any())
            throw new InvalidOperationException(
                "Cannot delete a category that contains products.");

        await _categoryRepository.DeleteAsync(id);
    }
}
