using MauiTrainApp.Core.ExceptionHandler.Interfaces;
using MauiTrainApp.Domain.Exceptions;

namespace MauiTrainApp.Application.ExceptionHandler;

internal sealed class DomainExceptionHandler : IExceptionHandler
{
    public bool CanHandle(Exception exception)
    {
        return exception is InvariantException or ArgumentException;
    }

    public AppException Handle(Exception exception)
    {
        return new ValidationException(exception.Message, exception);
    }
}
