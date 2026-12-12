using System.Globalization;

namespace MauiTrainApp.Formatting;

public static class PercentText
{
    public static string ToText(double ratio)
    {
        var percent = Math.Round(ratio * 100);

        return percent switch
        {
            > 0 => $"+{percent.ToString("0", CultureInfo.CurrentCulture)} %",
            < 0 => $"−{Math.Abs(percent).ToString("0", CultureInfo.CurrentCulture)} %",
            _ => "0 %"
        };
    }
}
