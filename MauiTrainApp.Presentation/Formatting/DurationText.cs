namespace MauiTrainApp.Formatting;

public static class DurationText
{
    public const string Empty = "—";

    public static string ToText(TimeSpan? duration)
    {
        if (duration is not { } value || value <= TimeSpan.Zero)
        {
            return Empty;
        }

        var hours = (int)value.TotalHours;
        var minutes = value.Minutes;

        if (hours > 0)
        {
            return minutes > 0 ? $"{hours} ч {minutes} мин" : $"{hours} ч";
        }

        return minutes > 0 ? $"{minutes} мин" : $"{value.Seconds} с";
    }
}
