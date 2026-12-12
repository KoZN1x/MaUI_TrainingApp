using MauiTrainApp.Application.Extensions;
using MauiTrainApp.Core.CQRS.Interfaces;
using MauiTrainApp.Domain.Entities;
using MauiTrainApp.Domain.Interfaces;

namespace MauiTrainApp.Application.CQRS.Commands.UpdateExercise;

internal sealed class UpdateExerciseCommandHandler
    : ICommandHandler<UpdateExerciseCommand, UpdateExerciseResult>
{
    private readonly IWriteRepository<Exercise> _exercises;

    public UpdateExerciseCommandHandler(IWriteRepository<Exercise> exercises)
    {
        _exercises = exercises;
    }

    public async Task<UpdateExerciseResult> HandleAsync(
        UpdateExerciseCommand command,
        CancellationToken cancellationToken = default)
    {
        var exercise = await _exercises.GetRequiredAsync(command.ExerciseId, cancellationToken);

        exercise.SetName(command.Name);
        exercise.SetDescription(command.Description);
        exercise.SetMuscleGroup(command.MuscleGroup);

        await _exercises.UpdateAsync(exercise, cancellationToken);

        return new UpdateExerciseResult(exercise.Id);
    }
}
