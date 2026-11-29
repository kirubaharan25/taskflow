namespace TaskFlow.Domain;

public static class TaskStatusExtension
{
    public static string ToLabel(this TaskStatus status) => status switch
    {
        TaskStatus.NotStarted => "Not Started",
        TaskStatus.InProgress => "In Progress",
        TaskStatus.Complete => "Done",
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, "Unknown Status")
    };
}