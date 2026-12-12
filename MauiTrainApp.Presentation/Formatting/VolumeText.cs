using System.Globalization;

namespace MauiTrainApp.Formatting;

public static class VolumeText
{
    private const double TonThreshold = 1000;

    public static string ToText(double volume)
    {
        return volume >= TonThreshold
            ? $"{(volume / TonThreshold).ToString("0.0", CultureInfo.CurrentCulture)} т"
            : $"{Math.Round(volume).ToString("0", CultureInfo.CurrentCulture)} кг";
    }
}
