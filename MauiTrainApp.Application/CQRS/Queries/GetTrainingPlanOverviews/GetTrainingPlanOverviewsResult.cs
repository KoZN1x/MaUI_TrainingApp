using MauiTrainApp.Domain.ReadModels;

namespace MauiTrainApp.Application.CQRS.Queries.GetTrainingPlanOverviews;

public sealed record GetTrainingPlanOverviewsResult(IReadOnlyCollection<TrainingPlanDetailsReadModel> TrainingPlans);
