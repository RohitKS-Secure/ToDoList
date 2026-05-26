using System.Windows;
using System.Windows.Input;

namespace ToDoList.Helpers;

/// <summary>
/// DragMove() throws InvalidOperationException when the mouse button is not pressed
/// or the window loses capture — a common cause of intermittent WPF crashes.
/// </summary>
public static class WindowDragHelper
{
    public static void TryDrag(this Window window)
    {
        if (window is null) return;

        try
        {
            if (Mouse.LeftButton == MouseButtonState.Pressed)
                window.DragMove();
        }
        catch (InvalidOperationException)
        {
            // Ignore: mouse was released or capture was lost before DragMove ran.
        }
    }
}
