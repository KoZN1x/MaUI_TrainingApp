using System;
using MauiTrainApp.Domain.Entities;
using MauiTrainApp.Domain.ValueObjects;
using Xunit;

namespace MauiTrainApp.Tests.Domain;

public class WorkoutAbandonTests
{
    private static readonly DateTimeOffset Start = new(2026, 12, 12, 8, 0, 0, TimeSpan.Zero);

    private static ExerciseSet Set() =>
        new(new Exercise("Присед"), [new WorkingSet { RepScheme = new RepScheme { Reps = 10, Weight = 60 } }]);

    [Fact]
    public void LastActivityAt_IsLatestOfStartAndChanges()
    {
        var exerciseSet = Set();
        var workout = new Workout(DateOnly.FromDateTime(Start.UtcDateTime), [exerciseSet], startedAt: Start);

        exerciseSet.SetUpdatedTime(Start + TimeSpan.FromMinutes(50));
        workout.SetUpdatedTime(Start + TimeSpan.FromMinutes(20));

        Assert.Equal(Start + TimeSpan.FromMinutes(50), workout.LastActivityAt);
    }

    [Fact]
    public void LastActivityAt_IsStartWhenNothingChanged()
    {
        var workout = new Workout(DateOnly.FromDateTime(Start.UtcDateTime), [Set()], startedAt: Start);

        Assert.Equal(Start, workout.LastActivityAt);
    }
}
