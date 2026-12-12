using MauiTrainApp.Navigation.Interfaces;
using MauiTrainApp.ViewModels.Base;

namespace MauiTrainApp.Views.Base;

public abstract class ContentPageBase : ContentPage, IQueryAttributable
{
    private readonly ViewModelBase _viewModel;

    protected ContentPageBase(ViewModelBase viewModel)
    {
        _viewModel = viewModel;

        BindingContext = viewModel;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (_viewModel is INavigationParameterReceiver receiver)
        {
            receiver.ApplyParameters(query);
        }
    }

    // A virtualized list opens a row through its own selection instead of a tap gesture bound to
    // the page view model, which a recycled row would have to resolve again. The selection is
    // cleared at once, so the same row opens again on the next tap.
    protected static T? TakeSelection<T>(object? sender, SelectionChangedEventArgs e)
        where T : class
    {
        if (sender is not SelectableItemsView list || e.CurrentSelection.FirstOrDefault() is not T item)
        {
            return null;
        }

        list.SelectedItem = null;

        return item;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await _viewModel.AppearingAsync();
    }

    protected override async void OnDisappearing()
    {
        base.OnDisappearing();

        await _viewModel.DisappearingAsync();
    }
}
