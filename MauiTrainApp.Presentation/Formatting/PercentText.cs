using System.Globalization;
using MauiTrainApp.Localization;

namespace MauiTrainApp.Formatting;

public static class PercentText
{
    public static string ToText(double ratio)
    {
        var percent = Math.Round(ratio * 100);

        return percent switch
        {
            > 0 => "+" + Format(percent),
            < 0 => "−" + Format(Math.Abs(percent)),
            _ => Format(0)
        };
    }

    public static string Format(double percent) =>
        AppText.Get("PercentFormat", percent.ToString("0", CultureInfo.CurrentCulture));
}
