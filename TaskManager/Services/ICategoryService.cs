using TaskManager.Data;
using TaskManager.Entities;
using TaskManager.Responses;

namespace TaskManager.Services;

public interface ICategoryService
{
     Task<List<Category>> GetAllCategoriesAsync();
     Task<Response<Category>> GetCategoryByIdAsync(int id);
     Task<Response<string>> AddCategoryAsync(Category category);
     Task<Response<string>> UpdateCategoryAsync(Category category);
     Task<Response<string>> DeleteCategoryAsync(int id);
    
}