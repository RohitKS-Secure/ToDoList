using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ToDoList.Helpers;
using ToDoList.Services;

namespace ToDoList;

public partial class DailyTemplatesWindow : Window
{
    private bool _isRefreshingList;

    public DailyTemplatesWindow()
    {
        InitializeComponent();
        RefreshList();
    }

    private void RefreshList()
    {
        _isRefreshingList = true;
        try
        {
            TemplatesList.ItemsSource = TaskService.GetDailyTemplates();
        }
        finally
        {
            _isRefreshingList = false;
        }
    }

    private void AddTemplate_Click(object sender, RoutedEventArgs e) => AddTemplate();

    private void NewTemplateBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) AddTemplate();
    }

    private void AddTemplate()
    {
        var title = NewTemplateBox.Text;
        if (string.IsNullOrWhiteSpace(title)) return;

        TaskService.AddDailyTemplate(title);
        NewTemplateBox.Clear();
        RefreshList();
    }

    private void DeleteTemplate_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button btn || !TagIdHelper.TryGetId(btn.Tag, out var id))
            return;

        TaskService.DeleteDailyTemplate(id);
        RefreshList();
    }

    private void TemplateEnabled_Changed(object sender, RoutedEventArgs e)
    {
        if (_isRefreshingList) return;
        if (sender is not CheckBox cb || !TagIdHelper.TryGetId(cb.Tag, out var id))
            return;

        TaskService.ToggleDailyTemplate(id, cb.IsChecked == true);
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}
