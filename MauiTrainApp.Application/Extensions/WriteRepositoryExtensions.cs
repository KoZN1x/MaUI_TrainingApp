using MauiTrainApp.Domain.Exceptions;
using MauiTrainApp.Domain.Interfaces;

namespace MauiTrainApp.Application.Extensions;

internal static class WriteRepositoryExtensions
{
    public static async Task<TEntity> GetRequiredAsync<TEntity>(
        this IWriteRepository<TEntity> repository,
        Guid id,
        CancellationToken cancellationToken = default)
        where TEntity : class, IEntity
    {
        return await repository.GetByIdAsync(id, cancellationToken)
            ?? throw NotFoundException.For<TEntity>(id);
    }
}
