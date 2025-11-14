using System.Net;
using Dapper;
using TaskManager.Data;
using TaskManager.Entities;
using TaskManager.Responses;

namespace TaskManager.Services;

public class CategoryService(ApplicationDbContext context): ICategoryService
{
    public async Task<List<Category>> GetAllCategoriesAsync()
    {
        using var conn = context.GetConnection();
        conn.Open();
        string query = "SELECT * FROM Categories";
        var tasks = await conn.QueryAsync<Category>(query);
        return tasks.ToList();

    }

    public async Task<Response<Category>> GetCategoryByIdAsync(int id)
    {
       using var conn = context.GetConnection();
       conn.Open();
       string query = "SELECT * FROM Categories WHERE Id = @Id";
       var task = await conn.QueryFirstOrDefaultAsync<Category>(query, new { Id = id });
       return task==null ? new Response<Category>(HttpStatusCode.InternalServerError,"Internal Server Error!")
           : new Response<Category>(HttpStatusCode.OK,"Found successfully!", task);
       
    }

    public async Task<Response<string>> AddCategoryAsync(Category category)
    {
        try
        {
            using  var conn = context.GetConnection();
            conn.Open();
            string query = "INSERT INTO Categories (Name,Description) VALUES (@Name,@Description)";
            var task = await conn.ExecuteAsync(query, category);
            return task==null ? new Response<string>(HttpStatusCode.InternalServerError,"Internal Server Error!")
                : new Response<string>(HttpStatusCode.OK,"Category added successfully!");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new Response<string>(HttpStatusCode.InternalServerError,"An error occured");
        }
    }

    public async Task<Response<string>> UpdateCategoryAsync(Category category)
    {
        try
        {
            using var conn = context.GetConnection();
            conn.Open();
            string query="update Categories set Name=@Name,Description=@Description where Id=@Id";
            var task = await conn.ExecuteAsync(query, category);
            return task==null ? new Response<string>(HttpStatusCode.InternalServerError,"Internal Server Error!")
             : new Response<string>(HttpStatusCode.OK,"Category updated successfully!");
            
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new Response<string>(HttpStatusCode.InternalServerError,"An error occured");
        }
    }

    public async Task<Response<string>> DeleteCategoryAsync(int id)
    {
        try
        {
            using var conn = context.GetConnection();
            conn.Open();
            string query = "delete from Categories where Id=@Id";
            var task = await conn.ExecuteAsync(query, id);
            return task==null ? new Response<string>(HttpStatusCode.InternalServerError,"Internal Server Error!")
                : new Response<string>(HttpStatusCode.OK,"Category deleted successfully!");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new Response<string>(HttpStatusCode.InternalServerError,"An error occured");
        }
    }
}