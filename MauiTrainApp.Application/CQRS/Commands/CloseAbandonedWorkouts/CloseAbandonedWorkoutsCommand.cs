using MauiTrainApp.Core.CQRS.Interfaces;

namespace MauiTrainApp.Application.CQRS.Commands.CloseAbandonedWorkouts;

public sealed record CloseAbandonedWorkoutsCommand(DateTimeOffset Now)
    : ICommand<CloseAbandonedWorkoutsResult>;
