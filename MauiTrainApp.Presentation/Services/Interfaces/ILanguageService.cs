using MauiTrainApp.Localization;

namespace MauiTrainApp.Services.Interfaces;

public interface ILanguageService
{
    void Apply(AppLanguage language);
}
