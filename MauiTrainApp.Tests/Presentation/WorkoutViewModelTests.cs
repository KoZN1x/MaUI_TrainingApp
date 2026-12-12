using MauiTrainApp.Application.CQRS.Queries.GetTrainingPlanOverviews;
using MauiTrainApp.Application.CQRS.Queries.GetWorkoutDetails;
using MauiTrainApp.Domain.ReadModels;
using MauiTrainApp.Localization;
using MauiTrainApp.Navigation;
using MauiTrainApp.Navigation.Interfaces;
using MauiTrainApp.ViewModels;

namespace MauiTrainApp.Tests.Presentation;

public class WorkoutViewModelTests
{
    private static async Task<(WorkoutViewModel Vm, Guid WorkoutId)> OpenAsync(ViewModelHarness harness)
    {
        var workoutId = await harness.StartWorkoutAsync();
        var vm = harness.Create<WorkoutViewModel>();

        ((INavigationParameterReceiver)vm).ApplyParameters(
            new Dictionary<string, object> { [AppRoutes.WorkoutIdParameter] = workoutId });

        await vm.AppearingAsync();

        return (vm, workoutId);
    }

    private static async Task<WorkoutDetailsReadModel?> GetWorkoutAsync(ViewModelHarness harness, Guid workoutId) =>
        (await harness.QueryAsync(new GetWorkoutDetailsQuery(workoutId))).Workout;

    private static async Task<WorkingSetReadModel> GetSetAsync(
        ViewModelHarness harness,
        Guid workoutId,
        int exerciseIndex,
        int setIndex)
    {
        var workout = await GetWorkoutAsync(harness, workoutId);

        return workout!.ExerciseSets.ElementAt(exerciseIndex).WorkingSets.ElementAt(setIndex);
    }

    [Fact]
    public async Task Load_ShowsPlanExercises_AndStartsClock()
    {
        await using var harness = await ViewModelHarness.CreateAsync();

        var plan = (await harness.QueryAsync(new GetTrainingPlanOverviewsQuery())).TrainingPlans.First();

        var (vm, _) = await OpenAsync(harness);

        Assert.True(vm.IsLoaded);
        Assert.Equal(plan.ExerciseSets.Count, vm.Exercises.Count);
        Assert.Equal(1, harness.Clock.StartCount);
        Assert.Empty(harness.Errors.Presented);
    }

    [Fact]
    public async Task ToggleWorkingSet_SavesTypedValues()
    {
        await using var harness = await ViewModelHarness.CreateAsync();
        var (vm, workoutId) = await OpenAsync(harness);

        var set = vm.Exercises[0].WorkingSets[0];

        set.RepsText = "7";
        set.WeightText = "42.5";

        await vm.ToggleWorkingSetCommand.ExecuteAsync(set);

        Assert.True(set.IsCompleted);
        Assert.Equal(7, set.Reps);
        Assert.Equal(42.5, set.Weight);

        var saved = await GetSetAsync(harness, workoutId, 0, 0);

        Assert.True(saved.IsCompleted);
        Assert.Equal(7, saved.Reps);
        Assert.Equal(42.5, saved.Weight);
        Assert.Empty(harness.Errors.Presented);
    }

    [Fact]
    public async Task CompleteWorkout_SavesUntickedEdits_StopsClock_AndGoesToToday()
    {
        await using var harness = await ViewModelHarness.CreateAsync();
        var (vm, workoutId) = await OpenAsync(harness);

        var sets = vm.Exercises[0].WorkingSets;

        await vm.ToggleWorkingSetCommand.ExecuteAsync(sets[0]);

        sets[1].RepsText = "9";

        await vm.CompleteWorkoutCommand.ExecuteAsync(null);

        var workout = await GetWorkoutAsync(harness, workoutId);

        Assert.NotNull(workout!.Duration);
        Assert.Equal(9, workout.ExerciseSets.First().WorkingSets.ElementAt(1).Reps);
        Assert.True(harness.Clock.StopCount >= 1);
        Assert.Equal("Today", harness.Navigator.Calls.Last());
        Assert.Empty(harness.Errors.Presented);
    }

    [Fact]
    public async Task EditAfterComplete_IsIgnored()
    {
        await using var harness = await ViewModelHarness.CreateAsync();
        var (vm, workoutId) = await OpenAsync(harness);

        await vm.ToggleWorkingSetCommand.ExecuteAsync(vm.Exercises[0].WorkingSets[0]);
        await vm.CompleteWorkoutCommand.ExecuteAsync(null);

        var set = vm.Exercises[0].WorkingSets[0];
        var before = await GetSetAsync(harness, workoutId, 0, 0);

        set.RepsText = (before.Reps + 3).ToString();

        await vm.EditWorkingSetCommand.ExecuteAsync(set);
        await vm.IncreaseRepsCommand.ExecuteAsync(set);

        var after = await GetSetAsync(harness, workoutId, 0, 0);

        Assert.Equal(before, after);
        Assert.Empty(harness.Errors.Presented);
    }

    [Fact]
    public async Task CancelWorkout_Declined_KeepsWorkout()
    {
        await using var harness = await ViewModelHarness.CreateAsync();
        var (vm, workoutId) = await OpenAsync(harness);

        harness.Dialogs.Answer = false;

        await vm.CancelWorkoutCommand.ExecuteAsync(null);

        Assert.NotNull(await GetWorkoutAsync(harness, workoutId));
        Assert.Empty(harness.Navigator.Calls);
        Assert.Empty(harness.Errors.Presented);
    }

    [Fact]
    public async Task CancelWorkout_Confirmed_DeletesWorkout_AndGoesToToday()
    {
        await using var harness = await ViewModelHarness.CreateAsync();
        var (vm, workoutId) = await OpenAsync(harness);

        await vm.CancelWorkoutCommand.ExecuteAsync(null);

        Assert.Null(await GetWorkoutAsync(harness, workoutId));
        Assert.Equal("Today", harness.Navigator.Calls.Last());

        var asked = Assert.Single(harness.Dialogs.Asked);

        Assert.Equal(AppText.CancelWorkoutTitle, asked.Title);
        Assert.Empty(harness.Errors.Presented);
    }

    [Fact]
    public async Task Disappearing_StopsClock()
    {
        await using var harness = await ViewModelHarness.CreateAsync();
        var (vm, _) = await OpenAsync(harness);

        Assert.True(harness.Clock.IsRunning);

        await vm.DisappearingAsync();

        Assert.False(harness.Clock.IsRunning);
        Assert.Empty(harness.Errors.Presented);
    }

    [Fact]
    public async Task AddWorkingSet_AppendsSetWithLastValues()
    {
        await using var harness = await ViewModelHarness.CreateAsync();
        var (vm, workoutId) = await OpenAsync(harness);

        var exercise = vm.Exercises[0];
        var countBefore = exercise.WorkingSets.Count;
        var last = exercise.WorkingSets[^1];
        var lastReps = last.Reps;
        var lastWeight = last.Weight;

        await vm.AddWorkingSetCommand.ExecuteAsync(exercise);

        Assert.Equal(countBefore + 1, exercise.WorkingSets.Count);

        var added = exercise.WorkingSets[^1];

        Assert.Equal(lastReps, added.Reps);
        Assert.Equal(lastWeight, added.Weight);

        var workout = await GetWorkoutAsync(harness, workoutId);

        Assert.Equal(countBefore + 1, workout!.ExerciseSets.First().WorkingSets.Count);
        Assert.Empty(harness.Errors.Presented);
    }
}
