using MauiTrainApp.Localization;
using MauiTrainApp.Services.Interfaces;
using MauiTrainApp.Startup;

namespace MauiTrainApp;

public partial class App : Microsoft.Maui.Controls.Application
{
    private readonly AppStartup _startup;

    public App(AppStartup startup, IAppSettings settings)
    {
        _startup = startup;

        AppCulture.Apply(AppCulture.Resolve(settings.Language, AppCulture.DeviceCulture));

        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }

    protected override void OnStart()
    {
        base.OnStart();

        _ = _startup.EnsureReadyAsync();
    }
}
