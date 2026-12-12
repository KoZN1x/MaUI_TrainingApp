using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.Input;
using MauiTrainApp.Localization;
using MauiTrainApp.Services.Interfaces;
using MauiTrainApp.ViewModels.Base;
using MauiTrainApp.ViewModels.Items;

namespace MauiTrainApp.ViewModels;

public sealed partial class SettingsViewModel : ViewModelBase
{
    private readonly IAppSettings _settings;
    private readonly ILanguageService _languages;

    public SettingsViewModel(
        ViewModelServices services,
        IAppSettings settings,
        ILanguageService languages)
        : base(services)
    {
        _settings = settings;
        _languages = languages;

        Languages =
        [
            new LanguageOptionViewModel(AppLanguage.System, AppText.Get("SettingsLanguageSystem")),
            new LanguageOptionViewModel(AppLanguage.Russian, AppText.LanguageNameRussian),
            new LanguageOptionViewModel(AppLanguage.English, AppText.LanguageNameEnglish)
        ];

        MarkSelected(settings.Language);
    }

    public ObservableCollection<LanguageOptionViewModel> Languages { get; }

    public override Task AppearingAsync(CancellationToken cancellationToken = default)
    {
        MarkSelected(_settings.Language);

        return Task.CompletedTask;
    }

    [RelayCommand]
    private void SelectLanguage(LanguageOptionViewModel option)
    {
        if (option.Language == _settings.Language)
        {
            return;
        }

        _settings.Language = option.Language;

        var target = AppCulture.Resolve(option.Language, AppCulture.DeviceCulture);

        if (target.Name != CultureInfo.CurrentUICulture.Name)
        {
            _languages.Apply(option.Language);
        }

        MarkSelected(option.Language);
    }

    private void MarkSelected(AppLanguage language)
    {
        foreach (var item in Languages)
        {
            item.IsSelected = item.Language == language;
        }
    }
}
