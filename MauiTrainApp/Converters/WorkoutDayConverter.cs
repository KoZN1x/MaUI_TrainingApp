using System.Globalization;
using MauiTrainApp.Formatting;

namespace MauiTrainApp.Converters;

public sealed class WorkoutDayConverter : IValueConverter
{
    public const string ShortFormat = "short";
    public const string WeekdayFormat = "weekday";
    public const string MonthFormat = "month";

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not DateOnly day)
        {
            return string.Empty;
        }

        return (parameter as string) switch
        {
            ShortFormat => WorkoutDayText.ToShortText(day),
            WeekdayFormat => WorkoutDayText.ToWeekday(day),
            MonthFormat => WorkoutDayText.ToMonthText(day),
            _ => WorkoutDayText.ToText(day)
        };
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
