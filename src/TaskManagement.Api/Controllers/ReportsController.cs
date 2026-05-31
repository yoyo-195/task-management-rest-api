using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Api.Data;
using TaskManagement.Api.Services;

namespace TaskManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReportsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly CurrentUserService _currentUser;

    public ReportsController(AppDbContext db, CurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard()
    {
        var query = _db.Tasks.AsQueryable();
        if (!_currentUser.IsAdmin)
            query = query.Where(t => t.AssignedUserId == _currentUser.UserId);

        var total = await query.CountAsync();
        var byStatus = await query.GroupBy(t => t.Status).Select(g => new { Status = g.Key.ToString(), Count = g.Count() }).ToListAsync();
        var byPriority = await query.GroupBy(t => t.Priority).Select(g => new { Priority = g.Key.ToString(), Count = g.Count() }).ToListAsync();
        var overdue = await query.CountAsync(t => t.DueDateUtc != null && t.DueDateUtc < DateTime.UtcNow && t.Status != Models.TaskStatusType.Done);

        return Ok(new { total, overdue, byStatus, byPriority });
    }
}
