using MauiTrainApp.Core.CQRS;
using MauiTrainApp.Core.CQRS.Interfaces;
using MauiTrainApp.Domain.Interfaces;

namespace MauiTrainApp.Application.CQRS.Queries.GetTrainingPlanOverviews;

internal sealed class GetTrainingPlanOverviewsQueryHandler
    : IQueryHandler<GetTrainingPlanOverviewsQuery, GetTrainingPlanOverviewsResult>
{
    private readonly ITrainingPlanReadRepository _trainingPlans;

    public GetTrainingPlanOverviewsQueryHandler(ITrainingPlanReadRepository trainingPlans)
    {
        _trainingPlans = trainingPlans;
    }

    public async Task<GetTrainingPlanOverviewsResult> HandleAsync(
        GetTrainingPlanOverviewsQuery query,
        CancellationToken cancellationToken = default)
    {
        return new GetTrainingPlanOverviewsResult(await _trainingPlans.GetAllDetailsAsync(cancellationToken));
    }
}
