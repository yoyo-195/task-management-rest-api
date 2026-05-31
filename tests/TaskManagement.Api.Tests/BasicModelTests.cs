using TaskManagement.Api.Models;
using Xunit;

namespace TaskManagement.Api.Tests;

public class BasicModelTests
{
    [Fact]
    public void NewTask_DefaultStatus_ShouldBeTodo()
    {
        var task = new TaskItem { Title = "Test task" };
        Assert.Equal(TaskStatusType.Todo, task.Status);
    }

    [Fact]
    public void NewUser_DefaultRole_ShouldBeUser()
    {
        var user = new AppUser { FullName = "Demo", Email = "demo@example.com" };
        Assert.Equal("User", user.Role);
    }
}
