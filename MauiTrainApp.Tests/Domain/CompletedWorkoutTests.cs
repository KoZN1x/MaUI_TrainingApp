using System;
using MauiTrainApp.Domain.Entities;
using MauiTrainApp.Domain.Exceptions;
using MauiTrainApp.Tests.Common;
using Xunit;

namespace MauiTrainApp.Tests.Domain;

public class CompletedWorkoutTests
{
    private static (Workout Workout, ExerciseSet Set) NewCompletedWorkout()
    {
        var set = TestData.NewExerciseSet();
        var workout = new Workout(TestData.WorkoutDay, [set], duration: TimeSpan.FromMinutes(40));

        return (workout, set);
    }

    private static void AssertCompleted(Action action)
    {
        var ex = Assert.Throws<InvariantException>(action);

        Assert.Equal(ErrorCodes.WorkoutCompleted, ex.Code);
    }

    [Fact]
    public void AddExerciseSet_IsRejected()
    {
        var (workout, _) = NewCompletedWorkout();

        AssertCompleted(() => workout.AddExerciseSet(TestData.NewExerciseSet()));
    }

    [Fact]
    public void RemoveExerciseSet_IsRejected()
    {
        var (workout, set) = NewCompletedWorkout();

        AssertCompleted(() => workout.RemoveExerciseSet(set.Id));
    }

    [Fact]
    public void MoveExerciseSet_IsRejected()
    {
        var (workout, set) = NewCompletedWorkout();

        AssertCompleted(() => workout.MoveExerciseSet(set.Id, 0));
    }

    [Fact]
    public void GetEditableExerciseSet_IsRejected()
    {
        var (workout, set) = NewCompletedWorkout();

        AssertCompleted(() => workout.GetEditableExerciseSet(set.Id));
    }

    [Fact]
    public void CompleteAt_IsRejectedTwice()
    {
        var workout = new Workout(TestData.WorkoutDay, [TestData.NewExerciseSet()], startedAt: DateTimeOffset.UtcNow.AddHours(-1));

        workout.CompleteAt(DateTimeOffset.UtcNow);

        AssertCompleted(() => workout.CompleteAt(DateTimeOffset.UtcNow));
    }

    [Fact]
    public void TrainingPlan_StaysEditable()
    {
        var set = TestData.NewExerciseSet();
        var plan = TestData.NewTrainingPlan("Push day", set);

        Assert.Same(set, plan.GetEditableExerciseSet(set.Id));
    }
}
