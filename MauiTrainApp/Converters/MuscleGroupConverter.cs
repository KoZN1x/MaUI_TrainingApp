using System.Globalization;
using MauiTrainApp.Domain.Enums;
using MauiTrainApp.Formatting;

namespace MauiTrainApp.Converters;

public sealed class MuscleGroupConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is MuscleGroup muscleGroup ? MuscleGroupText.ToName(muscleGroup) : MuscleGroupText.Unknown;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
