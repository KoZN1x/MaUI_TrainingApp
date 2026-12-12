namespace MauiTrainApp.Domain.Exceptions;

public sealed class ValidationException : AppException
{
    public ValidationException(InvariantException inner)
        : base(inner.Code, inner.Arguments, inner)
    {
    }
}
