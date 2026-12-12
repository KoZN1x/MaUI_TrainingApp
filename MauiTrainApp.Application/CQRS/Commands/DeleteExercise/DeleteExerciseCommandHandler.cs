using MauiTrainApp.Application.Extensions;
using MauiTrainApp.Core.CQRS.Interfaces;
using MauiTrainApp.Domain.Entities;
using MauiTrainApp.Domain.Exceptions;
using MauiTrainApp.Domain.Interfaces;

namespace MauiTrainApp.Application.CQRS.Commands.DeleteExercise;

internal sealed class DeleteExerciseCommandHandler : ICommandHandler<DeleteExerciseCommand, DeleteExerciseResult>
{
    private readonly IWriteRepository<Exercise> _exercises;
    private readonly IExerciseReadRepository _exerciseReader;

    public DeleteExerciseCommandHandler(
        IWriteRepository<Exercise> exercises,
        IExerciseReadRepository exerciseReader)
    {
        _exercises = exercises;
        _exerciseReader = exerciseReader;
    }

    public async Task<DeleteExerciseResult> HandleAsync(
        DeleteExerciseCommand command,
        CancellationToken cancellationToken = default)
    {
        var exercise = await _exercises.GetRequiredAsync(command.ExerciseId, cancellationToken);

        if (await _exerciseReader.IsUsedAsync(exercise.Id, cancellationToken))
        {
            throw new InvariantException(ErrorCodes.ExerciseInUse, exercise.Name);
        }

        await _exercises.DeleteAsync(exercise, cancellationToken);

        return new DeleteExerciseResult(exercise.Id);
    }
}
