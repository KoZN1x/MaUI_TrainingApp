using MauiTrainApp.Localization;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiTrainApp.Application.CQRS.Commands.AddPerformedExerciseSet;
using MauiTrainApp.Application.CQRS.Commands.AddPerformedWorkingSet;
using MauiTrainApp.Application.CQRS.Commands.CompleteExerciseSet;
using MauiTrainApp.Application.CQRS.Commands.CompleteWorkingSet;
using MauiTrainApp.Application.CQRS.Commands.CompleteWorkout;
using MauiTrainApp.Application.CQRS.Commands.DeleteWorkout;
using MauiTrainApp.Application.CQRS.Commands.MovePerformedExerciseSet;
using MauiTrainApp.Application.CQRS.Commands.RemovePerformedExerciseSet;
using MauiTrainApp.Application.CQRS.Commands.RemovePerformedWorkingSet;
using MauiTrainApp.Application.CQRS.Commands.ResetWorkingSet;
using MauiTrainApp.Application.CQRS.Commands.UpdatePerformedWorkingSet;
using MauiTrainApp.Application.CQRS.Queries.GetExercises;
using MauiTrainApp.Application.CQRS.Queries.GetWorkoutDetails;
using MauiTrainApp.Converters;
using MauiTrainApp.Domain.ReadModels;
using MauiTrainApp.Formatting;
using MauiTrainApp.Navigation;
using MauiTrainApp.Navigation.Interfaces;
using MauiTrainApp.Services.Interfaces;
using MauiTrainApp.ViewModels.Base;
using MauiTrainApp.ViewModels.Items;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;

namespace MauiTrainApp.ViewModels
{
    public sealed partial class WorkoutViewModel : ViewModelBase, IQueryAttributable
    {
        private const byte MinimumReps = 1;
        private const byte MaximumReps = 100;
        private const double MaximumWeight = 1000;
        private const int AddedSets = 3;
        private const byte AddedReps = 10;
        private const double AddedWeight = 0;

        private readonly INavigator _navigator;
        private readonly IDialogService _dialogs;
        private readonly IAppSettings _settings;
        private readonly IWorkoutClock _clock;

        private Guid _workoutId;
        private WorkoutDetailsReadModel? _workout;
        private bool _isAppeared;
        private bool _isFinished;

        [ObservableProperty]
        private string _title = "Тренировка";

        [ObservableProperty]
        private string _dayText = string.Empty;

        [ObservableProperty]
        private string _elapsedText = "0:00";

        [ObservableProperty]
        private string _progressText = string.Empty;

        [ObservableProperty]
        private string _volumeText = "0 кг";

        [ObservableProperty]
        private string _completeText = "Завершить";

        [ObservableProperty]
        private double _progress;

        [ObservableProperty]
        private bool _isCompleted;

        [ObservableProperty]
        private bool _isLoaded;

        [ObservableProperty]
        private bool _isPicking;

        public WorkoutViewModel(
            ViewModelServices services,
            INavigator navigator,
            IDialogService dialogs,
            IAppSettings settings,
            IWorkoutClock clock)
            : base(services)
        {
            _navigator = navigator;
            _dialogs = dialogs;
            _settings = settings;
            _clock = clock;
            _clock.Ticked += OnClockTicked;
        }

        public event EventHandler<WorkoutExerciseViewModel>? ExerciseExpanded;

        public ObservableCollection<WorkoutExerciseViewModel> Exercises { get; } = [];

