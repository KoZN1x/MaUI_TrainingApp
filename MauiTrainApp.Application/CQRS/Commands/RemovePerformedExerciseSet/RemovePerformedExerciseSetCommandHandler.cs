using MauiTrainApp.Core.CQRS.Interfaces;
using MauiTrainApp.Domain.Entities;
using MauiTrainApp.Domain.Exceptions;
using MauiTrainApp.Domain.Interfaces;

namespace MauiTrainApp.Application.CQRS.Commands.RemovePerformedExerciseSet;

internal sealed class RemovePerformedExerciseSetCommandHandler
    : ICommandHandler<RemovePerformedExerciseSetCommand, RemovePerformedExerciseSetResult>
{
    private readonly IWriteRepository<Workout> _workouts;

    public RemovePerformedExerciseSetCommandHandler(IWriteRepository<Workout> workouts)
    {
        _workouts = workouts;
    }

    public async Task<RemovePerformedExerciseSetResult> HandleAsync(
        RemovePerformedExerciseSetCommand command,
        CancellationToken cancellationToken = default)
    {
        var workout = await _workouts.GetByIdAsync(command.WorkoutId, cancellationToken)
            ?? throw NotFoundException.For<Workout>(command.WorkoutId);

        if (workout.Duration is not null)
        {
            throw new InvariantException("Completed workout couldn't be changed");
        }

        workout.RemoveExerciseSet(command.ExerciseSetId);

        await _workouts.UpdateAsync(workout, cancellationToken);

        return new RemovePerformedExerciseSetResult(workout.Id, workout.ExerciseSets.Count);
    }
}
