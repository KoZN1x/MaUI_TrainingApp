using System.Globalization;

namespace MauiTrainApp.Tests.Common;

internal sealed class UiCulture : IDisposable
{
    private readonly CultureInfo _previous = CultureInfo.CurrentUICulture;

    private UiCulture(string name)
    {
        CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(name);
    }

    public static IDisposable Use(string name) => new UiCulture(name);

    public void Dispose()
    {
        CultureInfo.CurrentUICulture = _previous;
    }
}
