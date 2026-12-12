using System.Globalization;

namespace MauiTrainApp.Localization;

public static class AppCulture
{
    public static void Apply(CultureInfo uiCulture)
    {
        ArgumentNullException.ThrowIfNull(uiCulture);

        CultureInfo.DefaultThreadCurrentUICulture = uiCulture;
        CultureInfo.CurrentUICulture = uiCulture;
    }
}
