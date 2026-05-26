using Microsoft.Data.Sqlite;
using ToDoList.Models;

namespace ToDoList.Services;

public static class TaskService
{
    public static string Today => DateTime.Now.ToString("yyyy-MM-dd");

    public static void EnsureTodayTasks()
    {
        var templates = GetDailyTemplates(enabledOnly: true);
        using var conn = DatabaseService.OpenConnection();

        foreach (var template in templates)
        {
            using var check = conn.CreateCommand();
            check.CommandText = """
                SELECT COUNT(*) FROM tasks
                WHERE date = $date AND template_id = $tid
                """;
            check.Parameters.AddWithValue("$date", Today);
            check.Parameters.AddWithValue("$tid", template.Id);
            var exists = (long)(check.ExecuteScalar() ?? 0) > 0;
            if (exists) continue;

            using var insert = conn.CreateCommand();
            insert.CommandText = """
                INSERT INTO tasks (date, title, status, is_from_template, template_id, sort_order)
                VALUES ($date, $title, 0, 1, $tid, $order)
                """;
            insert.Parameters.AddWithValue("$date", Today);
            insert.Parameters.AddWithValue("$title", template.Title);
            insert.Parameters.AddWithValue("$tid", template.Id);
            insert.Parameters.AddWithValue("$order", template.SortOrder);
            insert.ExecuteNonQuery();
        }
    }

    public static List<TaskItem> GetTodayTasks()
    {
        using var conn = DatabaseService.OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            SELECT id, title, status, is_from_template, template_id, date
            FROM tasks
            WHERE date = $date
            ORDER BY sort_order, id
            """;
        cmd.Parameters.AddWithValue("$date", Today);
        return ReadTasks(cmd);
    }

    public static bool HasPendingTasks()
    {
        using var conn = DatabaseService.OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            SELECT COUNT(*) FROM tasks
            WHERE date = $date AND status = 0
            """;
        cmd.Parameters.AddWithValue("$date", Today);
        return (long)(cmd.ExecuteScalar() ?? 0) > 0;
    }

    public static void AddAdHocTask(string title)
    {
        if (string.IsNullOrWhiteSpace(title)) return;

        using var conn = DatabaseService.OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            INSERT INTO tasks (date, title, status, is_from_template, template_id, sort_order)
            VALUES ($date, $title, 0, 0, NULL, (SELECT COALESCE(MAX(sort_order), 0) + 1 FROM tasks WHERE date = $date))
            """;
        cmd.Parameters.AddWithValue("$date", Today);
        cmd.Parameters.AddWithValue("$title", title.Trim());
        cmd.ExecuteNonQuery();
    }

    public static void SetTaskStatus(long id, TaskStatusKind status)
    {
        using var conn = DatabaseService.OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE tasks SET status = $status WHERE id = $id";
        cmd.Parameters.AddWithValue("$status", (int)status);
        cmd.Parameters.AddWithValue("$id", id);
        cmd.ExecuteNonQuery();
    }

    public static void DeleteTask(long id)
    {
        using var conn = DatabaseService.OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM tasks WHERE id = $id";
        cmd.Parameters.AddWithValue("$id", id);
        cmd.ExecuteNonQuery();
    }

    public static List<DailyTemplate> GetDailyTemplates(bool enabledOnly = false)
    {
        using var conn = DatabaseService.OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = enabledOnly
            ? "SELECT id, title, sort_order, is_enabled FROM daily_templates WHERE is_enabled = 1 ORDER BY sort_order, id"
            : "SELECT id, title, sort_order, is_enabled FROM daily_templates ORDER BY sort_order, id";

        var list = new List<DailyTemplate>();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new DailyTemplate
            {
                Id = reader.GetInt64(0),
                Title = reader.GetString(1),
                SortOrder = reader.GetInt32(2),
                IsEnabled = reader.GetInt32(3) == 1
            });
        }
        return list;
    }

    public static void AddDailyTemplate(string title)
    {
        if (string.IsNullOrWhiteSpace(title)) return;

        using var conn = DatabaseService.OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            INSERT INTO daily_templates (title, sort_order, is_enabled)
            VALUES ($title, (SELECT COALESCE(MAX(sort_order), 0) + 1 FROM daily_templates), 1)
            """;
        cmd.Parameters.AddWithValue("$title", title.Trim());
        cmd.ExecuteNonQuery();
    }

    public static void DeleteDailyTemplate(long id)
    {
        using var conn = DatabaseService.OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM daily_templates WHERE id = $id";
        cmd.Parameters.AddWithValue("$id", id);
        cmd.ExecuteNonQuery();
    }

    public static void ToggleDailyTemplate(long id, bool enabled)
    {
        using var conn = DatabaseService.OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE daily_templates SET is_enabled = $enabled WHERE id = $id";
        cmd.Parameters.AddWithValue("$enabled", enabled ? 1 : 0);
        cmd.Parameters.AddWithValue("$id", id);
        cmd.ExecuteNonQuery();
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
