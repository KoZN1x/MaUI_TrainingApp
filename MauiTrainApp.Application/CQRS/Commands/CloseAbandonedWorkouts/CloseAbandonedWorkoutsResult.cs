namespace MauiTrainApp.Application.CQRS.Commands.CloseAbandonedWorkouts;

public sealed record CloseAbandonedWorkoutsResult(int Closed, int Deleted);
