using MauiTrainApp.Application.DI;
using MauiTrainApp.Controls;
using MauiTrainApp.Core.ExceptionHandler;
using MauiTrainApp.Core.Logging;
using MauiTrainApp.DI;
using MauiTrainApp.Infrastructure.DI;
using MauiTrainApp.Localization;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.Handlers;

namespace MauiTrainApp;

public static class MauiProgram
{
    private const string DatabaseFileName = "mauitrain.db";

    public static MauiApp CreateMauiApp()
    {
        // The stored language is applied by App; remember the device culture before it is overridden.
        AppCulture.CaptureDevice();

        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services
            .AddInfrastructure(Path.Combine(FileSystem.AppDataDirectory, DatabaseFileName))
            .AddApplication()
            .AddClient();

#if ANDROID
        builder.ConfigureMauiHandlers(handlers => handlers.AddHandler<CardList, MauiTrainApp.Handlers.CardListHandler>());

        EntryHandler.Mapper.AppendToMapping(nameof(NumericEntry), (handler, view) =>
        {
            if (view is NumericEntry)
            {
                handler.PlatformView.KeyListener = DecimalNumberKeyListener.Instance;
            }
        });
#endif

        builder.Logging.AddFile(Path.Combine(FileSystem.AppDataDirectory, "logs", "app.log"));

#if DEBUG
        builder.Logging.AddDebug();
#endif

        var app = builder.Build();

        app.Services.UseGlobalExceptionHandling();

        return app;
    }
}
