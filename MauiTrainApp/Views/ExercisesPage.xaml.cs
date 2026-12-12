using MauiTrainApp.Controls;
using MauiTrainApp.ViewModels;
using MauiTrainApp.ViewModels.Items;
using MauiTrainApp.Views.Base;

namespace MauiTrainApp.Views;

public partial class ExercisesPage : ContentPageBase
{
    private readonly ExercisesViewModel _viewModel;

    public ExercisesPage(ExercisesViewModel viewModel)
        : base(viewModel)
    {
        _viewModel = viewModel;

        InitializeComponent();
    }

    private void OnExerciseSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (TakeSelection<ExerciseRowViewModel>(sender, e) is { } exercise)
        {
            _viewModel.OpenExerciseCommand.Execute(exercise);
        }
    }

    private void OnExerciseTapped(object? sender, CardTappedEventArgs e)
    {
        if (e.Item is ExerciseRowViewModel exercise)
        {
            _viewModel.OpenExerciseCommand.Execute(exercise);
        }
    }
}
