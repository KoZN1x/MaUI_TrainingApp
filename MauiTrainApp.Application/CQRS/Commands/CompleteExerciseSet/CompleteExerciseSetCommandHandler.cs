using MauiTrainApp.Application.Extensions;
using MauiTrainApp.Core.CQRS.Interfaces;
using MauiTrainApp.Core.CQRS;
using MauiTrainApp.Domain.Entities;
using MauiTrainApp.Domain.Interfaces;

namespace MauiTrainApp.Application.CQRS.Commands.CompleteExerciseSet;

internal sealed class CompleteExerciseSetCommandHandler
    : ICommandHandler<CompleteExerciseSetCommand, CompleteExerciseSetResult>
{
    private readonly IWriteRepository<Workout> _workouts;

    public CompleteExerciseSetCommandHandler(IWriteRepository<Workout> workouts)
    {
        _workouts = workouts;
    }

    public async Task<CompleteExerciseSetResult> HandleAsync(
        CompleteExerciseSetCommand command,
        CancellationToken cancellationToken = default)
    {
        var workout = await _workouts.GetRequiredAsync(command.WorkoutId, cancellationToken);

        var exerciseSet = workout.GetEditableExerciseSet(command.ExerciseSetId);

        exerciseSet.Complete();

        await _workouts.UpdateAsync(workout, cancellationToken);

        return new CompleteExerciseSetResult(workout.Id, workout.IsCompleted);
    }
}
