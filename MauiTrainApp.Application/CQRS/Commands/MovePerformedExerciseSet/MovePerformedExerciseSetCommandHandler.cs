using MauiTrainApp.Application.Extensions;
using MauiTrainApp.Core.CQRS.Interfaces;
using MauiTrainApp.Domain.Entities;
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
        var workout = await _workouts.GetRequiredAsync(command.WorkoutId, cancellationToken);

        workout.EnsureInProgress();

        workout.MoveExerciseSet(command.ExerciseSetId, command.NewIndex);

        await _workouts.UpdateAsync(workout, cancellationToken);

        return new MovePerformedExerciseSetResult(
            workout.Id,
            [.. workout.ExerciseSets.Select(x => x.Id)]);
    }
}
