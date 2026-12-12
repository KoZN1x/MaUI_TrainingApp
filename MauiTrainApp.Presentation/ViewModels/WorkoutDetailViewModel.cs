using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiTrainApp.Application.CQRS.Commands.DeleteWorkout;
using MauiTrainApp.Application.CQRS.Commands.StartWorkoutFromPlan;
using MauiTrainApp.Application.CQRS.Queries.GetWorkoutDetails;
using MauiTrainApp.Controls;
using MauiTrainApp.Domain.ReadModels;
using MauiTrainApp.Formatting;
using MauiTrainApp.Localization;
using MauiTrainApp.Navigation;
using MauiTrainApp.Navigation.Interfaces;
using MauiTrainApp.Services.Interfaces;
using MauiTrainApp.ViewModels.Base;
using MauiTrainApp.ViewModels.Items;

namespace MauiTrainApp.ViewModels;

public sealed partial class WorkoutDetailViewModel : ViewModelBase, INavigationParameterReceiver
{
    private readonly INavigator _navigator;
    private readonly IDialogService _dialogs;

    private Guid _workoutId;
    private Guid? _trainingPlanId;

    [ObservableProperty]
    private string _title = AppText.WorkoutDefaultTitle;

    [ObservableProperty]
    private string _dayText = string.Empty;

    [ObservableProperty]
    private string _statusText = string.Empty;

    [ObservableProperty]
    private TagChipKind _statusKind = TagChipKind.Outline;

    [ObservableProperty]
    private string _volumeText = Formatting.VolumeText.ToText(0);

    [ObservableProperty]
    private string _durationText = "—";

    [ObservableProperty]
    private string _workingSetText = string.Empty;

    [ObservableProperty]
    private bool _canRepeat;

    [ObservableProperty]
    private bool _isLoaded;

    public WorkoutDetailViewModel(
        ViewModelServices services,
        INavigator navigator,
        IDialogService dialogs)
        : base(services)
    {
        _navigator = navigator;
        _dialogs = dialogs;
    }

    public ObservableCollection<WorkoutDetailExerciseViewModel> Exercises { get; } = [];

    public void ApplyParameters(IDictionary<string, object> parameters)
    {
        if (parameters.TryGetValue(AppRoutes.WorkoutIdParameter, out var value) && value is Guid workoutId)
        {
            _workoutId = workoutId;
        }
    }

    public override Task AppearingAsync(CancellationToken cancellationToken = default)
    {
        return LoadCommand.ExecuteAsync(null);
    }

    [RelayCommand]
    private Task LoadAsync(CancellationToken cancellationToken)
    {
        return RunAsync(async token =>
        {
            var workout = (await QueryAsync(new GetWorkoutDetailsQuery(_workoutId), token)).Workout;

            Exercises.Clear();

            if (workout is null)
            {
                IsLoaded = false;
                CanRepeat = false;

                return;
            }

            foreach (var exerciseSet in workout.ExerciseSets)
            {
                Exercises.Add(WorkoutDetailExerciseViewModel.From(exerciseSet));
            }

            Apply(workout);

            IsLoaded = true;
        }, cancellationToken);
    }

    [RelayCommand]
    private Task RepeatAsync(CancellationToken cancellationToken)
    {
        return RunAsync(async token =>
        {
            if (_trainingPlanId is not { } trainingPlanId)
            {
                return;
            }

            var started = await SendAsync(
                new StartWorkoutFromPlanCommand(trainingPlanId, Today),
                token);

            await _navigator.GoToWorkoutAsync(started.WorkoutId);
        }, cancellationToken);
    }

    [RelayCommand]
    private Task DeleteAsync(CancellationToken cancellationToken)
    {
        return RunAsync(async token =>
        {
            var confirmed = await _dialogs.ConfirmAsync(
                AppText.DeleteWorkoutTitle,
                AppText.DeleteWorkoutMessage,
                AppText.DeleteAction);

            if (!confirmed)
            {
                return;
            }

            await SendAsync(new DeleteWorkoutCommand(_workoutId), token);

            await _navigator.GoBackAsync();
        }, cancellationToken);
    }

    private void Apply(WorkoutDetailsReadModel workout)
    {
        _trainingPlanId = workout.TrainingPlanId;

        var workingSets = workout.ExerciseSets.SelectMany(x => x.WorkingSets).ToList();
        var completed = workingSets.Count(x => x.IsCompleted);

        Title = workout.TrainingPlanName ?? AppText.WorkoutDefaultTitle;
        DayText = $"{WorkoutDayText.ToText(workout.WorkoutDay)}, {WorkoutDayText.ToWeekday(workout.WorkoutDay)}";

        StatusText = workout.IsCompleted ? AppText.WorkoutStatusCompleted : AppText.WorkoutStatusPartial;
        StatusKind = workout.IsCompleted ? TagChipKind.Accent : TagChipKind.Outline;

        VolumeText = Formatting.VolumeText.ToText(workout.TotalVolume);
        DurationText = Formatting.DurationText.ToText(workout.Duration);
        WorkingSetText = AppText.WorkoutSetsProgress(completed, workingSets.Count);

        CanRepeat = workout.TrainingPlanId is not null;
    }
}
