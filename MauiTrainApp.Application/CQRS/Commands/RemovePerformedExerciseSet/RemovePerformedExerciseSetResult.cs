namespace MauiTrainApp.Application.CQRS.Commands.RemovePerformedExerciseSet;

public sealed record RemovePerformedExerciseSetResult(Guid WorkoutId, int RemainingCount);
