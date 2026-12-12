using MauiTrainApp.Application.Extensions;
using MauiTrainApp.Core.CQRS.Interfaces;
using MauiTrainApp.Core.CQRS;
using MauiTrainApp.Domain.Entities;
using MauiTrainApp.Domain.Interfaces;

namespace MauiTrainApp.Application.CQRS.Commands.DeleteWorkout;

internal sealed class DeleteWorkoutCommandHandler : ICommandHandler<DeleteWorkoutCommand, DeleteWorkoutResult>
{
    private readonly IWriteRepository<Workout> _workouts;

    public DeleteWorkoutCommandHandler(IWriteRepository<Workout> workouts)
    {
        _workouts = workouts;
    }

    public async Task<DeleteWorkoutResult> HandleAsync(
        DeleteWorkoutCommand command,
        CancellationToken cancellationToken = default)
    {
        var workout = await _workouts.GetRequiredAsync(command.WorkoutId, cancellationToken);

        await _workouts.DeleteAsync(workout, cancellationToken);

        return new DeleteWorkoutResult(workout.Id);
    }
}
