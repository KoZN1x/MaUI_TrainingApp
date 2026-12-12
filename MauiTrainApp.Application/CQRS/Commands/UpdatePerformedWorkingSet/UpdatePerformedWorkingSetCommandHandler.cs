using MauiTrainApp.Application.Extensions;
using MauiTrainApp.Core.CQRS.Interfaces;
using MauiTrainApp.Domain.Entities;
using MauiTrainApp.Domain.Interfaces;

namespace MauiTrainApp.Application.CQRS.Commands.UpdatePerformedWorkingSet;

internal sealed class UpdatePerformedWorkingSetCommandHandler
    : ICommandHandler<UpdatePerformedWorkingSetCommand, UpdatePerformedWorkingSetResult>
{
    private readonly IWriteRepository<Workout> _workouts;

    public UpdatePerformedWorkingSetCommandHandler(IWriteRepository<Workout> workouts)
    {
        _workouts = workouts;
    }

    public async Task<UpdatePerformedWorkingSetResult> HandleAsync(
        UpdatePerformedWorkingSetCommand command,
        CancellationToken cancellationToken = default)
    {
        var workout = await _workouts.GetRequiredAsync(command.WorkoutId, cancellationToken);

        var exerciseSet = workout.GetEditableExerciseSet(command.ExerciseSetId);

        exerciseSet.UpdateWorkingSet(command.WorkingSetIndex, command.Reps, command.Weight);

        await _workouts.UpdateAsync(workout, cancellationToken);

        return new UpdatePerformedWorkingSetResult(workout.Id, exerciseSet.Id, command.WorkingSetIndex);
    }
}
