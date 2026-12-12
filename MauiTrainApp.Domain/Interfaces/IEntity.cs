namespace MauiTrainApp.Domain.Interfaces;

public interface IEntity
{
    Guid Id { get; }
    DateTimeOffset CreatedAt { get; }
    DateTimeOffset? UpdatedAt { get; }

    void SetUpdatedTime(DateTimeOffset? updatedAt = null);
}
