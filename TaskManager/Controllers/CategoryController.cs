using Microsoft.AspNetCore.Mvc;
using TaskManager.Entities;
using TaskManager.Responses;
using TaskManager.Services;

namespace TaskManager.Controllers;
[ApiController]
[Route("/api/[controller]")]
public class CategoryController(ICategoryService categoryService):ControllerBase
{
    [HttpGet("All Categories")]
    public async Task<List<Category>> GetAllCategoriesAsync()
    {
        return await categoryService.GetAllCategoriesAsync();
    }

    [HttpGet("{id}")]
    public async Task<Response<Category>> GetCategoryAsync(int id)
    {
        return await categoryService.GetCategoryByIdAsync(id);
    }

    [HttpPost]
    public async Task<Response<string>> AddCategoryAsync(Category category)
    {
        return await categoryService.AddCategoryAsync(category);
    }

    [HttpPut]
    public async Task<Response<string>> UpdateCategoryAsync(Category category)
    {
        return await categoryService.UpdateCategoryAsync(category);
    }

    [HttpDelete]
    public async Task<Response<string>> DeleteCategoryAsync(int id)
    {
        return await categoryService.DeleteCategoryAsync(id);
    }
    
}