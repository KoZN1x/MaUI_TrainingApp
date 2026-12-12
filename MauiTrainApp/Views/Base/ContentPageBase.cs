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
