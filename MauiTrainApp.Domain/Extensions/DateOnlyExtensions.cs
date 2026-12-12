namespace MauiTrainApp.Domain.Extensions;

public static class DateOnlyExtensions
{
    public static DateOnly StartOfWeek(this DateOnly date)
    {
        var shift = ((int)date.DayOfWeek + 6) % 7;

        return date.AddDays(-shift);
    }
}
