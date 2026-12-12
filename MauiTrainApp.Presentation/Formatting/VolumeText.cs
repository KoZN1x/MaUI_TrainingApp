using System.Globalization;
using MauiTrainApp.Localization;

namespace MauiTrainApp.Formatting;

public static class VolumeText
{
    private const double TonThreshold = 1000;

    public static string ToText(double volume)
    {
        return volume >= TonThreshold
            ? AppText.Get("UnitTonFormat", (volume / TonThreshold).ToString("0.0", CultureInfo.CurrentCulture))
            : AppText.Get("UnitKgFormat", Math.Round(volume).ToString("0", CultureInfo.CurrentCulture));
    }
}
