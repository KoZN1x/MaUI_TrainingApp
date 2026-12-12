using MauiTrainApp.Localization;
using MauiTrainApp.Services.Interfaces;

namespace MauiTrainApp.Tests.Presentation.Fakes;

public sealed class FixedAppSettings : IAppSettings
{
    public double WeightStep { get; set; } = 2.5;

    public AppLanguage Language { get; set; } = AppLanguage.System;
}
