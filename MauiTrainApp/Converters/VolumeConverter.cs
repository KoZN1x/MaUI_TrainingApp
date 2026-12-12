using System.Globalization;
using MauiTrainApp.Formatting;

namespace MauiTrainApp.Converters;

public sealed class VolumeConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is double volume ? VolumeText.ToText(volume) : VolumeText.ToText(0);
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
