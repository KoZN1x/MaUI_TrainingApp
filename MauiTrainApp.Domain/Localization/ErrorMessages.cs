using System.Globalization;
using System.Resources;

namespace MauiTrainApp.Domain.Localization;

public static class ErrorMessages
{
    private static readonly ResourceManager Resources =
        new("MauiTrainApp.Domain.Resources.ErrorMessages", typeof(ErrorMessages).Assembly);

    public static string Format(string code, IReadOnlyList<object?> arguments, CultureInfo culture)
    {
        var template = Resources.GetString(code, culture);

        return template is null
            ? code
            : string.Format(culture, template, arguments.ToArray());
    }
}
