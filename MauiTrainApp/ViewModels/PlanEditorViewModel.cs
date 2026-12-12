using MauiTrainApp.Localization;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiTrainApp.Application.CQRS.Commands.AddPlannedExerciseSet;
using MauiTrainApp.Application.CQRS.Commands.CreateTrainingPlan;
using MauiTrainApp.Application.CQRS.Commands.DeleteTrainingPlan;
using MauiTrainApp.Application.CQRS.Commands.MovePlannedExerciseSet;
using MauiTrainApp.Application.CQRS.Commands.RemovePlannedExerciseSet;
using MauiTrainApp.Application.CQRS.Commands.RenameTrainingPlan;
using MauiTrainApp.Application.CQRS.Commands.SetTrainingPlanSchedule;
using MauiTrainApp.Application.CQRS.Commands.UpdatePlannedExerciseSet;
using MauiTrainApp.Application.CQRS.Queries.GetExercises;
using MauiTrainApp.Application.CQRS.Queries.GetTrainingPlanDetails;
using MauiTrainApp.Domain.ValueObjects;
using MauiTrainApp.Formatting;
using MauiTrainApp.Navigation;
using MauiTrainApp.Navigation.Interfaces;
using MauiTrainApp.Services.Interfaces;
using MauiTrainApp.ViewModels.Base;
using MauiTrainApp.ViewModels.Items;
using Microsoft.Maui.Controls;

namespace MauiTrainApp.ViewModels
{
    public sealed partial class PlanEditorViewModel : ViewModelBase, IQueryAttributable
    {
        private const int DefaultSets = 3;
        private const byte DefaultReps = 10;
        private const double DefaultWeight = 20;
        private const byte MinimumReps = 1;
        private const byte MaximumReps = 100;
        private const int MinimumSets = 1;
        private const int MaximumSets = 20;
        private const double MaximumWeight = 1000;

        private readonly INavigator _navigator;
        private readonly IDialogService _dialogs;
        private readonly IAppSettings _settings;

        private Guid? _trainingPlanId;
        private string _savedName = string.Empty;
        private List<ExerciseRowViewModel> _allExercises = [];

        [ObservableProperty]
        private string _name = string.Empty;

        [ObservableProperty]
        private string _summaryText = string.Empty;

        [ObservableProperty]
        private string _scheduleText = string.Empty;

        [ObservableProperty]
        private string _saveText = "Создать план";

        [ObservableProperty]
        private bool _isExisting;

        [ObservableProperty]
        private bool _isPicking;

        [ObservableProperty]
        private bool _isEmpty = true;

        public PlanEditorViewModel(
            ViewModelServices services,
            INavigator navigator,
            IDialogService dialogs,
            IAppSettings settings)
            : base(services)
        {
            _navigator = navigator;
            _dialogs = dialogs;
            _settings = settings;
        }

        public ObservableCollection<PlannedExerciseViewModel> Exercises { get; } = [];

        public ObservableCollection<ScheduleDayViewModel> Schedule { get; } = [];

