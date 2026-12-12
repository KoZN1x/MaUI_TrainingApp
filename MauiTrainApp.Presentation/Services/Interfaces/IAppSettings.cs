using MauiTrainApp.Localization;

namespace MauiTrainApp.Services.Interfaces;

public interface IAppSettings
{
    double WeightStep { get; set; }

    AppLanguage Language { get; set; }
}
