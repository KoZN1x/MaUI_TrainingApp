using MauiTrainApp.Application.CQRS.Commands.SetTrainingPlanSchedule;
using MauiTrainApp.Application.CQRS.Queries.GetTrainingPlanDetails;
using MauiTrainApp.Application.CQRS.Queries.GetTrainingPlanOverviews;
using MauiTrainApp.Domain.ReadModels;
using MauiTrainApp.Navigation;
using MauiTrainApp.Navigation.Interfaces;
using MauiTrainApp.ViewModels;

namespace MauiTrainApp.Tests.Presentation;

public class PlanEditorViewModelTests
{
    private static async Task<PlanEditorViewModel> OpenNewAsync(ViewModelHarness harness)
    {
        var vm = harness.Create<PlanEditorViewModel>();

        await vm.AppearingAsync();

        return vm;
    }

    private static async Task<(PlanEditorViewModel Vm, Guid PlanId)> OpenExistingAsync(ViewModelHarness harness)
    {
        var planId = (await harness.QueryAsync(new GetTrainingPlanOverviewsQuery())).TrainingPlans.First().Id;
        var vm = harness.Create<PlanEditorViewModel>();

        ((INavigationParameterReceiver)vm).ApplyParameters(
            new Dictionary<string, object> { [AppRoutes.TrainingPlanIdParameter] = planId });

        await vm.AppearingAsync();

        return (vm, planId);
    }

    private static async Task<TrainingPlanDetailsReadModel> GetPlanAsync(ViewModelHarness harness, Guid planId) =>
        (await harness.QueryAsync(new GetTrainingPlanDetailsQuery(planId))).TrainingPlan!;

    private static async Task<int> CountPlansAsync(ViewModelHarness harness) =>
        (await harness.QueryAsync(new GetTrainingPlanOverviewsQuery())).TrainingPlans.Count;

    [Fact]
    public async Task NewPlan_Save_CreatesPlan_AndGoesToPlans()
    {
        await using var harness = await ViewModelHarness.CreateAsync();
        var vm = await OpenNewAsync(harness);

        vm.Name = "Тестовый план";
        vm.StartPickingCommand.Execute(null);

        var picked = vm.PickerExercises[0];

        await vm.PickExerciseCommand.ExecuteAsync(picked);
        await vm.ToggleScheduleDayCommand.ExecuteAsync(vm.Schedule.Single(x => x.Day == DayOfWeek.Monday));
        await vm.SaveCommand.ExecuteAsync(null);

        var plan = (await harness.QueryAsync(new GetTrainingPlanOverviewsQuery()))
            .TrainingPlans.Single(x => x.Name == "Тестовый план");

        Assert.Single(plan.ExerciseSets);
        Assert.Equal(picked.Id, plan.ExerciseSets.Single().ExerciseId);
        Assert.Equal([DayOfWeek.Monday], plan.Schedule.Days);
        Assert.Equal("TrainingPlans", harness.Navigator.Calls[^1]);
        Assert.Empty(harness.Errors.Presented);
    }

    [Fact]
    public async Task NewPlan_ScheduleToggle_DoesNotPersistBeforeSave()
    {
        await using var harness = await ViewModelHarness.CreateAsync();
        var before = await CountPlansAsync(harness);
        var vm = await OpenNewAsync(harness);

        var monday = vm.Schedule.Single(x => x.Day == DayOfWeek.Monday);

        await vm.ToggleScheduleDayCommand.ExecuteAsync(monday);

        Assert.True(monday.IsSelected);
        Assert.Equal(before, await CountPlansAsync(harness));
        Assert.Empty(harness.Errors.Presented);
    }

