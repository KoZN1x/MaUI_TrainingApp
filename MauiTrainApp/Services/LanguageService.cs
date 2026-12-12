using MauiTrainApp.Localization;
using MauiTrainApp.Services.Interfaces;

namespace MauiTrainApp.Services;

internal sealed class LanguageService : ILanguageService
{
    public void Apply(AppLanguage language)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            AppCulture.Apply(AppCulture.Resolve(language, AppCulture.DeviceCulture));

            if (Microsoft.Maui.Controls.Application.Current?.Windows is [var window, ..])
            {
                // Window.Dispatcher always queues, so the shell is replaced after the tap handler returns.
                window.Dispatcher.Dispatch(() => window.Page = new AppShell());
            }
        });
    }
}