        public ObservableCollection<ExerciseRowViewModel> PickerExercises { get; } = [];

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue(AppRoutes.TrainingPlanIdParameter, out var value) && value is Guid trainingPlanId)
            {
                _trainingPlanId = trainingPlanId;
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
                _allExercises = [.. (await QueryAsync(new GetExercisesQuery(WithBestResults: false), token))
                    .Exercises
                    .Select(ExerciseRowViewModel.From)];

                IsExisting = _trainingPlanId is not null;
                SaveText = IsExisting ? "Сохранить" : "Создать план";

                Exercises.Clear();

                var schedule = WeekSchedule.Empty;

                if (_trainingPlanId is { } trainingPlanId)
                {
                    var details = (await QueryAsync(new GetTrainingPlanDetailsQuery(trainingPlanId), token))
                        .TrainingPlan;

                    if (details is not null)
                    {
                        Name = details.Name;
                        _savedName = details.Name;
                        schedule = details.Schedule;

                        foreach (var exerciseSet in details.ExerciseSets)
                        {
                            Exercises.Add(PlannedExerciseViewModel.From(exerciseSet));
                        }
                    }
                }

                ApplySchedule(schedule);

                Refresh();
            }, cancellationToken);
        }

        [RelayCommand]
        private void StartPicking()
        {
            var picked = Exercises.Select(x => x.ExerciseId).ToHashSet();

            PickerExercises.Clear();

            foreach (var exercise in _allExercises.Where(x => !picked.Contains(x.Id)))
            {
                PickerExercises.Add(exercise);
            }

            IsPicking = true;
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
                // The picker hides exercises already in the plan; a second tap on the same row must not add it twice.
                if (Exercises.Any(x => x.ExerciseId == exercise.Id))
                {
                    return;
                }

                if (_trainingPlanId is { } trainingPlanId)
                {
                    var added = await SendAsync(
                        new AddPlannedExerciseSetCommand(
                            trainingPlanId,
                            exercise.Id,
                            DefaultSets,
                            DefaultReps,
                            DefaultWeight),
                        token);

                    Exercises.Add(new PlannedExerciseViewModel(
                        exercise.Id,
                        exercise.Name,
                        added.ExerciseSetId,
                        DefaultSets,
                        DefaultReps,
                        DefaultWeight));
                }
                else
                {
                    Exercises.Add(new PlannedExerciseViewModel(
                        exercise.Id,
                        exercise.Name,
                        null,
                        DefaultSets,
                        DefaultReps,
                        DefaultWeight));
                }

                Refresh();
            }, CancellationToken.None);
        }

        [RelayCommand(AllowConcurrentExecutions = true)]
        private Task RemoveExerciseAsync(PlannedExerciseViewModel exercise)
        {
            return RunAsync(async token =>
            {
                if (!Exercises.Contains(exercise))
                {
                    return;
                }

                if (_trainingPlanId is { } trainingPlanId && exercise.ExerciseSetId is { } exerciseSetId)
                {
                    await SendAsync(new RemovePlannedExerciseSetCommand(trainingPlanId, exerciseSetId), token);
                }

                Exercises.Remove(exercise);

                Refresh();
            }, CancellationToken.None);
        }

        [RelayCommand(AllowConcurrentExecutions = true)]
        private Task IncreaseSetsAsync(PlannedExerciseViewModel exercise) =>
            ChangeAsync(exercise, setsDelta: 1, repsDelta: 0, weightDelta: 0, CancellationToken.None);

        [RelayCommand(AllowConcurrentExecutions = true)]
        private Task DecreaseSetsAsync(PlannedExerciseViewModel exercise) =>
            ChangeAsync(exercise, setsDelta: -1, repsDelta: 0, weightDelta: 0, CancellationToken.None);

        [RelayCommand(AllowConcurrentExecutions = true)]
        private Task IncreaseRepsAsync(PlannedExerciseViewModel exercise) =>
            ChangeAsync(exercise, setsDelta: 0, repsDelta: 1, weightDelta: 0, CancellationToken.None);

        [RelayCommand(AllowConcurrentExecutions = true)]
        private Task DecreaseRepsAsync(PlannedExerciseViewModel exercise) =>
            ChangeAsync(exercise, setsDelta: 0, repsDelta: -1, weightDelta: 0, CancellationToken.None);

        [RelayCommand(AllowConcurrentExecutions = true)]
        private Task IncreaseWeightAsync(PlannedExerciseViewModel exercise) =>
            ChangeAsync(exercise, setsDelta: 0, repsDelta: 0, _settings.WeightStep, CancellationToken.None);

        [RelayCommand(AllowConcurrentExecutions = true)]
        private Task DecreaseWeightAsync(PlannedExerciseViewModel exercise) =>
            ChangeAsync(exercise, setsDelta: 0, repsDelta: 0, -_settings.WeightStep, CancellationToken.None);

        [RelayCommand(AllowConcurrentExecutions = true)]
        private Task MoveExerciseUpAsync(PlannedExerciseViewModel exercise) =>
            MoveToAsync(exercise, () => Exercises.IndexOf(exercise) - 1, CancellationToken.None);

        [RelayCommand(AllowConcurrentExecutions = true)]
        private Task MoveExerciseDownAsync(PlannedExerciseViewModel exercise) =>
            MoveToAsync(exercise, () => Exercises.IndexOf(exercise) + 1, CancellationToken.None);

        [RelayCommand(AllowConcurrentExecutions = true)]
        private Task ToggleScheduleDayAsync(ScheduleDayViewModel day)
        {
            return RunAsync(async token =>
            {
                if (!Schedule.Contains(day))
                {
                    return;
                }

                IReadOnlyCollection<DayOfWeek> days =
                    [.. Schedule.Where(x => x.IsSelected ^ ReferenceEquals(x, day)).Select(x => x.Day)];

                if (_trainingPlanId is { } trainingPlanId)
                {
                    await SendAsync(new SetTrainingPlanScheduleCommand(trainingPlanId, days), token);
                }

                day.IsSelected = !day.IsSelected;

                RefreshScheduleText();
            }, CancellationToken.None);
        }

        [RelayCommand(AllowConcurrentExecutions = true)]
        private async Task EditPlannedExerciseAsync(
            PlannedExerciseViewModel exercise)
        {
            await RunAsync(async token =>
            {
                if (!Exercises.Contains(exercise))
                {
                    return;
                }

                try
                {
                    var (sets, reps, weight) = Pending(exercise);

                    if (sets == exercise.Sets
                        && reps == exercise.Reps
                        && Math.Abs(weight - exercise.Weight) < double.Epsilon)
                    {
                        return;
                    }

                    if (await PersistAsync(exercise, sets, reps, weight, token))
                    {
                        Refresh();
                    }
                }
                finally
                {
                    exercise.SyncInputs();
                }
            }, CancellationToken.None);
        }

        [RelayCommand]
        private Task SaveAsync(CancellationToken cancellationToken)
        {
            return RunAsync(async token =>
            {
                foreach (var exercise in Exercises.ToList())
                {
                    var (sets, reps, weight) = Pending(exercise);

                    await PersistAsync(exercise, sets, reps, weight, token);
                }

                if (_trainingPlanId is { } trainingPlanId)
                {
                    if (Name.Trim() != _savedName)
                    {
                        await SendAsync(new RenameTrainingPlanCommand(trainingPlanId, Name.Trim()), token);

                        _savedName = Name.Trim();
                    }
                }
                else
                {
                    await SendAsync(
                        new CreateTrainingPlanCommand(
                            Name.Trim(),
                            [.. Exercises.Select(ToPlanned)],
                            SelectedDays()),
                        token);
                }

                await _navigator.GoToTrainingPlansAsync();
            }, cancellationToken);
        }

        [RelayCommand]
        private Task DeleteAsync(CancellationToken cancellationToken)
        {
            return RunAsync(async token =>
            {
                if (_trainingPlanId is not { } trainingPlanId)
                {
                    return;
                }

                var confirmed = await _dialogs.ConfirmAsync(
                    AppText.DeletePlanTitle,
                    AppText.DeletePlanMessage,
                    AppText.DeleteAction);

                if (!confirmed)
                {
                    return;
                }

                await SendAsync(new DeleteTrainingPlanCommand(trainingPlanId), token);

                await _navigator.GoToTrainingPlansAsync();
            }, cancellationToken);
        }

        private Task ChangeAsync(
            PlannedExerciseViewModel exercise,
            int setsDelta,
            int repsDelta,
            double weightDelta,
            CancellationToken cancellationToken)
        {
            return RunAsync(async token =>
            {
                // A removed or reloaded item must not be written: the server no longer knows its exercise set.
                if (!Exercises.Contains(exercise))
                {
                    return;
                }

                var (pendingSets, pendingReps, pendingWeight) = Pending(exercise);

                var sets = Math.Clamp(pendingSets + setsDelta, MinimumSets, MaximumSets);
                var reps = (byte)Math.Clamp(pendingReps + repsDelta, MinimumReps, MaximumReps);
                var weight = Math.Round(Math.Clamp(pendingWeight + weightDelta, 0, MaximumWeight), 2);

                if (await PersistAsync(exercise, sets, reps, weight, token))
                {
                    Refresh();
                }
                else
                {
                    exercise.SyncInputs();
                }
            }, cancellationToken);
        }

        private (int Sets, byte Reps, double Weight) Pending(PlannedExerciseViewModel exercise)
        {
            return (
                NumberInput.Sets(exercise.SetsText, exercise.Sets, MinimumSets, MaximumSets),
                NumberInput.Reps(exercise.RepsText, exercise.Reps, MinimumReps, MaximumReps),
                NumberInput.Weight(exercise.WeightText, exercise.Weight, MaximumWeight));
        }

        private async Task<bool> PersistAsync(
            PlannedExerciseViewModel exercise,
            int sets,
            byte reps,
            double weight,
            CancellationToken cancellationToken)
        {
            if (sets == exercise.Sets
                && reps == exercise.Reps
                && Math.Abs(weight - exercise.Weight) < double.Epsilon)
            {
                return false;
            }

            if (_trainingPlanId is { } trainingPlanId && exercise.ExerciseSetId is { } exerciseSetId)
            {
                await SendAsync(
                    new UpdatePlannedExerciseSetCommand(trainingPlanId, exerciseSetId, sets, reps, weight),
                    cancellationToken);
            }

            exercise.Apply(sets, reps, weight);

            return true;
        }

        public Task DropExerciseAsync(PlannedExerciseViewModel dragged, PlannedExerciseViewModel target) =>
            MoveToAsync(dragged, () => Exercises.IndexOf(target), CancellationToken.None);

        private Task MoveToAsync(
            PlannedExerciseViewModel exercise,
            Func<int> targetIndex,
            CancellationToken cancellationToken)
        {
            return RunAsync(async token =>
            {
                var index = Exercises.IndexOf(exercise);
                var newIndex = targetIndex();

                if (index < 0 || newIndex < 0 || newIndex >= Exercises.Count || index == newIndex)
                {
                    return;
                }

                if (_trainingPlanId is { } trainingPlanId && exercise.ExerciseSetId is { } exerciseSetId)
                {
                    await SendAsync(
                        new MovePlannedExerciseSetCommand(trainingPlanId, exerciseSetId, newIndex),
                        token);
                }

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

        private void ApplySchedule(WeekSchedule schedule)
        {
            Schedule.Clear();

            foreach (var day in WeekDays.Ordered)
            {
                Schedule.Add(new ScheduleDayViewModel(day, schedule.Contains(day)));
            }

            RefreshScheduleText();
        }

        private void RefreshScheduleText()
        {
            ScheduleText = Schedule.Any(x => x.IsSelected)
                ? WeekDays.Describe(WeekSchedule.From(SelectedDays()))
                : "Без расписания — план предлагается по очереди";
        }

        private IReadOnlyCollection<DayOfWeek> SelectedDays() =>
            [.. Schedule.Where(x => x.IsSelected).Select(x => x.Day)];

        private void Refresh()
        {
            RefreshOrder();

            IsEmpty = Exercises.Count == 0;

            SummaryText = IsEmpty
                ? "Добавьте упражнения, чтобы по плану можно было тренироваться"
                : $"{RussianPlural.Exercises(Exercises.Count)} · {RussianPlural.WorkingSets(Exercises.Sum(x => x.Sets))}";
        }

        private static PlannedExerciseSet ToPlanned(PlannedExerciseViewModel exercise) =>
            new(
                exercise.ExerciseId,
                [.. Enumerable.Repeat(new PlannedWorkingSet(exercise.Reps, exercise.Weight), exercise.Sets)]);
    }
}
