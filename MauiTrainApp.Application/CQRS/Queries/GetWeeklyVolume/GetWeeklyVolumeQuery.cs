using MauiTrainApp.Core.CQRS.Interfaces;

namespace MauiTrainApp.Application.CQRS.Queries.GetWeeklyVolume;

public sealed record GetWeeklyVolumeQuery(DateOnly From, DateOnly To) : IQuery<GetWeeklyVolumeResult>;
