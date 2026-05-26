using System.Windows;

namespace ToDoList.Helpers;

public static class WindowPlacementHelper
{
    public static void ClampToWorkingArea(Window window)
    {
        var area = SystemParameters.WorkArea;
        var width = double.IsNaN(window.Width) || window.Width <= 0 ? window.MinWidth : window.Width;
        var height = double.IsNaN(window.Height) || window.Height <= 0 ? window.MinHeight : window.Height;

        if (double.IsNaN(window.Left) || double.IsInfinity(window.Left))
            window.Left = area.Left + 50;
        if (double.IsNaN(window.Top) || double.IsInfinity(window.Top))
            window.Top = area.Top + 50;

        if (window.Left + width > area.Right)
            window.Left = Math.Max(area.Left, area.Right - width);
        if (window.Top + height > area.Bottom)
            window.Top = Math.Max(area.Top, area.Bottom - height);
        if (window.Left < area.Left)
            window.Left = area.Left;
        if (window.Top < area.Top)
            window.Top = area.Top;
    }
}
