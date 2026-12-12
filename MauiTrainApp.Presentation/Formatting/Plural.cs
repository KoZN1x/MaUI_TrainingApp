using System.Globalization;
using MauiTrainApp.Localization;

namespace MauiTrainApp.Formatting;

public static class Plural
{
    public static string Exercises(int count) => Format(count, "PluralExercise");

    public static string WorkingSets(int count) => Format(count, "PluralWorkingSet");

    public static string Workouts(int count) => Format(count, "PluralWorkout");

    private static string Format(int count, string keyPrefix) =>
        $"{count} {AppText.Get(keyPrefix + FormOf(count))}";

    private static string FormOf(int count)
    {
        var isRussian = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ru";

        if (!isRussian)
        {
            return count == 1 ? "One" : "Many";
        }

        var tail = Math.Abs(count) % 100;

        if (tail is >= 11 and <= 14)
        {
            return "Many";
        }

        return (tail % 10) switch
        {
            1 => "One",
            2 or 3 or 4 => "Few",
            _ => "Many"
        };
    }
}
