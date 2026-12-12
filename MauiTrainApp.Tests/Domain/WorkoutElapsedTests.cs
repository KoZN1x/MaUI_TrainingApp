using System;
using System.Collections.Generic;
using MauiTrainApp.Domain.ReadModels;
using Xunit;

namespace MauiTrainApp.Tests.Domain;

public class WorkoutElapsedTests
{
    private static WorkoutDetailsReadModel Workout(DateTimeOffset startedAt, TimeSpan? duration = null) =>
        new(
            Guid.NewGuid(),
            DateOnly.FromDateTime(startedAt.UtcDateTime),
            null,
            null,
            new List<ExerciseSetReadModel>(),
            duration,
            startedAt);

    [Fact]
    public void ElapsedAt_UsesWallClockSinceStart()
    {
        var now = new DateTimeOffset(2026, 12, 12, 10, 0, 0, TimeSpan.Zero);
        var workout = Workout(now - TimeSpan.FromMinutes(25));

        Assert.Equal(TimeSpan.FromMinutes(25), workout.ElapsedAt(now));
    }

    [Fact]
    public void ElapsedAt_ReturnsDurationOnceCompleted()
    {
        var startedAt = new DateTimeOffset(2026, 12, 12, 10, 0, 0, TimeSpan.Zero);
        var workout = Workout(startedAt, TimeSpan.FromMinutes(47));

        Assert.Equal(TimeSpan.FromMinutes(47), workout.ElapsedAt(startedAt + TimeSpan.FromHours(3)));
    }

    [Fact]
    public void ElapsedAt_NeverNegative()
    {
        var now = new DateTimeOffset(2026, 12, 12, 10, 0, 0, TimeSpan.Zero);
        var workout = Workout(now + TimeSpan.FromMinutes(5));

        Assert.Equal(TimeSpan.Zero, workout.ElapsedAt(now));
    }
}
