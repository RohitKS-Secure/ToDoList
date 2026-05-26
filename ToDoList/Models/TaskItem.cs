namespace ToDoList.Models;

public sealed class TaskItem
{
    public long Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public TaskStatusKind Status { get; set; }
    public bool IsFromTemplate { get; init; }
    public long? TemplateId { get; init; }
    public string Date { get; init; } = string.Empty;

    public string StatusLabel => Status switch
    {
        TaskStatusKind.Done => "Done",
        TaskStatusKind.Skipped => "Skipped",
        _ => "Pending"
    };

    public bool IsPending => Status == TaskStatusKind.Pending;
}
