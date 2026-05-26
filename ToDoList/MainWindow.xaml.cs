using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using ToDoList.Helpers;
using ToDoList.Models;
using ToDoList.Services;

namespace ToDoList;

public partial class MainWindow : Window
{
    private const double ExpandedWidth = 380;
    private const double ExpandedHeight = 520;
    private const double ExpandedMinWidth = 380;
    private const double ExpandedMinHeight = 200;
    private const double DotSize = 44;
    private const double DotDragThreshold = 4;

    private AppSettings _settings;
    private bool _isCollapsed;
    private bool _isApplyingSettings;
    private bool _isDotDragging;
    private Point _dotDragStartScreen;
    private Point _dotPressStart;

    public MainWindow()
    {
        InitializeComponent();
        _settings = SettingsService.Load();
        _isApplyingSettings = true;
        try
        {
            ApplySettings();
            RefreshTasks();
        }
        finally
        {
            _isApplyingSettings = false;
        }
    }

    private void ApplySettings()
    {
        Left = _settings.WindowLeft;
        Top = _settings.WindowTop;
        _isCollapsed = _settings.IsCollapsed;
        StartupCheckBox.IsChecked = _settings.StartWithWindows;

        if (_isCollapsed)
            ShowDotMode();
        else
            ShowExpandedMode();

        WindowPlacementHelper.ClampToWorkingArea(this);
    }

    private void RefreshTasks()
    {
        if (!IsLoaded) return;

        TaskService.EnsureTodayTasks();
        var tasks = TaskService.GetTodayTasks();

        var pending = tasks.Count(t => t.Status == TaskStatusKind.Pending);
        var done = tasks.Count(t => t.Status == TaskStatusKind.Done);
        var skipped = tasks.Count(t => t.Status == TaskStatusKind.Skipped);

        PendingCountText.Text = pending.ToString();

        if (!_isCollapsed)
        {
            TasksList.ItemsSource = tasks;
            StatsLabel.Text = $"Pending: {pending}  ·  Done: {done}  ·  Skipped: {skipped}";
            DateLabel.Text = DateTime.Now.ToString("dddd, MMMM d, yyyy");
            CloseHint.Visibility = pending > 0 ? Visibility.Visible : Visibility.Collapsed;
        }
    }

    private void ShowDotMode()
    {
        _isCollapsed = true;
        ExpandedView.Visibility = Visibility.Collapsed;
        DotView.Visibility = Visibility.Visible;

        MinWidth = DotSize;
        MinHeight = DotSize;
        MaxWidth = DotSize;
        MaxHeight = DotSize;
        Width = DotSize;
        Height = DotSize;
        ResizeMode = ResizeMode.NoResize;

        RootBorder.Background = System.Windows.Media.Brushes.Transparent;
        RootBorder.BorderThickness = new Thickness(0);
        RootBorder.CornerRadius = new CornerRadius(DotSize / 2);
        RootBorder.Padding = new Thickness(0);

        WindowPlacementHelper.ClampToWorkingArea(this);
    }

    private void ShowExpandedMode()
    {
        _isCollapsed = false;
        DotView.Visibility = Visibility.Collapsed;
        ExpandedView.Visibility = Visibility.Visible;

        ClearValue(MaxWidthProperty);
        ClearValue(MaxHeightProperty);
        MinWidth = ExpandedMinWidth;
        MinHeight = ExpandedMinHeight;
        Width = ExpandedWidth;
        Height = ExpandedHeight;
        ResizeMode = ResizeMode.CanResizeWithGrip;

        RootBorder.Background = (System.Windows.Media.Brush)FindResource("BgBrush");
        RootBorder.BorderBrush = (System.Windows.Media.Brush)FindResource("BorderBrush");
        RootBorder.BorderThickness = new Thickness(1);
        RootBorder.CornerRadius = new CornerRadius(12);
        RootBorder.Padding = new Thickness(0);

        RefreshTasks();
        WindowPlacementHelper.ClampToWorkingArea(this);
    }

