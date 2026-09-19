using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using MauiTrainApp.Application.CQRS.Commands.CompleteWorkingSet;
using MauiTrainApp.Application.CQRS.Commands.CompleteWorkout;
using MauiTrainApp.Application.CQRS.Commands.CreateExercise;
using MauiTrainApp.Application.CQRS.Commands.CreateTrainingPlan;
using MauiTrainApp.Application.CQRS.Commands.RemovePerformedExerciseSet;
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

public class WorkoutExerciseRemovalTests : IAsyncLifetime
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
    public async Task RemoveExercise_TakesItOutOfTheWorkout()
    {
        var sender = Sender();
        var (workoutId, _) = await StartAsync(sender);
        var sets = await ExerciseSetsAsync(sender, workoutId);

        await sender.SendAsync(new RemovePerformedExerciseSetCommand(workoutId, sets[1].Id));

        var remaining = await ExerciseSetsAsync(sender, workoutId);

        Assert.Equal(["Присед", "Тяга"], remaining.Select(x => x.ExerciseName));
    }

    [Fact]
    public async Task RemoveExercise_KeepsTheOrderOfTheRest()
    {
        var sender = Sender();
        var (workoutId, _) = await StartAsync(sender);
        var sets = await ExerciseSetsAsync(sender, workoutId);

        await sender.SendAsync(new RemovePerformedExerciseSetCommand(workoutId, sets[0].Id));

        var remaining = await ExerciseSetsAsync(Sender(), workoutId);

        Assert.Equal(["Жим", "Тяга"], remaining.Select(x => x.ExerciseName));
    }

    [Fact]
    public async Task RemoveExercise_LeavesThePlanAlone()
    {
        var sender = Sender();
        var (workoutId, planId) = await StartAsync(sender);
        var sets = await ExerciseSetsAsync(sender, workoutId);

        await sender.SendAsync(new RemovePerformedExerciseSetCommand(workoutId, sets[0].Id));

        var plan = (await sender.QueryAsync(new GetTrainingPlanDetailsQuery(planId))).TrainingPlan!;

        Assert.Equal(Names, plan.ExerciseSets.Select(x => x.ExerciseName));
    }

    [Fact]
    public async Task RemoveExercise_DropsItsVolume()
    {
        var sender = Sender();
        var (workoutId, _) = await StartAsync(sender);
        var sets = await ExerciseSetsAsync(sender, workoutId);

        await sender.SendAsync(new CompleteWorkingSetCommand(workoutId, sets[0].Id, 0));
        await sender.SendAsync(new CompleteWorkingSetCommand(workoutId, sets[1].Id, 0));

        await sender.SendAsync(new RemovePerformedExerciseSetCommand(workoutId, sets[0].Id));

        var workout = (await sender.QueryAsync(new GetWorkoutDetailsQuery(workoutId))).Workout!;

        Assert.Equal(600, workout.TotalVolume);
    }

    [Fact]
    public async Task RemoveExercise_RefusesACompletedWorkout()
    {
        var sender = Sender();
        var (workoutId, _) = await StartAsync(sender);
        var sets = await ExerciseSetsAsync(sender, workoutId);

        await sender.SendAsync(new CompleteWorkingSetCommand(workoutId, sets[0].Id, 0));
        await sender.SendAsync(new CompleteWorkoutCommand(workoutId, DateTimeOffset.UtcNow));

        await Assert.ThrowsAsync<ValidationException>(
            () => sender.SendAsync(new RemovePerformedExerciseSetCommand(workoutId, sets[1].Id)));
    }

    [Fact]
    public async Task RemoveExercise_RefusesOneFromAnotherWorkout()
    {
        var sender = Sender();
        var (workoutId, _) = await StartAsync(sender);
        var sets = await ExerciseSetsAsync(sender, workoutId);

        var other = await sender.SendAsync(new StartWorkoutFromPlanCommand(
            (await sender.QueryAsync(new GetWorkoutDetailsQuery(workoutId))).Workout!.TrainingPlanId!.Value,
            Day.AddDays(1)));

        await Assert.ThrowsAsync<ValidationException>(
            () => sender.SendAsync(new RemovePerformedExerciseSetCommand(other.WorkoutId, sets[0].Id)));
    }

    [Fact]
    public async Task RemoveExercise_CanEmptyTheWorkout()
    {
        var sender = Sender();
        var (workoutId, _) = await StartAsync(sender);

        foreach (var set in await ExerciseSetsAsync(sender, workoutId))
        {
            await sender.SendAsync(new RemovePerformedExerciseSetCommand(workoutId, set.Id));
        }

        Assert.Empty(await ExerciseSetsAsync(sender, workoutId));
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

    private static async Task<ExerciseSetReadModel[]> ExerciseSetsAsync(
        ISender sender,
        Guid workoutId)
    {
        var workout = (await sender.QueryAsync(new GetWorkoutDetailsQuery(workoutId))).Workout!;

        return [.. workout.ExerciseSets];
    }
}
