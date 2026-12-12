using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiTrainApp.Application.CQRS.Commands.StartWorkoutFromPlan;
using MauiTrainApp.Application.CQRS.Queries.GetNextTrainingPlan;
using MauiTrainApp.Application.CQRS.Queries.GetTrainingPlanOverviews;
using MauiTrainApp.Navigation.Interfaces;
using MauiTrainApp.Startup;
using MauiTrainApp.ViewModels.Base;
using MauiTrainApp.ViewModels.Items;

namespace MauiTrainApp.ViewModels
{
    public sealed partial class TrainingPlansViewModel : ViewModelBase
    {
        private readonly AppStartup _startup;
        private readonly INavigator _navigator;

        [ObservableProperty]
        private bool _isEmpty;

        public TrainingPlansViewModel(
            ViewModelServices services,
            AppStartup startup,
            INavigator navigator)
            : base(services)
        {
            _startup = startup;
            _navigator = navigator;
        }

        public ObservableCollection<TrainingPlanRowViewModel> TrainingPlans { get; } = [];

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

                var plansTask = QueryAsync(new GetTrainingPlanOverviewsQuery(), token);
                var nextTask = QueryAsync(new GetNextTrainingPlanQuery(Today), token);

                await Task.WhenAll(plansTask, nextTask);

                var plans = await plansTask;
                var next = await nextTask;

                TrainingPlans.Clear();

                foreach (var plan in plans.TrainingPlans)
                {
                    TrainingPlans.Add(TrainingPlanRowViewModel.From(
                        plan,
                        plan.Id == next.TrainingPlan?.Id));
                }

                IsEmpty = TrainingPlans.Count == 0;
                MarkLoaded(stamp);
            }, cancellationToken);
        }

        [RelayCommand]
        private Task StartWorkoutAsync(TrainingPlanRowViewModel trainingPlan, CancellationToken cancellationToken)
        {
            return RunAsync(async token =>
            {
                var started = await SendAsync(
                    new StartWorkoutFromPlanCommand(trainingPlan.Id, Today),
                    token);

                await _navigator.GoToWorkoutAsync(started.WorkoutId);
            }, cancellationToken);
        }

        [RelayCommand]
        private Task EditPlanAsync(TrainingPlanRowViewModel trainingPlan)
        {
            return _navigator.GoToPlanEditorAsync(trainingPlan.Id);
        }

        [RelayCommand]
        private Task CreatePlanAsync()
        {
            return _navigator.GoToPlanEditorAsync();
        }

        [RelayCommand]
        private Task OpenExercisesAsync()
        {
            return _navigator.GoToExercisesAsync();
        }
    }
}
