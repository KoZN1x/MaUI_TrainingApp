using MauiTrainApp.Navigation.Interfaces;

namespace MauiTrainApp.Tests.Presentation.Fakes;

public sealed class RecordingNavigator : INavigator
{
    public List<string> Calls { get; } = [];

    public Task GoToTodayAsync() => Record("Today");

    public Task GoToTrainingPlansAsync() => Record("TrainingPlans");

    public Task GoToHistoryAsync() => Record("History");

    public Task GoToWorkoutAsync(Guid workoutId) => Record($"Workout:{workoutId}");

    public Task GoToWorkoutDetailsAsync(Guid workoutId) => Record($"WorkoutDetails:{workoutId}");

    public Task GoToPlanEditorAsync(Guid? trainingPlanId = null) => Record($"PlanEditor:{trainingPlanId}");

    public Task GoToExercisesAsync() => Record("Exercises");

    public Task GoToExerciseDetailsAsync(Guid exerciseId) => Record($"ExerciseDetails:{exerciseId}");

    public Task GoToProgressAsync() => Record("Progress");

    public Task GoToSettingsAsync() => Record("Settings");

    public Task GoBackAsync() => Record("Back");

    private Task Record(string call)
    {
        lock (Calls)
        {
            Calls.Add(call);
        }

        return Task.CompletedTask;
    }
}
