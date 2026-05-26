using System.Text.Json;

namespace ToDoList.Services;

public sealed class AppSettings
{
    public double WindowLeft { get; set; } = 100;
    public double WindowTop { get; set; } = 100;
    public bool IsCollapsed { get; set; }
    public bool StartWithWindows { get; set; }
}

public static class SettingsService
{
    private static readonly string SettingsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "ToDoList",
        "settings.json");

    public static AppSettings Load()
    {
        try
        {
            if (!File.Exists(SettingsPath)) return new AppSettings();
            var json = File.ReadAllText(SettingsPath);
            var settings = JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
            Sanitize(settings);
            return settings;
        }
        catch
        {
            return new AppSettings();
        }
    }

    private static void Sanitize(AppSettings settings)
    {
        if (double.IsNaN(settings.WindowLeft) || double.IsInfinity(settings.WindowLeft))
            settings.WindowLeft = 100;
        if (double.IsNaN(settings.WindowTop) || double.IsInfinity(settings.WindowTop))
            settings.WindowTop = 100;
    }

    public static void Save(AppSettings settings)
    {
        var dir = Path.GetDirectoryName(SettingsPath)!;
        Directory.CreateDirectory(dir);
        var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(SettingsPath, json);
    }
}
