using MauiTrainApp.Application.Extensions;
using MauiTrainApp.Core.CQRS.Interfaces;
using MauiTrainApp.Domain.Entities;
using MauiTrainApp.Domain.Exceptions;
using MauiTrainApp.Domain.Interfaces;

namespace MauiTrainApp.Application.CQRS.Commands.CompleteWorkout;

internal sealed class CompleteWorkoutCommandHandler
    : ICommandHandler<CompleteWorkoutCommand, CompleteWorkoutResult>
{
    private readonly IWriteRepository<Workout> _workouts;

    public CompleteWorkoutCommandHandler(IWriteRepository<Workout> workouts)
    {
        _workouts = workouts;
    }

    public async Task<CompleteWorkoutResult> HandleAsync(
        CompleteWorkoutCommand command,
        CancellationToken cancellationToken = default)
    {
        var workout = await _workouts.GetRequiredAsync(command.WorkoutId, cancellationToken);

        foreach (var value in command.PendingValues ?? [])
        {
            workout
                .GetEditableExerciseSet(value.ExerciseSetId)
                .UpdateWorkingSet(value.WorkingSetIndex, value.Reps, value.Weight);
        }

        if (!workout.HasCompletedWorkingSets)
        {
            throw new InvariantException(ErrorCodes.WorkoutHasNoCompletedSets);
        }

        workout.CompleteAt(command.CompletedAt);

        await _workouts.UpdateAsync(workout, cancellationToken);

        return new CompleteWorkoutResult(
            workout.Id,
            workout.IsCompleted,
            workout.TotalVolume,
            workout.Duration ?? TimeSpan.Zero);
    }
}
