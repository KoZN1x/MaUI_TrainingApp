using MauiTrainApp.Core.CQRS.Interfaces;
using MauiTrainApp.Domain.Entities;
using MauiTrainApp.Domain.Interfaces;

namespace MauiTrainApp.Application.CQRS.Commands.CloseAbandonedWorkouts;

internal sealed class CloseAbandonedWorkoutsCommandHandler
    : ICommandHandler<CloseAbandonedWorkoutsCommand, CloseAbandonedWorkoutsResult>
{
    private readonly IWorkoutReadRepository _readRepository;
    private readonly IWriteRepository<Workout> _workouts;

    public CloseAbandonedWorkoutsCommandHandler(
        IWorkoutReadRepository readRepository,
        IWriteRepository<Workout> workouts)
    {
        _readRepository = readRepository;
        _workouts = workouts;
    }

    public async Task<CloseAbandonedWorkoutsResult> HandleAsync(
        CloseAbandonedWorkoutsCommand command,
        CancellationToken cancellationToken = default)
    {
        var ids = await _readRepository.GetAbandonedIdsAsync(
            command.Now - Workout.AbandonedAfter,
            cancellationToken);

        var closed = 0;
        var deleted = 0;

        foreach (var id in ids)
        {
            var workout = await _workouts.GetByIdAsync(id, cancellationToken);

            if (workout is null)
            {
                continue;
            }

            if (workout.HasCompletedWorkingSets)
            {
                workout.CloseAbandoned();

                await _workouts.UpdateAsync(workout, cancellationToken);

                closed++;
            }
            else
            {
                await _workouts.DeleteAsync(workout, cancellationToken);

                deleted++;
            }
        }

        return new CloseAbandonedWorkoutsResult(closed, deleted);
    }
}
