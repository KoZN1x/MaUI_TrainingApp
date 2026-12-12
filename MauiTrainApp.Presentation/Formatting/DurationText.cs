using MauiTrainApp.Localization;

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
            return minutes > 0
                ? AppText.Get("DurationHoursMinutesFormat", hours, minutes)
                : AppText.Get("DurationHoursFormat", hours);
        }

        return minutes > 0
            ? AppText.Get("DurationMinutesFormat", minutes)
            : AppText.Get("DurationSecondsFormat", value.Seconds);
    }
}
