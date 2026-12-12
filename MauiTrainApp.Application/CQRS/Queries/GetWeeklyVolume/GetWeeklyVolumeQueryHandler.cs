using MauiTrainApp.Core.CQRS.Interfaces;
using MauiTrainApp.Domain.Exceptions;
using MauiTrainApp.Domain.Interfaces;

namespace MauiTrainApp.Application.CQRS.Queries.GetWeeklyVolume;

internal sealed class GetWeeklyVolumeQueryHandler
    : IQueryHandler<GetWeeklyVolumeQuery, GetWeeklyVolumeResult>
{
    private readonly IProgressReadRepository _progress;

    public GetWeeklyVolumeQueryHandler(IProgressReadRepository progress)
    {
        _progress = progress;
    }

    public async Task<GetWeeklyVolumeResult> HandleAsync(
        GetWeeklyVolumeQuery query,
        CancellationToken cancellationToken = default)
    {
        if (query.To < query.From)
        {
            throw new InvariantException(ErrorCodes.PeriodEndBeforeStart);
        }

        return new GetWeeklyVolumeResult(
            await _progress.GetWeeklyVolumeAsync(query.From, query.To, cancellationToken));
    }
}
