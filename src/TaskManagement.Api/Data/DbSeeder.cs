using TaskManagement.Api.Models;

namespace TaskManagement.Api.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (db.Users.Any()) return;

        var admin = new AppUser
        {
            FullName = "Admin User",
            Email = "admin@example.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
            Role = "Admin"
        };

        var user = new AppUser
        {
            FullName = "Demo User",
            Email = "user@example.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("User123!"),
            Role = "User"
        };

        db.Users.AddRange(admin, user);
        db.SaveChanges();

        db.Tasks.AddRange(
            new TaskItem { Title = "Prepare API documentation", Description = "Document endpoints in README", Priority = TaskPriority.High, AssignedUserId = admin.Id },
            new TaskItem { Title = "Build task filtering", Description = "Support status and priority filters", Priority = TaskPriority.Medium, Status = TaskStatusType.InProgress, AssignedUserId = user.Id },
            new TaskItem { Title = "Write unit tests", Description = "Cover service and validation logic", Priority = TaskPriority.High, AssignedUserId = user.Id }
        );

        db.SaveChanges();
    }
}