        public ObservableCollection<ExerciseRowViewModel> PickerExercises { get; } = [];

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue(AppRoutes.WorkoutIdParameter, out var value) && value is Guid workoutId)
            {
                _workoutId = workoutId;
                _isFinished = false;
            }
        }

        public override Task AppearingAsync(CancellationToken cancellationToken = default)
        {
            _isAppeared = true;

            return LoadCommand.ExecuteAsync(null);
        }

        public override Task DisappearingAsync()
        {
            // A load still queued behind the gate can finish after the page is gone: it must not restart the clock.
            _isAppeared = false;
            _clock.Stop();

            return Task.CompletedTask;
        }

        [RelayCommand]
        private Task LoadAsync(CancellationToken cancellationToken)
        {
            return RunAsync(token => LoadCoreAsync(null, token), cancellationToken);
        }

        private async Task LoadCoreAsync(Guid? expandExerciseSetId, CancellationToken cancellationToken)
        {
            var result = await QueryAsync(new GetWorkoutDetailsQuery(_workoutId), cancellationToken);

            _workout = result.Workout;

            Exercises.Clear();

            if (result.Workout is null)
            {
                IsLoaded = false;

                return;
            }

            var number = 1;

            foreach (var exerciseSet in result.Workout.ExerciseSets)
            {
                var exercise = new WorkoutExerciseViewModel(exerciseSet, number++);

                exercise.IsExpanded = expandExerciseSetId is { } expandId
                    ? exercise.Id == expandId
                    : !exercise.IsCompleted && Exercises.All(x => !x.IsExpanded);

                Exercises.Add(exercise);
            }

            Title = result.Workout.TrainingPlanName ?? "Тренировка";
            DayText = WorkoutDayConverter.ToText(result.Workout.WorkoutDay);
            IsLoaded = true;

            Refresh();

            OnClockTicked(this, EventArgs.Empty);

            if (result.Workout.Duration is null)
            {
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    if (_isAppeared)
                    {
                        _clock.Start();
                    }
                });
            }
        }

        [RelayCommand]
        private void ToggleExercise(WorkoutExerciseViewModel exercise)
        {
            var expand = !exercise.IsExpanded;

            foreach (var other in Exercises)
            {
                other.IsExpanded = expand && ReferenceEquals(other, exercise);
            }

            if (expand)
            {
                ExerciseExpanded?.Invoke(this, exercise);
            }
        }

        [RelayCommand(AllowConcurrentExecutions = true)]
        private Task RemoveWorkingSetAsync(WorkingSetViewModel workingSet)
        {
            return RunAsync(async token =>
            {
                if (_isFinished)
                {
                    return;
                }

                var exercise = Exercises.FirstOrDefault(x => x.Id == workingSet.ExerciseSetId);

                if (exercise is null || !exercise.WorkingSets.Contains(workingSet))
                {
                    return;
                }

                await SendAsync(
                    new RemovePerformedWorkingSetCommand(_workoutId, workingSet.ExerciseSetId, workingSet.Index),
                    token);

                exercise.Remove(workingSet);

                Refresh();
            }, CancellationToken.None);
        }

        [RelayCommand(AllowConcurrentExecutions = true)]
        private Task MoveExerciseUpAsync(WorkoutExerciseViewModel exercise) =>
            MoveExerciseAsync(exercise, current => Exercises.IndexOf(current) - 1, CancellationToken.None);

        [RelayCommand(AllowConcurrentExecutions = true)]
        private Task MoveExerciseDownAsync(WorkoutExerciseViewModel exercise) =>
            MoveExerciseAsync(exercise, current => Exercises.IndexOf(current) + 1, CancellationToken.None);

        public Task DropExerciseAsync(WorkoutExerciseViewModel dragged, WorkoutExerciseViewModel target) =>
            MoveExerciseAsync(
                dragged,
                _ => Current(target) is { } currentTarget ? Exercises.IndexOf(currentTarget) : -1,
                CancellationToken.None);

        private Task MoveExerciseAsync(
            WorkoutExerciseViewModel exercise,
            Func<WorkoutExerciseViewModel, int> targetIndex,
            CancellationToken cancellationToken)
        {
            return RunAsync(async token =>
            {
                if (_isFinished || Current(exercise) is not { } current)
                {
                    return;
                }

                var index = Exercises.IndexOf(current);
                var newIndex = targetIndex(current);

                if (index < 0 || newIndex < 0 || newIndex >= Exercises.Count || index == newIndex)
                {
                    return;
                }

                await SendAsync(
                    new MovePerformedExerciseSetCommand(_workoutId, current.Id, newIndex),
                    token);

                Exercises.Move(index, newIndex);

                RefreshOrder();
            }, cancellationToken);
        }

        private void RefreshOrder()
        {
            for (var index = 0; index < Exercises.Count; index++)
            {
                Exercises[index].SetOrder(index, Exercises.Count);
            }
        }

        [RelayCommand(AllowConcurrentExecutions = true)]
        private Task RemoveExerciseAsync(WorkoutExerciseViewModel exercise)
        {
            return RunAsync(async token =>
            {
                if (_isFinished || Current(exercise) is not { } current)
                {
                    return;
                }

                var confirmed = await _dialogs.ConfirmAsync(
                    AppText.RemoveWorkoutExerciseTitle(current.ExerciseName),
                    AppText.RemoveWorkoutExerciseMessage,
                    AppText.RemoveAction);

                if (!confirmed)
                {
                    return;
                }

                await SendAsync(new RemovePerformedExerciseSetCommand(_workoutId, current.Id), token);

                await LoadCoreAsync(null, token);
            }, CancellationToken.None);
        }

        [RelayCommand]
        private Task StartPickingAsync(CancellationToken cancellationToken)
        {
            return RunAsync(async token =>
            {
                var used = Exercises.Select(x => x.ExerciseId).ToHashSet();

                var exercises = (await QueryAsync(new GetExercisesQuery(WithBestResults: false), token))
                    .Exercises
                    .Where(x => !used.Contains(x.Id))
                    .Select(ExerciseRowViewModel.From);

                PickerExercises.Clear();

                foreach (var exercise in exercises)
                {
                    PickerExercises.Add(exercise);
                }

                IsPicking = true;
            }, cancellationToken);
        }

        [RelayCommand]
        private void CancelPicking()
        {
            IsPicking = false;
        }

        [RelayCommand(AllowConcurrentExecutions = true)]
        private Task PickExerciseAsync(ExerciseRowViewModel exercise)
        {
            IsPicking = false;

            return RunAsync(async token =>
            {
                // The picker hides exercises already in the workout; a second tap on the same row must not add it twice.
                if (_isFinished || Exercises.Any(x => x.ExerciseId == exercise.Id))
                {
                    return;
                }

                var added = await SendAsync(
                    new AddPerformedExerciseSetCommand(
                        _workoutId,
                        exercise.Id,
                        AddedSets,
                        AddedReps,
                        AddedWeight),
                    token);

                await LoadCoreAsync(added.ExerciseSetId, token);

                var target = Exercises.FirstOrDefault(x => x.Id == added.ExerciseSetId);

                if (target is not null)
                {
                    ExerciseExpanded?.Invoke(this, target);
                }
            }, CancellationToken.None);
        }

        [RelayCommand(AllowConcurrentExecutions = true)]
        private Task IncreaseWeightAsync(WorkingSetViewModel workingSet) =>
            ChangeAsync(workingSet, weightDelta: _settings.WeightStep, repsDelta: 0, CancellationToken.None);

        [RelayCommand(AllowConcurrentExecutions = true)]
        private Task DecreaseWeightAsync(WorkingSetViewModel workingSet) =>
            ChangeAsync(workingSet, weightDelta: -_settings.WeightStep, repsDelta: 0, CancellationToken.None);

        [RelayCommand(AllowConcurrentExecutions = true)]
        private Task IncreaseRepsAsync(WorkingSetViewModel workingSet) =>
            ChangeAsync(workingSet, weightDelta: 0, repsDelta: 1, CancellationToken.None);

        [RelayCommand(AllowConcurrentExecutions = true)]
        private Task DecreaseRepsAsync(WorkingSetViewModel workingSet) =>
            ChangeAsync(workingSet, weightDelta: 0, repsDelta: -1, CancellationToken.None);

        [RelayCommand(AllowConcurrentExecutions = true)]
        private async Task EditWorkingSetAsync(WorkingSetViewModel workingSet)
        {
            await RunAsync(async token =>
            {
                if (_isFinished || !IsCurrent(workingSet))
                {
                    return;
                }

                try
                {
                    var (reps, weight) = Pending(workingSet);

                    if (reps == workingSet.Reps && Math.Abs(weight - workingSet.Weight) < double.Epsilon)
                    {
                        return;
                    }

                    if (await PersistAsync(workingSet, reps, weight, token))
                    {
                        Refresh();
                    }
                }
                finally
                {
                    workingSet.SyncInputs();
                }
            }, CancellationToken.None);
        }

        [RelayCommand(AllowConcurrentExecutions = true)]
        private Task ToggleWorkingSetAsync(WorkingSetViewModel workingSet)
        {
            return RunAsync(async token =>
            {
                if (_isFinished || !IsCurrent(workingSet))
                {
                    return;
                }

                if (workingSet.IsCompleted)
                {
                    await SendAsync(
                        new ResetWorkingSetCommand(_workoutId, workingSet.ExerciseSetId, workingSet.Index),
                        token);

                    workingSet.IsCompleted = false;
                }
                else
                {
                    var (reps, weight) = Pending(workingSet);

                    await SendAsync(
                        new CompleteWorkingSetCommand(
                            _workoutId,
                            workingSet.ExerciseSetId,
                            workingSet.Index,
                            reps,
                            weight),
                        token);

                    workingSet.Apply(reps, weight);
                    workingSet.IsCompleted = true;
                }

                Refresh();
            }, CancellationToken.None);
        }

        [RelayCommand(AllowConcurrentExecutions = true)]
        private Task AddWorkingSetAsync(WorkoutExerciseViewModel exercise)
        {
            return RunAsync(async token =>
            {
                if (_isFinished || Current(exercise) is not { } current)
                {
                    return;
                }

                await SendAsync(new AddPerformedWorkingSetCommand(_workoutId, current.Id), token);

                var last = current.WorkingSets.LastOrDefault();

                current.Add(new WorkingSetViewModel(
                    current.Id,
                    current.WorkingSets.Count,
                    new(last?.Reps ?? 10, last?.Weight ?? 0, false)));

                Refresh();
            }, CancellationToken.None);
        }

        [RelayCommand(AllowConcurrentExecutions = true)]
        private Task CompleteExerciseAsync(WorkoutExerciseViewModel exercise)
        {
            return RunAsync(async token =>
            {
                if (_isFinished || Current(exercise) is not { } current)
                {
                    return;
                }

                await SendAsync(new CompleteExerciseSetCommand(_workoutId, current.Id), token);

                foreach (var workingSet in current.WorkingSets)
                {
                    workingSet.IsCompleted = true;
                }

                Refresh();
            }, CancellationToken.None);
        }

        [RelayCommand]
        private Task CompleteWorkoutAsync(CancellationToken cancellationToken)
        {
            return RunAsync(async token =>
            {
                var pendingValues = new List<PerformedWorkingSetValue>();
                var pendingSets = new List<(WorkingSetViewModel WorkingSet, byte Reps, double Weight)>();

                foreach (var workingSet in Exercises.SelectMany(x => x.WorkingSets))
                {
                    var (reps, weight) = Pending(workingSet);

                    if (reps != workingSet.Reps || Math.Abs(weight - workingSet.Weight) >= double.Epsilon)
                    {
                        pendingSets.Add((workingSet, reps, weight));
                        pendingValues.Add(new PerformedWorkingSetValue(
                            workingSet.ExerciseSetId,
                            workingSet.Index,
                            reps,
                            weight));
                    }
                }

                await SendAsync(new CompleteWorkoutCommand(_workoutId, DateTimeOffset.UtcNow, pendingValues), token);

                _isFinished = true;

                foreach (var (workingSet, reps, weight) in pendingSets)
                {
                    workingSet.Apply(reps, weight);
                }

                _clock.Stop();

                await _navigator.GoToTodayAsync();
            }, cancellationToken);
        }

        [RelayCommand]
        private Task CancelWorkoutAsync(CancellationToken cancellationToken)
        {
            return RunAsync(async token =>
            {
                var confirmed = await _dialogs.ConfirmAsync(
                    AppText.CancelWorkoutTitle,
                    AppText.CancelWorkoutMessage,
                    AppText.DeleteAction);

                if (!confirmed)
                {
                    return;
                }

                await SendAsync(new DeleteWorkoutCommand(_workoutId), token);

                _isFinished = true;

                _clock.Stop();

                await _navigator.GoToTodayAsync();
            }, cancellationToken);
        }

        private Task ChangeAsync(
            WorkingSetViewModel workingSet,
            double weightDelta,
            int repsDelta,
            CancellationToken cancellationToken)
        {
            return RunAsync(async token =>
            {
                if (_isFinished || !IsCurrent(workingSet))
                {
                    return;
                }

                var (pendingReps, pendingWeight) = Pending(workingSet);

                var weight = Math.Round(Math.Clamp(pendingWeight + weightDelta, 0, MaximumWeight), 2);
                var reps = (byte)Math.Clamp(pendingReps + repsDelta, MinimumReps, MaximumReps);

                if (await PersistAsync(workingSet, reps, weight, token))
                {
                    Refresh();
                }
                else
                {
                    workingSet.SyncInputs();
                }
            }, cancellationToken);
        }

        // An item captured at tap time can be stale when its queued operation runs: a reload replaces every item,
        // and a removed set keeps its old Index. Exercise set ids are stable, so an exercise resolves by id; a set
        // must still be in its exercise, otherwise its Index may now point at another set.
        private WorkoutExerciseViewModel? Current(WorkoutExerciseViewModel exercise) =>
            Exercises.FirstOrDefault(x => x.Id == exercise.Id);

        private bool IsCurrent(WorkingSetViewModel workingSet) =>
            Exercises.FirstOrDefault(x => x.Id == workingSet.ExerciseSetId)?.WorkingSets.Contains(workingSet) == true;

        private (byte Reps, double Weight) Pending(WorkingSetViewModel workingSet)
        {
            return (
                NumberInput.Reps(workingSet.RepsText, workingSet.Reps, MinimumReps, MaximumReps),
                NumberInput.Weight(workingSet.WeightText, workingSet.Weight, MaximumWeight));
        }

        private async Task<bool> PersistAsync(
            WorkingSetViewModel workingSet,
            byte reps,
            double weight,
            CancellationToken cancellationToken)
        {
            if (reps == workingSet.Reps && Math.Abs(weight - workingSet.Weight) < double.Epsilon)
            {
                return false;
            }

            await SendAsync(
                new UpdatePerformedWorkingSetCommand(
                    _workoutId,
                    workingSet.ExerciseSetId,
                    workingSet.Index,
                    reps,
                    weight),
                cancellationToken);

            workingSet.Apply(reps, weight);

            return true;
        }

        private void Refresh()
        {
            RefreshOrder();

            var workingSets = Exercises.SelectMany(x => x.WorkingSets).ToList();
            var completed = workingSets.Count(x => x.IsCompleted);

            Progress = workingSets.Count == 0 ? 0 : (double)completed / workingSets.Count;
            IsCompleted = workingSets.Count > 0 && completed == workingSets.Count;
            ProgressText = $"{completed} / {workingSets.Count} подходов";
            VolumeText = VolumeConverter.ToText(workingSets.Sum(x => x.Volume));
            CompleteText = $"Завершить ({completed}/{workingSets.Count})";
        }

        private void OnClockTicked(object? sender, EventArgs e)
        {
            if (_workout is null)
            {
                return;
            }

            var elapsed = _workout.ElapsedAt(DateTimeOffset.UtcNow);

            ElapsedText = elapsed.TotalHours >= 1
                ? $"{(int)elapsed.TotalHours}:{elapsed.Minutes:00}:{elapsed.Seconds:00}"
                : $"{elapsed.Minutes}:{elapsed.Seconds:00}";
        }
    }
}