    [Fact]
    public async Task ExistingPlan_Load_ShowsNameExercisesAndSchedule()
    {
        await using var harness = await ViewModelHarness.CreateAsync();
        var seededId = (await harness.QueryAsync(new GetTrainingPlanOverviewsQuery())).TrainingPlans.First().Id;
        DayOfWeek[] scheduled = [DayOfWeek.Sunday, DayOfWeek.Monday];

        await harness.SendAsync(new SetTrainingPlanScheduleCommand(seededId, scheduled));

        var (vm, planId) = await OpenExistingAsync(harness);

        var plan = await GetPlanAsync(harness, planId);

        Assert.True(vm.IsExisting);
        Assert.Equal(plan.Name, vm.Name);
        Assert.Equal(
            plan.ExerciseSets.Select(x => x.ExerciseName),
            vm.Exercises.Select(x => x.Name));
        Assert.Equal(
            plan.ExerciseSets.Select(x => x.WorkingSets.Count),
            vm.Exercises.Select(x => x.Sets));
        var selectedDays = vm.Schedule.Where(x => x.IsSelected).Select(x => x.Day).ToList();

        Assert.Equal(scheduled.Order(), selectedDays.Order());
        Assert.Equal(plan.Schedule.Days.Order(), selectedDays.Order());
        Assert.Empty(harness.Errors.Presented);
    }

    [Fact]
    public async Task ExistingPlan_ScheduleToggle_PersistsImmediately()
    {
        await using var harness = await ViewModelHarness.CreateAsync();
        var (vm, planId) = await OpenExistingAsync(harness);

        var day = vm.Schedule.Single(x => x.Day == DayOfWeek.Monday);
        var wasScheduled = (await GetPlanAsync(harness, planId)).Schedule.Contains(DayOfWeek.Monday);

        await vm.ToggleScheduleDayCommand.ExecuteAsync(day);

        Assert.Equal(!wasScheduled, day.IsSelected);
        Assert.Equal(!wasScheduled, (await GetPlanAsync(harness, planId)).Schedule.Contains(DayOfWeek.Monday));
        Assert.Empty(harness.Errors.Presented);
    }

    [Fact]
    public async Task ExistingPlan_Rename_SavesNewName()
    {
        await using var harness = await ViewModelHarness.CreateAsync();
        var (vm, planId) = await OpenExistingAsync(harness);

        vm.Name = "  Новое имя ";
        await vm.SaveCommand.ExecuteAsync(null);

        Assert.Equal("Новое имя", (await GetPlanAsync(harness, planId)).Name);
        Assert.Equal("TrainingPlans", harness.Navigator.Calls[^1]);
        Assert.Empty(harness.Errors.Presented);
    }

    [Fact]
    public async Task ExistingPlan_IncreaseSets_Persists()
    {
        await using var harness = await ViewModelHarness.CreateAsync();
        var (vm, planId) = await OpenExistingAsync(harness);

        var before = (await GetPlanAsync(harness, planId)).ExerciseSets.First().WorkingSets.Count;

        await vm.IncreaseSetsCommand.ExecuteAsync(vm.Exercises[0]);

        var after = (await GetPlanAsync(harness, planId)).ExerciseSets.First().WorkingSets.Count;

        Assert.Equal(before + 1, after);
        Assert.Equal(after, vm.Exercises[0].Sets);
        Assert.Empty(harness.Errors.Presented);
    }

    [Fact]
    public async Task Delete_Declined_KeepsPlan()
    {
        await using var harness = await ViewModelHarness.CreateAsync();
        var (vm, planId) = await OpenExistingAsync(harness);

        harness.Dialogs.Answer = false;

        await vm.DeleteCommand.ExecuteAsync(null);

        Assert.NotNull((await harness.QueryAsync(new GetTrainingPlanDetailsQuery(planId))).TrainingPlan);
        Assert.NotEmpty(harness.Dialogs.Asked);
        Assert.DoesNotContain("TrainingPlans", harness.Navigator.Calls);
        Assert.Empty(harness.Errors.Presented);
    }

    [Fact]
    public async Task Delete_Confirmed_DeletesPlan_AndGoesToPlans()
    {
        await using var harness = await ViewModelHarness.CreateAsync();
        var (vm, planId) = await OpenExistingAsync(harness);

        await vm.DeleteCommand.ExecuteAsync(null);

        Assert.Null((await harness.QueryAsync(new GetTrainingPlanDetailsQuery(planId))).TrainingPlan);
        Assert.Equal("TrainingPlans", harness.Navigator.Calls[^1]);
        Assert.Empty(harness.Errors.Presented);
    }
}
