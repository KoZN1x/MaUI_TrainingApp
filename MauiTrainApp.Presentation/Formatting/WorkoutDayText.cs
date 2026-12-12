namespace MauiTrainApp.Formatting;

public static class WorkoutDayText
{
    private static readonly string[] Months =
    [
        "января", "февраля", "марта", "апреля", "мая", "июня",
        "июля", "августа", "сентября", "октября", "ноября", "декабря"
    ];

    private static readonly string[] NominativeMonths =
    [
        "Январь", "Февраль", "Март", "Апрель", "Май", "Июнь",
        "Июль", "Август", "Сентябрь", "Октябрь", "Ноябрь", "Декабрь"
    ];

    private static readonly string[] Weekdays = ["вс", "пн", "вт", "ср", "чт", "пт", "сб"];

    public static string ToText(DateOnly day) => $"{day.Day} {Months[day.Month - 1]}";

    public static string ToShortText(DateOnly day) => $"{day.Day} {Months[day.Month - 1][..3]}";

    public static string ToWeekday(DateOnly day) => Weekdays[(int)day.DayOfWeek];

    public static string ToMonthText(DateOnly day) => $"{NominativeMonths[day.Month - 1]} {day.Year}";
}
