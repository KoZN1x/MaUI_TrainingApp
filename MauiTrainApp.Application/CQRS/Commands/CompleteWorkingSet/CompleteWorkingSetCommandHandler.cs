using MauiTrainApp.Application.Extensions;
using MauiTrainApp.Core.CQRS.Interfaces;
using MauiTrainApp.Core.CQRS;
using MauiTrainApp.Domain.Entities;
using MauiTrainApp.Domain.Exceptions;
using MauiTrainApp.Domain.Interfaces;

namespace MauiTrainApp.Application.CQRS.Commands.CompleteWorkingSet;

internal sealed class CompleteWorkingSetCommandHandler
    : ICommandHandler<CompleteWorkingSetCommand, CompleteWorkingSetResult>
{
    private readonly IWriteRepository<Workout> _workouts;

    public CompleteWorkingSetCommandHandler(IWriteRepository<Workout> workouts)
    {
        _workouts = workouts;
    }

    public async Task<CompleteWorkingSetResult> HandleAsync(
        CompleteWorkingSetCommand command,
        CancellationToken cancellationToken = default)
    {
        var workout = await _workouts.GetRequiredAsync(command.WorkoutId, cancellationToken);

        var exerciseSet = workout.GetEditableExerciseSet(command.ExerciseSetId);

        if (command.Reps is not null && command.Weight is not null)
        {
            exerciseSet.UpdateWorkingSet(command.WorkingSetIndex, command.Reps.Value, command.Weight.Value);
        }
        else if (command.Reps is not null || command.Weight is not null)
        {
            throw new InvariantException(ErrorCodes.RepsAndWeightTogether);
        }

        exerciseSet.CompleteWorkingSet(command.WorkingSetIndex);

        await _workouts.UpdateAsync(workout, cancellationToken);

        return new CompleteWorkingSetResult(workout.Id, workout.IsCompleted);
    }
}
