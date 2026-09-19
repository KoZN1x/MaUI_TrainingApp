using MauiTrainApp.ViewModels;
using MauiTrainApp.ViewModels.Items;
using MauiTrainApp.Views.Base;
using Microsoft.Maui.Controls;

namespace MauiTrainApp.Views
{
    public partial class WorkoutPage : ContentPageBase
    {
        private const int ExpandSettleMilliseconds = 120;

        private WorkoutExerciseViewModel? _dragged;

        public WorkoutPage(WorkoutViewModel viewModel)
            : base(viewModel)
        {
            InitializeComponent();

            viewModel.ExerciseExpanded += OnExerciseExpanded;
        }

        private void OnWorkingSetEntryCompleted(object? sender, EventArgs e)
        {
            Commit(sender);
        }

        private void OnWorkingSetEntryUnfocused(object? sender, FocusEventArgs e)
        {
            Commit(sender);
        }

        private void Commit(object? sender)
        {
            if (sender is Entry { BindingContext: WorkingSetViewModel workingSet }
                && BindingContext is WorkoutViewModel viewModel)
            {
                viewModel.EditWorkingSetCommand.Execute(workingSet);
            }
        }

        private void OnExerciseDragStarting(object? sender, DragStartingEventArgs e)
        {
            if (sender is Element { BindingContext: WorkoutExerciseViewModel exercise })
            {
                _dragged = exercise;
            }
        }

        private async void OnExerciseDrop(object? sender, DropEventArgs e)
        {
            if (_dragged is null
                || sender is not Element { BindingContext: WorkoutExerciseViewModel target }
                || BindingContext is not WorkoutViewModel viewModel
                || ReferenceEquals(_dragged, target))
            {
                return;
            }

            var dragged = _dragged;

            _dragged = null;

            await viewModel.DropExerciseAsync(dragged, target);
        }

        private async void OnExerciseExpanded(object? sender, WorkoutExerciseViewModel exercise)
        {
            var card = ExercisesLayout.Children
                .OfType<VisualElement>()
                .FirstOrDefault(x => ReferenceEquals(x.BindingContext, exercise));

            if (card is null)
            {
                return;
            }

            await Task.Delay(ExpandSettleMilliseconds);

            try
            {
                await ExercisesScroll.ScrollToAsync(card, ScrollToPosition.Start, true);
            }
            catch (Exception)
            {
            }
        }
    }
}
