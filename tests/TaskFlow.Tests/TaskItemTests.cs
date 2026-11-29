using TaskFlow.Domain;
using TaskStatus = TaskFlow.Domain.TaskStatus;

namespace TaskFlow.Tests;

public class TaskItemTests
{
    // Fixed DateTime
    private static readonly DateTime Created = DateTime.UtcNow;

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

    [Theory]
    [InlineData(TaskStatus.NotStarted, "Not Started")]
    [InlineData(TaskStatus.InProgress, "In Progress")]
    [InlineData(TaskStatus.Complete, "Done")]
    public void ToLabelMappingTest(TaskStatus status, string expected)
    {
        Assert.Equal(expected, status.ToLabel());
    }

    private static readonly DateOnly Today = DateOnly.FromDateTime(DateTime.Today);

    [Fact]
    public void TaskOverdueAndNotComplete()
    {
        var task = NewTask() with { DueDate = Today.AddDays(-1) };
        Assert.True(task.IsOverdue(Today));
    }

    [Fact]
    public void TaskCompleteNotOverdue()
    {
        var task = NewTask() with { DueDate = Today.AddDays(-1), Status = TaskStatus.Complete};
        Assert.False(task.IsOverdue(Today));
    }

    [Fact]
    public void NotOverdueWithNoDueDate()
    {
        Assert.False(NewTask().IsOverdue(Today));
    }

    [Fact]
    public void NotOverdueWithTodaysDueDate()
    {
        Assert.False((NewTask() with {DueDate = Today}).IsOverdue(Today));
    }

}