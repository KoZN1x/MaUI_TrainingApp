namespace MauiTrainApp.Domain.Exceptions;

public sealed class NotFoundException : AppException
{
    private NotFoundException(IReadOnlyList<object?> arguments)
        : base(ErrorCodes.NotFound, arguments)
    {
    }

    public static NotFoundException For<TEntity>(Guid id) =>
        new([typeof(TEntity).Name, id]);
}
