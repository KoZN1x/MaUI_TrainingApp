using MauiTrainApp.Domain.ReadModels;

namespace MauiTrainApp.Application.CQRS.Queries.GetWeeklyVolume;

public sealed record GetWeeklyVolumeResult(IReadOnlyCollection<WeeklyVolumeReadModel> WeeklyVolume);
