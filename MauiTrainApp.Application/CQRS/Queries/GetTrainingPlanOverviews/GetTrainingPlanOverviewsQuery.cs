using MauiTrainApp.Core.CQRS;
using MauiTrainApp.Core.CQRS.Interfaces;

namespace MauiTrainApp.Application.CQRS.Queries.GetTrainingPlanOverviews;

public sealed record GetTrainingPlanOverviewsQuery : IQuery<GetTrainingPlanOverviewsResult>;
