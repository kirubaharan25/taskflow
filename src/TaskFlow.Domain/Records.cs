namespace TaskFlow.Domain;

public record TaskItem
{
    public required int Id {get; init;}
    public required string Title {get; init;}
    public string? Description {get; init;}
    public TaskStatus Status {get; init;} = TaskStatus.NotStarted;
    public DateOnly? DueDate {get; init;}
    public DateTime CreatedAt {get; init;} = DateTime.UtcNow;
}
