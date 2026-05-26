using System.IO;
using System.Windows;
using System.Windows.Threading;
using ToDoList.Services;

namespace ToDoList;

public partial class App : Application
{
    private static readonly string LogPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "ToDoList",
        "error.log");

    protected override void OnStartup(StartupEventArgs e)
    {
        DispatcherUnhandledException += OnDispatcherUnhandledException;
        AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
        TaskScheduler.UnobservedTaskException += (_, args) =>
        {
            LogException(args.Exception);
            args.SetObserved();
        };

        try
        {
            DatabaseService.Initialize();
            TaskService.EnsureTodayTasks();

            var settings = SettingsService.Load();
            if (settings.StartWithWindows != StartupService.IsEnabled())
                StartupService.SetEnabled(settings.StartWithWindows);
        }
        catch (Exception ex)
        {
            LogException(ex);
            MessageBox.Show(
                $"To Do List failed to start:\n{ex.Message}",
                "To Do List",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            Shutdown(1);
            return;
        }

        base.OnStartup(e);
    }

    private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        LogException(e.Exception);
        MessageBox.Show(
            $"Something went wrong:\n{e.Exception.Message}\n\nDetails were saved to:\n{LogPath}",
            "To Do List",
            MessageBoxButton.OK,
            MessageBoxImage.Warning);
        e.Handled = true;
    }

    private static void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        if (e.ExceptionObject is Exception ex)
            LogException(ex);
    }

    private static void LogException(Exception ex)
    {
        try
        {
            var dir = Path.GetDirectoryName(LogPath)!;
            Directory.CreateDirectory(dir);
            var entry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {ex}\r\n";
            File.AppendAllText(LogPath, entry);
        }
        catch
        {
            // Avoid secondary failures while logging.
        }
    }
}
