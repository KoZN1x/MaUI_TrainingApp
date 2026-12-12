using MauiTrainApp.Domain.Exceptions;
using MauiTrainApp.ExceptionHandler.Interfaces;

namespace MauiTrainApp.Tests.Presentation.Fakes;

public sealed class RecordingExceptionPresenter : IExceptionPresenter
{
    public List<AppException> Presented { get; } = [];

    public Task PresentAsync(AppException exception)
    {
        lock (Presented)
        {
            Presented.Add(exception);
        }

        return Task.CompletedTask;
    }
}
