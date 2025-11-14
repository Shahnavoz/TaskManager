using Microsoft.AspNetCore.Mvc;
using TaskManager.Entities;
using TaskManager.Responses;
using TaskManager.Services;

namespace TaskManager.Controllers;
[ApiController]
[Route("/api/[controller]")]
public class TaskItemController(ITaskManagerService taskManagerService): ControllerBase
{
    [HttpGet("AllTasks")]
    public async Task<List<TaskItem>> GetAllTasksAsync()
    {
        return await taskManagerService.GetAllTaskManagersAsync();
    }

    [HttpGet("{id}")]
    public async Task<Response<TaskItem>> GetTaskItemAsync(int id)
    {
        return await taskManagerService.GetTaskManagerByIdAsync(id);
    }

    [HttpPost]
    public async Task<Response<string>> AddTaskItemAsync(TaskItem taskItem)
    {
        return await taskManagerService.AddTaskManagerAsync(taskItem);
        
    }

    [HttpPut]
    public async Task<Response<string>> UpdateTaskItemAsync(TaskItem taskItem)
    {
        return await taskManagerService.UpdateTaskManagerAsync(taskItem);
    }

    [HttpDelete]
    public async Task<Response<string>> DeleteTaskItemAsync(int id)
    {
        return await taskManagerService.DeleteTaskManagerAsync(id);
    }

    [HttpGet("byCategoryId/{categoryId}")]
    public async Task<List<CategoryTasks>> GetTasksByCategoryAsync(int categoryId)
    {
        return await taskManagerService.GetTasksByCategoryAsync(categoryId);
    }
    
}