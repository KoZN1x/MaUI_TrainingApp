using System;
using System.Linq;
using System.Threading.Tasks;
using MauiTrainApp.Domain.Entities;
using MauiTrainApp.Domain.ReadModels;
using MauiTrainApp.Infrastructure.Repositories.Read;
using MauiTrainApp.Tests.Common;
using Xunit;

namespace MauiTrainApp.Tests.Infrastructure;

public class ProgressReadRepositoryTests : IDisposable
{
    private static readonly DateOnly Monday = new(2026, 8, 31);

    private readonly TestDatabase _database = new();
    private readonly ProgressReadRepository _progress;

    public ProgressReadRepositoryTests()
    {
        _progress = new ProgressReadRepository(_database.Context);
    }

    public void Dispose() => _database.Dispose();

    [Fact]
    public async Task GetSummaryAsync_ReadsWorkoutsOnce()
    {
        var squat = await _database.ExercisesWrite.AddAsync(TestData.NewExercise());

        await AddWorkoutAsync(squat, Monday.AddDays(-3), weight: 90);
        await AddWorkoutAsync(squat, Monday, weight: 100);
        await AddWorkoutAsync(squat, Monday.AddDays(8), weight: 110);

        _database.Commands.Clear();

        await _progress.GetSummaryAsync(Monday, Monday.AddDays(13));

        Assert.Equal(1, _database.Commands.Count("SELECT"));
    }

    [Fact]
    public async Task GetWeeklyVolumeAsync_MatchesSummaryWeeks()
    {
        var squat = await _database.ExercisesWrite.AddAsync(TestData.NewExercise());

        await AddWorkoutAsync(squat, Monday, weight: 100);
        await AddWorkoutAsync(squat, Monday.AddDays(6), weight: 100);
        await AddWorkoutAsync(squat, Monday.AddDays(8), weight: 50);

        var summary = await _progress.GetSummaryAsync(Monday, Monday.AddDays(13));
        var weekly = await _progress.GetWeeklyVolumeAsync(Monday, Monday.AddDays(13));

        Assert.Equal(summary.WeeklyVolume, weekly);
        Assert.Equal(2, weekly.Count);
    }

    [Fact]
    public async Task GetWeeklyVolumeAsync_MatchesSummaryWeeks_WhenFromIsMidWeek()
    {
        var squat = await _database.ExercisesWrite.AddAsync(TestData.NewExercise());
        var wednesday = Monday.AddDays(2);

        await AddWorkoutAsync(squat, Monday, weight: 100);
        await AddWorkoutAsync(squat, wednesday.AddDays(1), weight: 50);

        var summary = await _progress.GetSummaryAsync(wednesday, wednesday.AddDays(13));
        var weekly = await _progress.GetWeeklyVolumeAsync(wednesday, wednesday.AddDays(13));

        // Both read [from, to]: the Monday before a mid-week from is in neither first bucket.
        Assert.Equal(summary.WeeklyVolume.First(), weekly.First());
        Assert.Equal(new WeeklyVolumeReadModel(Monday, 500, 1), weekly.First());
    }

    private async Task AddWorkoutAsync(Exercise exercise, DateOnly day, double weight)
    {
        var workout = TestData.NewWorkout(TestData.NewExerciseSet(
            exercise,
            TestData.NewWorkingSet(10, weight).Complete()));

        workout.SetWorkoutDay(day);

        await _database.WorkoutsWrite.AddAsync(workout);
    }
}
