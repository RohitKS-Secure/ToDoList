namespace ToDoList.Models;

public sealed class DailyTemplate
{
    public long Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public int SortOrder { get; init; }
    public bool IsEnabled { get; init; }
}
