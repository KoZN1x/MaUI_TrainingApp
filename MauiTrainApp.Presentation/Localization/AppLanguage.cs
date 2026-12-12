namespace MauiTrainApp.Localization;

public enum AppLanguage
{
    System = 0,
    Russian = 1,
    English = 2,
}

public static class AppLanguageParser
{
    public static AppLanguage Parse(string? stored)
    {
        return Enum.TryParse<AppLanguage>(stored, ignoreCase: false, out var language) && Enum.IsDefined(language)
            ? language
            : AppLanguage.System;
    }
}
