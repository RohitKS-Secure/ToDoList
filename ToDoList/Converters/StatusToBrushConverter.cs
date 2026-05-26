using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using ToDoList.Models;

namespace ToDoList.Converters;

public sealed class StatusToBrushConverter : IValueConverter
{
    private static readonly SolidColorBrush PendingBrush = CreateFrozen(239, 68, 68);
    private static readonly SolidColorBrush DoneBrush = CreateFrozen(34, 197, 94);
    private static readonly SolidColorBrush SkippedBrush = CreateFrozen(234, 179, 8);
    private static readonly SolidColorBrush UnknownBrush = CreateFrozen(107, 114, 128);

    private static SolidColorBrush CreateFrozen(byte r, byte g, byte b)
    {
        var brush = new SolidColorBrush(Color.FromRgb(r, g, b));
        brush.Freeze();
        return brush;
    }

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not TaskStatusKind status)
            return UnknownBrush;

        return status switch
        {
            TaskStatusKind.Done => DoneBrush,
            TaskStatusKind.Skipped => SkippedBrush,
            TaskStatusKind.Pending => PendingBrush,
            _ => UnknownBrush
        };
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
