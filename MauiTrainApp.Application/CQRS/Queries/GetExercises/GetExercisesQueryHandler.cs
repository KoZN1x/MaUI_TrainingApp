using MauiTrainApp.Core.CQRS;
using MauiTrainApp.Core.CQRS.Interfaces;
using MauiTrainApp.Domain.Interfaces;
using MauiTrainApp.Domain.ReadModels;

namespace MauiTrainApp.Application.CQRS.Queries.GetExercises;

internal sealed class GetExercisesQueryHandler : IQueryHandler<GetExercisesQuery, GetExercisesResult>
{
    private readonly IExerciseReadRepository _exercises;

    public GetExercisesQueryHandler(IExerciseReadRepository exercises)
    {
        _exercises = exercises;
    }

    public async Task<GetExercisesResult> HandleAsync(
        GetExercisesQuery query,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyCollection<ExerciseReadModel> exercises;

        if (!string.IsNullOrWhiteSpace(query.SearchTerm))
        {
            exercises = await _exercises.SearchByNameAsync(query.SearchTerm, cancellationToken);
        }
        else if (query.WithBestResults)
        {
            exercises = await _exercises.GetAllAsync(cancellationToken);
        }
        else
        {
            exercises = await _exercises.GetCatalogAsync(cancellationToken);
        }

        return new GetExercisesResult(exercises);
    }
}
