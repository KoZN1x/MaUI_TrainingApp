using MauiTrainApp.Localization;

namespace MauiTrainApp.Formatting;

public static class WorkoutDayText
{
    public static string ToText(DateOnly day) =>
        AppText.Get("DayMonthFormat", day.Day, AppText.GetList("MonthsGenitive")[day.Month - 1]);

    public static string ToShortText(DateOnly day) =>
        AppText.Get("DayMonthFormat", day.Day, AppText.GetList("MonthsGenitive")[day.Month - 1][..3]);

    public static string ToWeekday(DateOnly day) => AppText.GetList("WeekdaysShortLower")[(int)day.DayOfWeek];

    public static string ToMonthText(DateOnly day) =>
        $"{AppText.GetList("MonthsNominative")[day.Month - 1]} {day.Year}";
}
