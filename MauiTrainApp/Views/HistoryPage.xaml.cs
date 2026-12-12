using MauiTrainApp.Controls;
using MauiTrainApp.ViewModels;
using MauiTrainApp.ViewModels.Items;
using MauiTrainApp.Views.Base;

namespace MauiTrainApp.Views;

public partial class HistoryPage : ContentPageBase
{
    private readonly HistoryViewModel _viewModel;

    public HistoryPage(HistoryViewModel viewModel)
        : base(viewModel)
    {
        _viewModel = viewModel;

        InitializeComponent();
    }

    private void OnWorkoutSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (TakeSelection<WorkoutRowViewModel>(sender, e) is { } workout)
        {
            _viewModel.OpenWorkoutCommand.Execute(workout);
        }
    }

    private void OnWorkoutTapped(object? sender, CardTappedEventArgs e)
    {
        if (e.Item is WorkoutRowViewModel workout)
        {
            _viewModel.OpenWorkoutCommand.Execute(workout);
        }
    }
}
