using CafeMenu.Application.DTOs;
using System.Collections.Generic;

namespace CafeMenu.Application.Services;

public interface IProductService
{
    Task<List<ProductDto>> GetAllAsync();
    Task<ProductDto?> GetByIdAsync(int id);
    Task CreateAsync(ProductDto product);
    Task UpdateAsync(int id, ProductDto product);
    Task DeleteAsync(int id);
}