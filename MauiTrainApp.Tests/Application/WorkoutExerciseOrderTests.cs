using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using MauiTrainApp.Application.CQRS.Commands.CompleteWorkingSet;
using MauiTrainApp.Application.CQRS.Commands.CompleteWorkout;
using MauiTrainApp.Application.CQRS.Commands.CreateExercise;
using MauiTrainApp.Application.CQRS.Commands.CreateTrainingPlan;
using MauiTrainApp.Application.CQRS.Commands.MovePerformedExerciseSet;
using MauiTrainApp.Application.CQRS.Commands.StartWorkoutFromPlan;
using MauiTrainApp.Application.CQRS.Queries.GetTrainingPlanDetails;
using MauiTrainApp.Application.CQRS.Queries.GetWorkoutDetails;
using MauiTrainApp.Application.DI;
using MauiTrainApp.Core.CQRS.Interfaces;
using MauiTrainApp.Domain.Exceptions;
using MauiTrainApp.Domain.ReadModels;
using MauiTrainApp.Infrastructure.DI;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace MauiTrainApp.Tests.Application;

public class WorkoutExerciseOrderTests : IAsyncLifetime
{
    private static readonly DateOnly Day = new(2026, 9, 12);
    private static readonly string[] Names = ["Присед", "Жим", "Тяга"];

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
    public async Task Move_PutsAnExerciseFirst()
    {
        var sender = Sender();
        var (workoutId, _) = await StartAsync(sender);
        var sets = await SetsAsync(sender, workoutId);

        await sender.SendAsync(new MovePerformedExerciseSetCommand(workoutId, sets[2].Id, 0));

        Assert.Equal(["Тяга", "Присед", "Жим"], await OrderAsync(sender, workoutId));
    }

    [Fact]
    public async Task Move_PutsAnExerciseLast()
    {
        var sender = Sender();
        var (workoutId, _) = await StartAsync(sender);
        var sets = await SetsAsync(sender, workoutId);

        await sender.SendAsync(new MovePerformedExerciseSetCommand(workoutId, sets[0].Id, 2));

        Assert.Equal(["Жим", "Тяга", "Присед"], await OrderAsync(sender, workoutId));
    }

    [Fact]
    public async Task Move_SurvivesAReload()
    {
        var sender = Sender();
        var (workoutId, _) = await StartAsync(sender);
        var sets = await SetsAsync(sender, workoutId);

        await sender.SendAsync(new MovePerformedExerciseSetCommand(workoutId, sets[1].Id, 0));

        Assert.Equal(["Жим", "Присед", "Тяга"], await OrderAsync(Sender(), workoutId));
    }

    [Fact]
    public async Task Move_KeepsCompletedSets()
    {
        var sender = Sender();
        var (workoutId, _) = await StartAsync(sender);
        var sets = await SetsAsync(sender, workoutId);

        await sender.SendAsync(new CompleteWorkingSetCommand(workoutId, sets[2].Id, 0));
        await sender.SendAsync(new MovePerformedExerciseSetCommand(workoutId, sets[2].Id, 0));

        var workout = (await sender.QueryAsync(new GetWorkoutDetailsQuery(workoutId))).Workout!;

        Assert.Equal(600, workout.TotalVolume);
        Assert.True(workout.ExerciseSets.First().WorkingSets.First().IsCompleted);
    }

    [Fact]
    public async Task Move_LeavesThePlanAlone()
    {
        var sender = Sender();
        var (workoutId, planId) = await StartAsync(sender);
        var sets = await SetsAsync(sender, workoutId);

        await sender.SendAsync(new MovePerformedExerciseSetCommand(workoutId, sets[2].Id, 0));

        var plan = (await sender.QueryAsync(new GetTrainingPlanDetailsQuery(planId))).TrainingPlan!;

        Assert.Equal(Names, plan.ExerciseSets.Select(x => x.ExerciseName));
    }

    [Fact]
    public async Task Move_RejectsAnIndexOutOfRange()
    {
        var sender = Sender();
        var (workoutId, _) = await StartAsync(sender);
        var sets = await SetsAsync(sender, workoutId);

        await Assert.ThrowsAsync<ValidationException>(
            () => sender.SendAsync(new MovePerformedExerciseSetCommand(workoutId, sets[0].Id, 3)));
    }

    [Fact]
    public async Task Move_RefusesACompletedWorkout()
    {
        var sender = Sender();
        var (workoutId, _) = await StartAsync(sender);
        var sets = await SetsAsync(sender, workoutId);

        await sender.SendAsync(new CompleteWorkingSetCommand(workoutId, sets[0].Id, 0));
        await sender.SendAsync(new CompleteWorkoutCommand(workoutId, DateTimeOffset.UtcNow));

        await Assert.ThrowsAsync<ValidationException>(
            () => sender.SendAsync(new MovePerformedExerciseSetCommand(workoutId, sets[0].Id, 2)));
    }

    private ISender Sender() => _provider.CreateScope().ServiceProvider.GetRequiredService<ISender>();

    private static async Task<(Guid WorkoutId, Guid PlanId)> StartAsync(ISender sender)
    {
        var planned = new PlannedExerciseSet[Names.Length];

        for (var index = 0; index < Names.Length; index++)
        {
            var exercise = await sender.SendAsync(new CreateExerciseCommand(Names[index]));

            planned[index] = new PlannedExerciseSet(exercise.ExerciseId, [new PlannedWorkingSet(10, 60)]);
        }

        var plan = await sender.SendAsync(new CreateTrainingPlanCommand("A day", planned));
        var started = await sender.SendAsync(new StartWorkoutFromPlanCommand(plan.TrainingPlanId, Day));

        return (started.WorkoutId, plan.TrainingPlanId);
    }

    private static async Task<ExerciseSetReadModel[]> SetsAsync(ISender sender, Guid workoutId)
    {
        var workout = (await sender.QueryAsync(new GetWorkoutDetailsQuery(workoutId))).Workout!;

        return [.. workout.ExerciseSets];
    }

    private static async Task<string[]> OrderAsync(ISender sender, Guid workoutId) =>
        [.. (await SetsAsync(sender, workoutId)).Select(x => x.ExerciseName)];
}
