using MauiTrainApp.Localization;
using MauiTrainApp.Services.Interfaces;

namespace MauiTrainApp.Tests.Presentation.Fakes;

public sealed class RecordingLanguageService : ILanguageService
{
    public List<AppLanguage> Applied { get; } = [];

    public void Apply(AppLanguage language) => Applied.Add(language);
}
