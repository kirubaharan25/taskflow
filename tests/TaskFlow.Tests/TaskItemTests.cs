using TaskFlow.Domain;
using TaskStatus = TaskFlow.Domain.TaskStatus;

namespace TaskFlow.Tests;

public class TaskItemTests
{
    // Fixed DateTime
    private static readonly DateTime Created = new(2026, 11, 29, 10, 0, 0, DateTimeKind.Utc);

    private static TaskItem NewTask() => new()
    {
        Id = 1,
        Title = "Write Tests",
        CreatedAt = Created
    };

    [Fact]
    // Check if the values are equal
    public void SameValueTest()
    {
        var a = NewTask();
        var b = NewTask();

        // Check if record values are the same
        Assert.Equal(a ,b);
        // Check if they are the same objects
        Assert.NotSame(a, b);
    }

    [Fact]
    // Record not identical after changing a value
    public void NotEqual()
    {
        var original = NewTask();
        var renamed = original with {Title = "Something else"};
        
        Assert.NotEqual(original, renamed);
    }
}