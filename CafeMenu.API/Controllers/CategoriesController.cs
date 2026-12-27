using CafeMenu.Application.DTOs; using CafeMenu.Application.Services; using Microsoft.AspNetCore.Mvc;
namespace CafeMenu.API.Controllers;
[ApiController] [Route("api / [controller]")] public class CategoriesController : ControllerBase {
    private readonly ICategoryService _categoryService;
    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var categories = await _categoryService.GetAllAsync();
        return Ok(categories);
    }

    [HttpGet("id")]
    public async Task<IActionResult> GetById(int id)
    {
        var category = await _categoryService.GetByIdAsync(id);

        if (category == null)
            return NotFound("Category not found.");

        return Ok(category);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CategoryDto category)
    {
        await _categoryService.CreateAsync(category);

        return Ok("Category created successfully.");
    }

    [HttpPut("id")]
    public async Task<IActionResult> Update(int id, CategoryDto category)
    {
        await _categoryService.UpdateAsync(id, category);

        return Ok("Category updated successfully.");
    }

    [HttpDelete("id")]
    public async Task<IActionResult> Delete(int id)
    {
        await _categoryService.DeleteAsync(id);

        return Ok("Category deleted successfully.");
    }
}
