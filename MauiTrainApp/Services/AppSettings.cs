using MauiTrainApp.Localization;
using MauiTrainApp.Services.Interfaces;

namespace MauiTrainApp.Services;

internal sealed class AppSettings : IAppSettings
{
    private const string WeightStepKey = "weight_step";
    private const string LanguageKey = "app_language";
    private const double DefaultWeightStep = 2.5;

    public double WeightStep
    {
        get
        {
            var stored = Preferences.Default.Get(WeightStepKey, DefaultWeightStep);

            return stored > 0 ? stored : DefaultWeightStep;
        }
        set => Preferences.Default.Set(WeightStepKey, value);
    }

    public AppLanguage Language
    {
        get => AppLanguageParser.Parse(Preferences.Default.Get(LanguageKey, string.Empty));
        set => Preferences.Default.Set(LanguageKey, value.ToString());
    }
}
