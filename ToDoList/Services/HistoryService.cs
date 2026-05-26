using Microsoft.Data.Sqlite;
using ToDoList.Models;

namespace ToDoList.Services;

public static class HistoryService
{
    public static IReadOnlyList<DayHistory> GetDayHistory()
    {
        using var conn = DatabaseService.OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            SELECT id, title, status, is_from_template, template_id, date
            FROM tasks
            ORDER BY date DESC, sort_order, id
            """;

        var allTasks = ReadTasks(cmd);
        var today = TaskService.Today;

        return allTasks
            .GroupBy(t => t.Date)
            .Select(g => DayHistory.FromTasks(g.Key, g.ToList(), today))
            .ToList();
    }

    private static List<TaskItem> ReadTasks(SqliteCommand cmd)
    {
        var list = new List<TaskItem>();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new TaskItem
            {
                Id = reader.GetInt64(0),
                Title = reader.GetString(1),
                Status = (TaskStatusKind)reader.GetInt32(2),
                IsFromTemplate = reader.GetInt32(3) == 1,
                TemplateId = reader.IsDBNull(4) ? null : reader.GetInt64(4),
                Date = reader.GetString(5)
            });
        }
        return list;
    }
}
