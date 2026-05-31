using TaskManagement.Api.Models;

namespace TaskManagement.Api.DTOs.Tasks;

public record CreateTaskRequest(
    string Title,
    string? Description,
    TaskPriority Priority,
    DateTime? DueDateUtc
);
