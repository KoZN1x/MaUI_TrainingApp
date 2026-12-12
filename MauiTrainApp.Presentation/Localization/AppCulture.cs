using System.Globalization;

namespace MauiTrainApp.Localization;

public static class AppCulture
{
    private static readonly CultureInfo Russian = CultureInfo.GetCultureInfo("ru-RU");
    private static readonly CultureInfo English = CultureInfo.GetCultureInfo("en-US");

    public static CultureInfo DeviceCulture { get; private set; } = CultureInfo.CurrentUICulture;

    public static void CaptureDevice()
    {
        DeviceCulture = CultureInfo.CurrentUICulture;
    }

    public static CultureInfo Resolve(AppLanguage language, CultureInfo deviceCulture)
    {
        ArgumentNullException.ThrowIfNull(deviceCulture);

        return language switch
        {
            AppLanguage.Russian => Russian,
            AppLanguage.English => English,
            _ => deviceCulture.TwoLetterISOLanguageName == "ru" ? Russian : English,
        };
    }

    public static void Apply(CultureInfo uiCulture)
    {
        ArgumentNullException.ThrowIfNull(uiCulture);

        CultureInfo.DefaultThreadCurrentUICulture = uiCulture;
        CultureInfo.CurrentUICulture = uiCulture;
    }
}
