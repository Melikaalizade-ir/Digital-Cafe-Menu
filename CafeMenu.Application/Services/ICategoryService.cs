using CafeMenu.Application.DTOs;
using System.Collections.Generic;

namespace CafeMenu.Application.Services;

public interface ICategoryService
{
    Task<List<CategoryDto>> GetAllAsync();
    Task<CategoryDto?> GetByIdAsync(int id);
    Task CreateAsync(CategoryDto category);
    Task UpdateAsync(int id, CategoryDto category);
    Task DeleteAsync(int id);
}