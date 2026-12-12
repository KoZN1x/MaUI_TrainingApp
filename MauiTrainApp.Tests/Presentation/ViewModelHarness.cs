using MauiTrainApp.Application.CQRS.Commands.StartWorkoutFromPlan;
using MauiTrainApp.Application.CQRS.Queries.GetTrainingPlanOverviews;
using MauiTrainApp.Application.DI;
using MauiTrainApp.Core.CQRS.Interfaces;
using MauiTrainApp.ExceptionHandler.Interfaces;
using MauiTrainApp.Infrastructure.DI;
using MauiTrainApp.Navigation.Interfaces;
using MauiTrainApp.Services;
using MauiTrainApp.Services.Interfaces;
using MauiTrainApp.Startup;
using MauiTrainApp.Tests.Presentation.Fakes;
using MauiTrainApp.ViewModels;
using MauiTrainApp.ViewModels.Base;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;

namespace MauiTrainApp.Tests.Presentation;

public sealed class ViewModelHarness : IAsyncDisposable
{
    private readonly string _databasePath;
    private readonly ServiceProvider _provider;

    private ViewModelHarness(string databasePath, ServiceProvider provider)
    {
        _databasePath = databasePath;
        _provider = provider;
    }

    public RecordingNavigator Navigator { get; init; } = null!;

    public ScriptedDialogService Dialogs { get; init; } = null!;

    public ManualWorkoutClock Clock { get; init; } = null!;

    public RecordingExceptionPresenter Errors { get; init; } = null!;

    public FixedAppSettings Settings { get; init; } = null!;

    public RecordingLanguageService Languages { get; init; } = null!;

    public static async Task<ViewModelHarness> CreateAsync()
    {
        var databasePath = Path.Combine(Path.GetTempPath(), $"mauitrain-{Guid.NewGuid():N}.db");

        var navigator = new RecordingNavigator();
        var dialogs = new ScriptedDialogService();
        var clock = new ManualWorkoutClock();
        var errors = new RecordingExceptionPresenter();
        var settings = new FixedAppSettings();
        var languages = new RecordingLanguageService();

        var provider = new ServiceCollection()
            .AddInfrastructure(databasePath)
            .AddApplication()
            .AddSingleton<INavigator>(navigator)
            .AddSingleton<IDialogService>(dialogs)
            .AddSingleton<IWorkoutClock>(clock)
            .AddSingleton<IExceptionPresenter>(errors)
            .AddSingleton<IAppSettings>(settings)
            .AddSingleton<IAppReadiness, ReadyAppReadiness>()
            .AddSingleton<IDataChangeTracker, DataChangeTracker>()
            .AddSingleton<ViewModelServices>()
            .AddTransient<WorkoutViewModel>()
            .AddSingleton<ILanguageService>(languages)
            .AddTransient<PlanEditorViewModel>()
            .AddTransient<SettingsViewModel>()
            .BuildServiceProvider();

        await provider.MigrateDatabaseAsync();
        await provider.SeedDatabaseAsync();

        return new ViewModelHarness(databasePath, provider)
        {
            Navigator = navigator,
            Dialogs = dialogs,
            Clock = clock,
            Errors = errors,
            Settings = settings,
            Languages = languages,
        };
    }

    public T Create<T>() where T : notnull => _provider.GetRequiredService<T>();

    public async Task<TResult> SendAsync<TResult>(ICommand<TResult> command)
    {
        await using var scope = _provider.CreateAsyncScope();

        return await scope.ServiceProvider.GetRequiredService<ISender>().SendAsync(command);
    }

    public async Task<TResult> QueryAsync<TResult>(IQuery<TResult> query)
    {
        await using var scope = _provider.CreateAsyncScope();

        return await scope.ServiceProvider.GetRequiredService<ISender>().QueryAsync(query);
    }

    public async Task<Guid> StartWorkoutAsync()
    {
        var plans = await QueryAsync(new GetTrainingPlanOverviewsQuery());

        var result = await SendAsync(new StartWorkoutFromPlanCommand(
            plans.TrainingPlans.First().Id,
            DateOnly.FromDateTime(DateTime.Now)));

        return result.WorkoutId;
    }

    public async ValueTask DisposeAsync()
    {
        await _provider.DisposeAsync();

        SqliteConnection.ClearAllPools();

        foreach (var file in Directory.GetFiles(Path.GetTempPath(), $"{Path.GetFileName(_databasePath)}*"))
        {
            File.Delete(file);
        }
    }
}
