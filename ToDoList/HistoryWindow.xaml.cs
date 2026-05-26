using System.Windows;
using ToDoList.Services;

namespace ToDoList;

public partial class HistoryWindow : Window
{
    public HistoryWindow()
    {
        InitializeComponent();
        LoadHistory();
    }

    private void LoadHistory()
    {
        var history = HistoryService.GetDayHistory();
        var hasItems = history.Count > 0;

        HistoryList.ItemsSource = history;
        HistoryScroll.Visibility = hasItems ? Visibility.Visible : Visibility.Collapsed;
        EmptyLabel.Visibility = hasItems ? Visibility.Collapsed : Visibility.Visible;
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}
