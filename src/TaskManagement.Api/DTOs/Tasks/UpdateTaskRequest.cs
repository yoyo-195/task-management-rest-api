using TaskManagement.Api.Models;

namespace TaskManagement.Api.DTOs.Tasks;

public record UpdateTaskRequest(
    string Title,
    string? Description,
    TaskStatusType Status,
    TaskPriority Priority,
    DateTime? DueDateUtc
);
