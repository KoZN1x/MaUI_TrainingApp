using System.Globalization;
using MauiTrainApp.Localization;

namespace MauiTrainApp.Tests.Presentation;

public class AppCultureTests
{
    [Theory]
    [InlineData(AppLanguage.System, "ru-RU", "ru-RU")]
    [InlineData(AppLanguage.System, "ru-UA", "ru-RU")]
    [InlineData(AppLanguage.System, "en-GB", "en-US")]
    [InlineData(AppLanguage.System, "uk-UA", "en-US")]
    [InlineData(AppLanguage.Russian, "en-US", "ru-RU")]
    [InlineData(AppLanguage.English, "ru-RU", "en-US")]
    public void Resolve_PicksCultureByLanguageAndDevice(AppLanguage language, string device, string expected)
    {
        var result = AppCulture.Resolve(language, CultureInfo.GetCultureInfo(device));

        Assert.Equal(expected, result.Name);
    }

    [Theory]
    [InlineData("English", AppLanguage.English)]
    [InlineData("Russian", AppLanguage.Russian)]
    [InlineData("System", AppLanguage.System)]
    [InlineData("garbage", AppLanguage.System)]
    [InlineData("", AppLanguage.System)]
    [InlineData(null, AppLanguage.System)]
    public void Parse_FallsBackToSystemForUnknownValues(string? stored, AppLanguage expected)
    {
        Assert.Equal(expected, AppLanguageParser.Parse(stored));
    }
}
