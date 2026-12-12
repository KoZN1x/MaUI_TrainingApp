using MauiTrainApp.Application.Extensions;
using MauiTrainApp.Core.CQRS.Interfaces;
using MauiTrainApp.Domain.Entities;
using MauiTrainApp.Domain.Interfaces;

namespace MauiTrainApp.Application.CQRS.Commands.RemovePerformedWorkingSet;

internal sealed class RemovePerformedWorkingSetCommandHandler
    : ICommandHandler<RemovePerformedWorkingSetCommand, RemovePerformedWorkingSetResult>
{
    private readonly IWriteRepository<Workout> _workouts;

    public RemovePerformedWorkingSetCommandHandler(IWriteRepository<Workout> workouts)
    {
        _workouts = workouts;
    }

    public async Task<RemovePerformedWorkingSetResult> HandleAsync(
        RemovePerformedWorkingSetCommand command,
        CancellationToken cancellationToken = default)
    {
        var workout = await _workouts.GetRequiredAsync(command.WorkoutId, cancellationToken);

        var exerciseSet = workout.GetEditableExerciseSet(command.ExerciseSetId);

        exerciseSet.RemoveWorkingSetAt(command.Index);

        await _workouts.UpdateAsync(workout, cancellationToken);

        return new RemovePerformedWorkingSetResult(workout.Id, exerciseSet.Id, exerciseSet.WorkingSets.Count);
    }
}