    private void SaveSettings()
    {
        _settings.WindowLeft = Left;
        _settings.WindowTop = Top;
        _settings.IsCollapsed = _isCollapsed;
        _settings.StartWithWindows = StartupCheckBox.IsChecked == true;
        SettingsService.Save(_settings);
    }

    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (IsFromButton(e.OriginalSource as DependencyObject)) return;
        if (e.ClickCount == 1 && !_isCollapsed)
            this.TryDrag();
    }

    private static bool IsFromButton(DependencyObject? source)
    {
        while (source != null)
        {
            if (source is System.Windows.Controls.Primitives.ButtonBase)
                return true;
            source = VisualTreeHelper.GetParent(source);
        }
        return false;
    }

    private void Dot_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        _dotPressStart = e.GetPosition(DotView);
        _dotDragStartScreen = PointToScreen(_dotPressStart);
        _isDotDragging = true;
        DotView.CaptureMouse();
        e.Handled = true;
    }

    private void Dot_MouseMove(object sender, MouseEventArgs e)
    {
        if (!_isDotDragging || e.LeftButton != MouseButtonState.Pressed) return;

        var currentScreen = PointToScreen(e.GetPosition(DotView));
        var delta = currentScreen - _dotDragStartScreen;
        if (Math.Abs(delta.X) < 0.5 && Math.Abs(delta.Y) < 0.5) return;

        Left += delta.X;
        Top += delta.Y;
        _dotDragStartScreen = currentScreen;

        _settings.WindowLeft = Left;
        _settings.WindowTop = Top;
    }

    private void Dot_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (!_isDotDragging) return;

        _isDotDragging = false;
        DotView.ReleaseMouseCapture();

        var end = e.GetPosition(DotView);
        var moved = (end - _dotPressStart).Length >= DotDragThreshold;

        if (moved)
        {
            SaveSettings();
            return;
        }

        ShowExpandedMode();
        SaveSettings();
    }

    private void Retract_Click(object sender, RoutedEventArgs e)
    {
        ShowDotMode();
        RefreshTasks();
        SaveSettings();
    }

    private void AddTask_Click(object sender, RoutedEventArgs e) => AddTask();

    private void NewTaskBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) AddTask();
    }

    private void AddTask()
    {
        TaskService.AddAdHocTask(NewTaskBox.Text);
        NewTaskBox.Clear();
        RefreshTasks();
    }

    private void Done_Click(object sender, RoutedEventArgs e) => SetStatus(sender, TaskStatusKind.Done);
    private void Skip_Click(object sender, RoutedEventArgs e) => SetStatus(sender, TaskStatusKind.Skipped);
    private void Pending_Click(object sender, RoutedEventArgs e) => SetStatus(sender, TaskStatusKind.Pending);

    private void SetStatus(object sender, TaskStatusKind status)
    {
        if (sender is not System.Windows.Controls.Button btn || !TagIdHelper.TryGetId(btn.Tag, out var id))
            return;
        TaskService.SetTaskStatus(id, status);
        RefreshTasks();
    }

    private void DeleteTask_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not System.Windows.Controls.Button btn || !TagIdHelper.TryGetId(btn.Tag, out var id))
            return;
        TaskService.DeleteTask(id);
        RefreshTasks();
    }

    private void ViewHistory_Click(object sender, RoutedEventArgs e)
    {
        var win = new HistoryWindow { Owner = this };
        win.ShowDialog();
    }

    private void ManageDaily_Click(object sender, RoutedEventArgs e)
    {
        var win = new DailyTemplatesWindow { Owner = this };
        win.ShowDialog();
        TaskService.EnsureTodayTasks();
        RefreshTasks();
    }

    private void Startup_Changed(object sender, RoutedEventArgs e)
    {
        if (_isApplyingSettings) return;

        try
        {
            var enabled = StartupCheckBox.IsChecked == true;
            StartupService.SetEnabled(enabled);
            _settings.StartWithWindows = enabled;
            SettingsService.Save(_settings);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Could not update startup setting:\n{ex.Message}",
                "To Do List",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
    }

    protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
    {
        if (TaskService.HasPendingTasks())
        {
            e.Cancel = true;
            if (_isCollapsed)
            {
                ShowExpandedMode();
                SaveSettings();
            }
            MessageBox.Show(
                "You still have pending tasks.\nMark each task as Done or Skipped before closing.",
                "To Do List",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
            return;
        }

        SaveSettings();
        base.OnClosing(e);
    }

    protected override void OnLocationChanged(EventArgs e)
    {
        base.OnLocationChanged(e);
        if (!IsLoaded || _isApplyingSettings) return;

        _settings.WindowLeft = Left;
        _settings.WindowTop = Top;
    }
}
