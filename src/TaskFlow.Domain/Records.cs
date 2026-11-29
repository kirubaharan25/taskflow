namespace TaskFlow.Domain;

public record TaskItem
    {
        public required int Id {get; init;}
        public required string Title {get; init;}
        public string? Description {get; init;}
        public TaskStatus Status {get; init;} = TaskStatus.NotStarted;
        public DateOnly? DueDate {get; init;}
        public DateTime CreatedAt {get; init;} = DateTime.UtcNow;

        // Check if the task is overdue by
        // if the status matches anything except for complete
        // if due date is not null and then assign the value to due
        // finally check the due date is not before today
        public bool IsOverdue(DateOnly today) =>
            this is { Status: not TaskStatus.Complete, DueDate: { } due } && due < today;
    }

    
