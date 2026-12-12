using System;
using System.Linq;
using MauiTrainApp.Domain.Entities;
using MauiTrainApp.Domain.Exceptions;
using MauiTrainApp.Domain.ValueObjects;
using MauiTrainApp.Tests.Common;
using Xunit;

namespace MauiTrainApp.Tests.Domain;

public class EntityInvariantsTests
{
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Exercise_ThrowsOnEmptyName(string name)
    {
        Assert.Throws<InvariantException>(() => new Exercise(name));
    }

    [Fact]
    public void Exercise_TrimsName()
    {
        Assert.Equal("Squat", new Exercise("  Squat  ").Name);
    }

    [Fact]
    public void ExerciseSet_ThrowsWithoutExercise()
    {
        Assert.Throws<ArgumentNullException>(() => new ExerciseSet(null!));
    }

    [Fact]
    public void RepScheme_ThrowsOnZeroReps()
    {
        Assert.Throws<InvariantException>(() => new RepScheme { Reps = 0, Weight = 50 });
    }

    [Fact]
    public void RepScheme_ThrowsOnNegativeWeight()
    {
        Assert.Throws<InvariantException>(() => new RepScheme { Reps = 5, Weight = -1 });
    }

    [Fact]
    public void Entities_AreEqualById()
    {
        var exerciseSet = TestData.NewExerciseSet();

        Assert.Equal(exerciseSet, TestData.CopyOf(exerciseSet));
        Assert.NotEqual(exerciseSet, TestData.NewExerciseSet());
    }

    [Fact]
    public void Entities_OfDifferentTypesAreNotEqual()
    {
        var id = Guid.NewGuid();
        var workout = new Workout(new DateOnly(2026, 9, 12)) { Id = id };
        var plan = new TrainingPlan("Push day") { Id = id };

        Assert.NotEqual<object>(workout, plan);
    }

    [Fact]
    public void Entities_AreCreatedInUtc()
    {
        Assert.Equal(TimeSpan.Zero, TestData.NewWorkout().CreatedAt.Offset);
    }

    [Fact]
    public void EnsureInProgress_ThrowsOnceCompleted()
    {
        var workout = TestData.NewWorkout();

        workout.EnsureInProgress();
        workout.CompleteAt(workout.StartedAt.AddMinutes(1));

        Assert.Throws<InvariantException>(workout.EnsureInProgress);
    }

    [Fact]
    public void UpdateWorkingSet_KeepsCompletion()
    {
        var set = TestData.NewExerciseSet();

        set.CompleteWorkingSet(0);
        set.UpdateWorkingSet(0, 8, 42.5);

        var updated = Assert.Single(set.WorkingSets);
        Assert.Equal(8, updated.RepScheme.Reps);
        Assert.Equal(42.5, updated.RepScheme.Weight);
        Assert.True(updated.IsCompleted);
    }

    [Fact]
    public void RepeatLastWorkingSet_CopiesTheLastUncompleted()
    {
        var set = TestData.NewExerciseSet(null, TestData.NewWorkingSet(10, 50), TestData.NewWorkingSet(8, 55));

        set.CompleteWorkingSet(0);
        set.CompleteWorkingSet(1);

        var index = set.RepeatLastWorkingSet(10);

        Assert.Equal(2, index);
        var added = set.WorkingSets.Last();
        Assert.Equal(8, added.RepScheme.Reps);
        Assert.Equal(55, added.RepScheme.Weight);
        Assert.False(added.IsCompleted);
    }

    [Fact]
    public void RepeatLastWorkingSet_OnEmptyUsesFallback()
    {
        var set = new ExerciseSet(TestData.NewExercise());

        var index = set.RepeatLastWorkingSet(10);

        Assert.Equal(0, index);
        var added = Assert.Single(set.WorkingSets);
        Assert.Equal(10, added.RepScheme.Reps);
        Assert.Equal(0, added.RepScheme.Weight);
    }
}
