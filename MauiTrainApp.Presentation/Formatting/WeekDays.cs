using MauiTrainApp.Domain.ValueObjects;
using MauiTrainApp.Localization;

namespace MauiTrainApp.Formatting;

public static class WeekDays
{
    public static readonly IReadOnlyList<DayOfWeek> Ordered =
    [
        DayOfWeek.Monday,
        DayOfWeek.Tuesday,
        DayOfWeek.Wednesday,
        DayOfWeek.Thursday,
        DayOfWeek.Friday,
        DayOfWeek.Saturday,
        DayOfWeek.Sunday
    ];

    public static string ToShort(DayOfWeek day) => AppText.GetList("WeekdaysShort")[(int)day];

    public static string ToAccusative(DayOfWeek day) => AppText.GetList("WeekdaysAccusative")[(int)day];

    public static string Describe(WeekSchedule schedule)
    {
        return schedule.IsEmpty
            ? AppText.Get("ScheduleNone")
            : string.Join(" · ", schedule.Days.Select(ToShort));
    }
}
