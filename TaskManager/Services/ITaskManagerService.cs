using TaskManager.Entities;
using TaskManager.Responses;

namespace TaskManager.Services;
    
public interface ITaskManagerService
{
    Task<List<TaskItem>> GetAllTaskManagersAsync();
    Task<Response<TaskItem>> GetTaskManagerByIdAsync(int id);
    Task<Response<string>> AddTaskManagerAsync(TaskItem task);
    Task<Response<string>> UpdateTaskManagerAsync(TaskItem task);
    Task<Response<string>> DeleteTaskManagerAsync(int id);
    Task<List<CategoryTasks>> GetTasksByCategoryAsync(int categoryId);
}