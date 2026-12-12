using System.Globalization;
using MauiTrainApp.Formatting;

namespace MauiTrainApp.Converters;

public sealed class PercentConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is double ratio ? PercentText.ToText(ratio) : "0 %";
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
