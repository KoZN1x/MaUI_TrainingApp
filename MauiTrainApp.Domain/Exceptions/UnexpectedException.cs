namespace MauiTrainApp.Domain.Exceptions;

public sealed class UnexpectedException : AppException
{
    public UnexpectedException(Exception inner)
        : base(ErrorCodes.Unexpected, [], inner, inner.Message)
    {
    }
}
