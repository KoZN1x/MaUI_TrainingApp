using MauiTrainApp.ViewModels;
using MauiTrainApp.ViewModels.Items;
using MauiTrainApp.Views.Base;
using Microsoft.Maui.Controls;

namespace MauiTrainApp.Views
{
    public partial class PlanEditorPage : ContentPageBase
    {
        private PlannedExerciseViewModel? _dragged;

        public PlanEditorPage(PlanEditorViewModel viewModel)
            : base(viewModel)
        {
            InitializeComponent();
        }

        private void OnExerciseDragStarting(object? sender, DragStartingEventArgs e)
        {
            if (sender is Element { BindingContext: PlannedExerciseViewModel exercise })
            {
                _dragged = exercise;
            }
        }

        private async void OnExerciseDrop(object? sender, DropEventArgs e)
        {
            if (_dragged is null
                || sender is not Element { BindingContext: PlannedExerciseViewModel target }
                || BindingContext is not PlanEditorViewModel viewModel
                || ReferenceEquals(_dragged, target))
            {
                return;
            }

            var dragged = _dragged;

            _dragged = null;

            await viewModel.DropExerciseAsync(dragged, target);
        }

        private void OnPlannedEntryCompleted(object? sender, EventArgs e)
        {
            Commit(sender);
        }

        private void OnPlannedEntryUnfocused(object? sender, FocusEventArgs e)
        {
            Commit(sender);
        }

        private void Commit(object? sender)
        {
            if (sender is Entry { BindingContext: PlannedExerciseViewModel exercise }
                && BindingContext is PlanEditorViewModel viewModel)
            {
                viewModel.EditPlannedExerciseCommand.Execute(exercise);
            }
        }
    }
}
