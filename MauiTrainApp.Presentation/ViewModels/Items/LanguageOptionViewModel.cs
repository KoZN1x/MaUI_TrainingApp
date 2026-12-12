using CommunityToolkit.Mvvm.ComponentModel;
using MauiTrainApp.Localization;

namespace MauiTrainApp.ViewModels.Items;

public sealed partial class LanguageOptionViewModel : ObservableObject
{
    [ObservableProperty]
    private bool _isSelected;

    public LanguageOptionViewModel(AppLanguage language, string title)
    {
        Language = language;
        Title = title;
    }

    public AppLanguage Language { get; }

    public string Title { get; }

}
