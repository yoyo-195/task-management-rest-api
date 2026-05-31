using Microsoft.EntityFrameworkCore;
using TaskManagement.Api.Data;
using TaskManagement.Api.Models;

namespace TaskManagement.Api.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly AppDbContext _db;

    public TaskRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<TaskItem>> GetTasksAsync(int userId, bool isAdmin, TaskStatusType? status, TaskPriority? priority, string? search, int page, int pageSize)
    {
        var query = _db.Tasks.AsQueryable();

        if (!isAdmin)
            query = query.Where(t => t.AssignedUserId == userId);

        if (status.HasValue)
            query = query.Where(t => t.Status == status.Value);

        if (priority.HasValue)
            query = query.Where(t => t.Priority == priority.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.ToLower();
            query = query.Where(t => t.Title.ToLower().Contains(term) || (t.Description != null && t.Description.ToLower().Contains(term)));
        }

        return await query
            .OrderByDescending(t => t.Priority)
            .ThenBy(t => t.DueDateUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<TaskItem?> GetByIdAsync(int id, int userId, bool isAdmin)
    {
        return await _db.Tasks.FirstOrDefaultAsync(t => t.Id == id && (isAdmin || t.AssignedUserId == userId));
    }

    public async Task<TaskItem> AddAsync(TaskItem item)
    {
        _db.Tasks.Add(item);
        await _db.SaveChangesAsync();
        return item;
    }

    public async Task<bool> DeleteAsync(TaskItem item)
    {
        _db.Tasks.Remove(item);
        await _db.SaveChangesAsync();
        return true;
    }

    public Task SaveChangesAsync() => _db.SaveChangesAsync();
}
