using MauiTrainApp.Core.CQRS.Interfaces;
using MauiTrainApp.Domain.Entities;
using MauiTrainApp.Domain.Exceptions;
using MauiTrainApp.Domain.Interfaces;

namespace MauiTrainApp.Application.CQRS.Commands.MovePerformedExerciseSet;

internal sealed class MovePerformedExerciseSetCommandHandler
    : ICommandHandler<MovePerformedExerciseSetCommand, MovePerformedExerciseSetResult>
{
    private readonly IWriteRepository<Workout> _workouts;

    public MovePerformedExerciseSetCommandHandler(IWriteRepository<Workout> workouts)
    {
        _workouts = workouts;
    }

    public async Task<MovePerformedExerciseSetResult> HandleAsync(
        MovePerformedExerciseSetCommand command,
        CancellationToken cancellationToken = default)
    {
        var workout = await _workouts.GetByIdAsync(command.WorkoutId, cancellationToken)
            ?? throw NotFoundException.For<Workout>(command.WorkoutId);

        if (workout.Duration is not null)
        {
            throw new InvariantException("Completed workout couldn't be changed");
        }

        workout.MoveExerciseSet(command.ExerciseSetId, command.NewIndex);

        await _workouts.UpdateAsync(workout, cancellationToken);

        return new MovePerformedExerciseSetResult(
            workout.Id,
            [.. workout.ExerciseSets.Select(x => x.Id)]);
    }
}
