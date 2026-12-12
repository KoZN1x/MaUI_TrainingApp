using System;
using System.Linq;
using System.Threading.Tasks;
using MauiTrainApp.Domain.ReadModels;
using MauiTrainApp.Domain.ValueObjects;
using MauiTrainApp.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace MauiTrainApp.Tests.Infrastructure;

public class WorkingSetsJsonTests : IDisposable
{
    private readonly TestDatabase _database = new();

    public void Dispose() => _database.Dispose();

    [Fact]
    public async Task WorkingSets_AreStoredInThePinnedShape()
    {
        var squat = await _database.ExercisesWrite.AddAsync(TestData.NewExercise());
        var workingSet = new WorkingSet { RepScheme = new RepScheme { Reps = 10, Weight = 62.5 }, IsCompleted = true };
        await _database.WorkoutsWrite.AddAsync(TestData.NewWorkout(TestData.NewExerciseSet(squat, workingSet)));

        var json = await _database.Context.Database
            .SqlQueryRaw<string>("SELECT \"WorkingSets\" AS \"Value\" FROM \"ExerciseSets\"")
            .SingleAsync();

        Assert.Equal("[{\"RepScheme\":{\"Reps\":10,\"Weight\":62.5},\"IsCompleted\":true}]", json);
    }

    [Fact]
    public async Task WorkingSets_ReadThePinnedShape()
    {
        var squat = await _database.ExercisesWrite.AddAsync(TestData.NewExercise());
        var workout = await _database.WorkoutsWrite.AddAsync(TestData.NewWorkout(TestData.NewExerciseSet(squat)));

        await _database.Context.Database.ExecuteSqlRawAsync(
            "UPDATE \"ExerciseSets\" SET \"WorkingSets\" = '[{{\"RepScheme\":{{\"Reps\":8,\"Weight\":40}},\"IsCompleted\":false}}]'");

        var details = await _database.WorkoutReader.GetByIdAsync(workout.Id);

        Assert.Equal(new WorkingSetReadModel(8, 40, false), details!.ExerciseSets.Single().WorkingSets.Single());
    }

    [Fact]
    public async Task CommandRecorder_SeesQueries()
    {
        _database.Commands.Clear();

        await _database.WorkoutReader.GetAllAsync();

        Assert.Equal(1, _database.Commands.Count("SELECT"));
    }
}
