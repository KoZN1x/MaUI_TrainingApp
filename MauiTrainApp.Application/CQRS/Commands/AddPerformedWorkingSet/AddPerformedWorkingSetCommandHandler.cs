using MauiTrainApp.Application.Extensions;
using MauiTrainApp.Core.CQRS.Interfaces;
using MauiTrainApp.Domain.Entities;
using MauiTrainApp.Domain.Interfaces;

namespace MauiTrainApp.Application.CQRS.Commands.AddPerformedWorkingSet;

internal sealed class AddPerformedWorkingSetCommandHandler
    : ICommandHandler<AddPerformedWorkingSetCommand, AddPerformedWorkingSetResult>
{
    private const byte DefaultReps = 10;

    private readonly IWriteRepository<Workout> _workouts;

    public AddPerformedWorkingSetCommandHandler(IWriteRepository<Workout> workouts)
    {
        _workouts = workouts;
    }

    public async Task<AddPerformedWorkingSetResult> HandleAsync(
        AddPerformedWorkingSetCommand command,
        CancellationToken cancellationToken = default)
    {
        var workout = await _workouts.GetRequiredAsync(command.WorkoutId, cancellationToken);

        var exerciseSet = workout.GetEditableExerciseSet(command.ExerciseSetId);

        var index = exerciseSet.RepeatLastWorkingSet(DefaultReps);

        await _workouts.UpdateAsync(workout, cancellationToken);

        return new AddPerformedWorkingSetResult(workout.Id, exerciseSet.Id, index);
    }
}
