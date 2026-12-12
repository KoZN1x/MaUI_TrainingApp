using MauiTrainApp.Domain.ReadModels;

namespace MauiTrainApp.Domain.Interfaces;

public interface ITrainingPlanReadRepository
    : IReadRepository<TrainingPlanListItemReadModel, TrainingPlanDetailsReadModel>
{
    Task<IReadOnlyCollection<TrainingPlanDetailsReadModel>> GetAllDetailsAsync(
        CancellationToken cancellationToken = default);
}
