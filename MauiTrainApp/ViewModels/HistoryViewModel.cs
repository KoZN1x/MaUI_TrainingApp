using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiTrainApp.Application.CQRS.Queries.GetWorkouts;
using MauiTrainApp.Converters;
using MauiTrainApp.Domain.ReadModels;
using MauiTrainApp.Formatting;
using MauiTrainApp.Navigation.Interfaces;
using MauiTrainApp.Services.Interfaces;
using MauiTrainApp.Startup;
using MauiTrainApp.ViewModels.Base;
using MauiTrainApp.ViewModels.Items;

namespace MauiTrainApp.ViewModels
{
    public sealed partial class HistoryViewModel : ViewModelBase
    {
        private readonly AppStartup _startup;
        private readonly INavigator _navigator;
        private readonly IBackupService _backups;

        [ObservableProperty]
        private string _workoutCountText = "0";

        [ObservableProperty]
        private string _volumeText = "0 кг";

        [ObservableProperty]
        private string _averageDurationText = "—";

        [ObservableProperty]
        private bool _isEmpty;

        [ObservableProperty]
        private IReadOnlyList<WorkoutMonthViewModel> _months = [];

        public HistoryViewModel(
            ViewModelServices services,
            AppStartup startup,
            INavigator navigator,
            IBackupService backups)
            : base(services)
        {
            _startup = startup;
            _navigator = navigator;
            _backups = backups;
        }

        public override Task AppearingAsync(CancellationToken cancellationToken = default)
        {
            return IsStale ? LoadCommand.ExecuteAsync(null) : Task.CompletedTask;
        }

        [RelayCommand]
        private Task LoadAsync(CancellationToken cancellationToken)
        {
            return RunAsync(async token =>
            {
                var stamp = CaptureStamp();

                await _startup.EnsureReadyAsync();

                var workouts = (await QueryAsync(new GetWorkoutsQuery(), token)).Workouts;

                ApplyTiles(workouts);
                ApplyMonths(workouts);

                IsEmpty = workouts.Count == 0;
                MarkLoaded(stamp);
            }, cancellationToken);
        }

        [RelayCommand]
        private Task SaveBackupAsync(CancellationToken cancellationToken)
        {
            return RunAsync(token => _backups.ShareAsync(token), cancellationToken);
        }

        [RelayCommand]
        private Task OpenWorkoutAsync(WorkoutRowViewModel workout)
        {
            return _navigator.GoToWorkoutDetailsAsync(workout.Id);
        }

        private void ApplyTiles(IReadOnlyCollection<WorkoutListItemReadModel> workouts)
        {
            var durations = workouts.Where(x => x.Duration is { } duration && duration > TimeSpan.Zero).ToList();

            WorkoutCountText = $"{workouts.Count}";
            VolumeText = VolumeConverter.ToText(workouts.Sum(x => x.TotalVolume));
            AverageDurationText = durations.Count == 0
                ? "—"
                : DurationConverter.ToText(TimeSpan.FromSeconds(durations.Average(x => x.Duration!.Value.TotalSeconds)));
        }

        private void ApplyMonths(IReadOnlyCollection<WorkoutListItemReadModel> workouts)
        {
            var months = workouts
                .OrderByDescending(x => x.WorkoutDay)
                .GroupBy(x => new DateOnly(x.WorkoutDay.Year, x.WorkoutDay.Month, 1));

            var result = new List<WorkoutMonthViewModel>();

            foreach (var month in months)
            {
                var rows = month.Select(WorkoutRowViewModel.From).ToList();

                result.Add(new WorkoutMonthViewModel(
                    WorkoutDayConverter.ToMonthText(month.Key),
                    $"{RussianPlural.Workouts(rows.Count)} · {VolumeConverter.ToText(month.Sum(x => x.TotalVolume))}",
                    rows));
            }

            Months = result;
        }
    }
}
