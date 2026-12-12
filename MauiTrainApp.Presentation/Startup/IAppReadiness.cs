namespace MauiTrainApp.Startup;

public interface IAppReadiness
{
    Task EnsureReadyAsync();
}
