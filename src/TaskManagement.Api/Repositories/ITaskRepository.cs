using TaskManagement.Api.Models;

namespace TaskManagement.Api.Repositories;

public interface ITaskRepository
{
    Task<List<TaskItem>> GetTasksAsync(int userId, bool isAdmin, TaskStatusType? status, TaskPriority? priority, string? search, int page, int pageSize);
    Task<TaskItem?> GetByIdAsync(int id, int userId, bool isAdmin);
    Task<TaskItem> AddAsync(TaskItem item);
    Task<bool> DeleteAsync(TaskItem item);
    Task SaveChangesAsync();
}
