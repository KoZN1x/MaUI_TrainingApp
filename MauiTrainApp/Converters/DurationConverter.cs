using System.Globalization;
using MauiTrainApp.Formatting;

namespace MauiTrainApp.Converters;

public sealed class DurationConverter : IValueConverter
{
    private const string Empty = DurationText.Empty;

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value switch
        {
            TimeSpan duration => DurationText.ToText(duration),
            null => Empty,
            _ => Empty
        };
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
