namespace MauiTrainApp.Navigation.Interfaces;

public interface INavigationParameterReceiver
{
    void ApplyParameters(IDictionary<string, object> parameters);
}
