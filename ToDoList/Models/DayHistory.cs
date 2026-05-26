using System.Globalization;

namespace ToDoList.Models;

public sealed class DayHistory
{
    public required string DateKey { get; init; }
    public required string DisplayDate { get; init; }
    public required string SummaryText { get; init; }
    public required string DayStatusText { get; init; }
    public int DoneCount { get; init; }
    public int SkippedCount { get; init; }
    public int PendingCount { get; init; }
    public int TotalCount { get; init; }
    public bool IsToday { get; init; }
    public bool IsDayComplete { get; init; }
    public IReadOnlyList<TaskItem> Tasks { get; init; } = Array.Empty<TaskItem>();

    public static DayHistory FromTasks(string dateKey, IReadOnlyList<TaskItem> tasks, string todayKey)
    {
        var done = tasks.Count(t => t.Status == TaskStatusKind.Done);
        var skipped = tasks.Count(t => t.Status == TaskStatusKind.Skipped);
        var pending = tasks.Count(t => t.Status == TaskStatusKind.Pending);
        var total = tasks.Count;
        var isComplete = total > 0 && pending == 0;
        var isToday = dateKey == todayKey;

        var date = DateTime.ParseExact(dateKey, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        var display = isToday
            ? $"Today — {date:dddd, MMMM d, yyyy}"
            : date.ToString("dddd, MMMM d, yyyy");

        var summary = total == 0
            ? "No tasks"
            : $"{done} done · {skipped} skipped · {pending} pending";

        var dayStatus = total == 0
            ? "No activity"
            : isComplete
                ? "Day complete"
                : $"{pending} still pending";

        return new DayHistory
        {
            DateKey = dateKey,
            DisplayDate = display,
            SummaryText = summary,
            DayStatusText = dayStatus,
            DoneCount = done,
            SkippedCount = skipped,
            PendingCount = pending,
            TotalCount = total,
            IsToday = isToday,
            IsDayComplete = isComplete,
            Tasks = tasks
        };
    }
}
