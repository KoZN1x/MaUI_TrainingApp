using MauiTrainApp.Startup;

namespace MauiTrainApp.Tests.Presentation.Fakes;

public sealed class ReadyAppReadiness : IAppReadiness
{
    public Task EnsureReadyAsync() => Task.CompletedTask;
}
