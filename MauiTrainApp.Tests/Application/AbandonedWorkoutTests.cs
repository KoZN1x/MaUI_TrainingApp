using System;
using System.IO;
using System.Threading.Tasks;
using MauiTrainApp.Application.CQRS.Commands.CloseAbandonedWorkouts;
using MauiTrainApp.Application.CQRS.Queries.GetWorkoutDetails;
using MauiTrainApp.Application.DI;
using MauiTrainApp.Core.CQRS.Interfaces;
using MauiTrainApp.Domain.Entities;
using MauiTrainApp.Domain.Interfaces;
using MauiTrainApp.Domain.ValueObjects;
using MauiTrainApp.Infrastructure.DI;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace MauiTrainApp.Tests.Application;

public class AbandonedWorkoutTests : IAsyncLifetime
{
    private static readonly DateTimeOffset Now = new(2026, 12, 12, 12, 0, 0, TimeSpan.Zero);

    private readonly string _databasePath = Path.Combine(Path.GetTempPath(), $"mauitrain-{Guid.NewGuid():N}.db");
    private ServiceProvider _provider = null!;

    public Task InitializeAsync()
    {
        _provider = new ServiceCollection()
            .AddInfrastructure(_databasePath)
            .AddApplication()
            .BuildServiceProvider();

        return _provider.MigrateDatabaseAsync();
    }

    public async Task DisposeAsync()
    {
        await _provider.DisposeAsync();

        SqliteConnection.ClearAllPools();

        foreach (var file in Directory.GetFiles(Path.GetTempPath(), $"{Path.GetFileName(_databasePath)}*"))
        {
            File.Delete(file);
        }
    }

    [Fact]
    public async Task CloseAbandoned_UsesLastActivityAsDuration()
    {
        var exerciseSet = await NewSetAsync(completed: true);
        exerciseSet.SetUpdatedTime(Now - TimeSpan.FromHours(19));

        var id = await SaveAsync(exerciseSet, Now - TimeSpan.FromHours(20));

        var result = await Sender().SendAsync(new CloseAbandonedWorkoutsCommand(Now));

        Assert.Equal(1, result.Closed);
        Assert.Equal(0, result.Deleted);
        Assert.Equal(TimeSpan.FromHours(1), (await DetailsAsync(id))!.Duration);
    }

    [Fact]
    public async Task CloseAbandoned_DeletesWorkoutWithoutCompletedSets()
    {
        var id = await SaveAsync(await NewSetAsync(completed: false), Now - TimeSpan.FromHours(20));

        var result = await Sender().SendAsync(new CloseAbandonedWorkoutsCommand(Now));

        Assert.Equal(0, result.Closed);
        Assert.Equal(1, result.Deleted);
        Assert.Null(await DetailsAsync(id));
    }

    [Fact]
    public async Task CloseAbandoned_LeavesRecentAndFinishedWorkoutsAlone()
    {
        var recent = await SaveAsync(await NewSetAsync(completed: false), Now - TimeSpan.FromHours(1));
        var finished = await SaveAsync(
            await NewSetAsync(completed: true),
            Now - TimeSpan.FromHours(30),
            TimeSpan.FromMinutes(45));

        var result = await Sender().SendAsync(new CloseAbandonedWorkoutsCommand(Now));

        Assert.Equal(0, result.Closed);
        Assert.Equal(0, result.Deleted);
        Assert.NotNull(await DetailsAsync(recent));
        Assert.Equal(TimeSpan.FromMinutes(45), (await DetailsAsync(finished))!.Duration);
    }

    private ISender Sender() => _provider.CreateScope().ServiceProvider.GetRequiredService<ISender>();

    private async Task<ExerciseSet> NewSetAsync(bool completed)
    {
        using var scope = _provider.CreateScope();

        var exercise = await scope.ServiceProvider
            .GetRequiredService<IWriteRepository<Exercise>>()
            .AddAsync(new Exercise($"Присед {Guid.NewGuid():N}"));

        return new ExerciseSet(
            exercise,
            [new WorkingSet { RepScheme = new RepScheme { Reps = 10, Weight = 60 }, IsCompleted = completed }]);
    }

    private async Task<Guid> SaveAsync(ExerciseSet exerciseSet, DateTimeOffset startedAt, TimeSpan? duration = null)
    {
        using var scope = _provider.CreateScope();

        var workout = new Workout(
            DateOnly.FromDateTime(startedAt.UtcDateTime),
            [exerciseSet],
            duration: duration,
            startedAt: startedAt);

        await scope.ServiceProvider.GetRequiredService<IWriteRepository<Workout>>().AddAsync(workout);

        return workout.Id;
    }

    private async Task<MauiTrainApp.Domain.ReadModels.WorkoutDetailsReadModel?> DetailsAsync(Guid id) =>
        (await Sender().QueryAsync(new GetWorkoutDetailsQuery(id))).Workout;
}
