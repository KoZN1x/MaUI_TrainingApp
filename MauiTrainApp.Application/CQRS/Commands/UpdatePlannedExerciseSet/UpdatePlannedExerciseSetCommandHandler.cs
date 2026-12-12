using MauiTrainApp.Application.Extensions;
using MauiTrainApp.Core.CQRS.Interfaces;
using MauiTrainApp.Domain.Entities;
using MauiTrainApp.Domain.Exceptions;
using MauiTrainApp.Domain.Interfaces;
using MauiTrainApp.Domain.ValueObjects;

namespace MauiTrainApp.Application.CQRS.Commands.UpdatePlannedExerciseSet;

internal sealed class UpdatePlannedExerciseSetCommandHandler
    : ICommandHandler<UpdatePlannedExerciseSetCommand, UpdatePlannedExerciseSetResult>
{
    private readonly IWriteRepository<TrainingPlan> _trainingPlans;

    public UpdatePlannedExerciseSetCommandHandler(IWriteRepository<TrainingPlan> trainingPlans)
    {
        _trainingPlans = trainingPlans;
    }

    public async Task<UpdatePlannedExerciseSetResult> HandleAsync(
        UpdatePlannedExerciseSetCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command.Sets <= 0)
        {
            throw new InvariantException("Exercise set should have at least one working set");
        }

        var trainingPlan = await _trainingPlans.GetRequiredAsync(command.TrainingPlanId, cancellationToken);

        var exerciseSet = trainingPlan.GetExerciseSet(command.ExerciseSetId);

        var workingSet = new WorkingSet
        {
            RepScheme = new RepScheme
            {
                Reps = command.Reps,
                Weight = command.Weight
            }
        };

        exerciseSet.ReplaceWorkingSets(Enumerable.Repeat(workingSet, command.Sets));

        await _trainingPlans.UpdateAsync(trainingPlan, cancellationToken);

        return new UpdatePlannedExerciseSetResult(trainingPlan.Id, exerciseSet.Id);
    }
}
