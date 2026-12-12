namespace MauiTrainApp.Application.CQRS.Commands.CompleteWorkout;

public sealed record PerformedWorkingSetValue(Guid ExerciseSetId, int WorkingSetIndex, byte Reps, double Weight);
