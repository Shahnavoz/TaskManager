using System.Net;
using Dapper;
using TaskManager.Data;
using TaskManager.Entities;
using TaskManager.Responses;

namespace TaskManager.Services;

public class TaskManagerService(ApplicationDbContext context):ITaskManagerService
{
    public async Task<List<TaskItem>> GetAllTaskManagersAsync()
    {
        using var conn = context.GetConnection();
        conn.Open();
        string query = "SELECT * FROM taskitems";
        var tasks = await conn.QueryAsync<TaskItem>(query);
        return tasks.ToList();
    }

    public async Task<Response<TaskItem>> GetTaskManagerByIdAsync(int id)
    {
        try
        {
            using var conn=context.GetConnection();
            conn.Open();
            string query = "SELECT * FROM taskitems where Id = @Id";
            var tasks = await conn.QueryFirstOrDefaultAsync<TaskItem>(query,id);
            return tasks==null ? new Response<TaskItem>(HttpStatusCode.InternalServerError,"Internal Server Error!!")
                : new Response<TaskItem>(HttpStatusCode.OK,"Found succesfully!", tasks);
            
            
            
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new Response<TaskItem>(HttpStatusCode.InternalServerError,"Internal Server Error!!");
        }
    }

    public async Task<Response<string>> AddTaskManagerAsync(TaskItem task)
    {
        try
        {
            using var conn=context.GetConnection();
            conn.Open();
            string query = "INSERT INTO taskitems(Id,Name) VALUES(@Id,@Name)";
            var result= await conn.ExecuteAsync(query,task);
            return result==0 ?  new Response<string>(HttpStatusCode.InternalServerError,"Internal Server Error!!")
                : new Response<string>(HttpStatusCode.OK,"Added succesfully!");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new Response<string>(HttpStatusCode.InternalServerError,"Internal Server Error!!");
        }
    }

    public async Task<Response<string>> UpdateTaskManagerAsync(TaskItem task)
    {
        try
        {
            using var conn=context.GetConnection();
            conn.Open();
            string query = "UPDATE taskitems SET Name = @Name WHERE Id = @Id";
            var result= await conn.ExecuteAsync(query,task);
            return result==0 ? new Response<string>(HttpStatusCode.InternalServerError,"Internal Server Error!!")
                : new Response<string>(HttpStatusCode.OK,"Updated succesfully!");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new Response<string>(HttpStatusCode.InternalServerError,"Internal Server Error!!");
        }
    }

    public async Task<Response<string>> DeleteTaskManagerAsync(int id)
    {
        try
        {
            using var conn=context.GetConnection();
            conn.Open();
            string query = "DELETE FROM taskitems WHERE Id = @Id";
            var result= await conn.ExecuteAsync(query,new { Id = id });
            return result==0  ? new Response<string>(HttpStatusCode.InternalServerError,"Internal Server Error!!")
                : new Response<string>(HttpStatusCode.OK,"Deleted succesfully!");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return new Response<string>(HttpStatusCode.InternalServerError,"Internal Server Error!!");
        }
    }

    public async Task<List<CategoryTasks>> GetTasksByCategoryAsync(int categoryId)
    {
        using var conn = context.GetConnection();
        conn.Open();
        string query="SELECT t.Id,t.Title, t.Description, c.Name AS CategoryName FROM taskitems AS t inner JOIN Categories AS c ON t.CategoryId = c.Id  WHERE t.CategoryId = @categoryId";

        var tasks = await conn.QueryAsync<CategoryTasks>(query,new {
            categoryId=categoryId
        });
        return tasks.ToList();
    }
}