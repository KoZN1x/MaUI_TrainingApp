namespace MauiTrainApp.Application.CQRS.Commands.MovePerformedExerciseSet;

public sealed record MovePerformedExerciseSetResult(Guid WorkoutId, IReadOnlyList<Guid> Order);
