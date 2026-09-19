using MauiTrainApp.Core.CQRS.Interfaces;

namespace MauiTrainApp.Application.CQRS.Commands.MovePerformedExerciseSet;

public sealed record MovePerformedExerciseSetCommand(
    Guid WorkoutId,
    Guid ExerciseSetId,
    int NewIndex) : ICommand<MovePerformedExerciseSetResult>;
