using MauiTrainApp.Core.CQRS.Interfaces;

namespace MauiTrainApp.Application.CQRS.Commands.RemovePerformedExerciseSet;

public sealed record RemovePerformedExerciseSetCommand(
    Guid WorkoutId,
    Guid ExerciseSetId) : ICommand<RemovePerformedExerciseSetResult>;
