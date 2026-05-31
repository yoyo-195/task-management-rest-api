using TaskManagement.Api.Models;

namespace TaskManagement.Api.DTOs.Tasks;

public record TaskResponse(
    int Id,
    string Title,
    string? Description,
    TaskStatusType Status,
    TaskPriority Priority,
    DateTime? DueDateUtc,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc,
    int AssignedUserId
);
