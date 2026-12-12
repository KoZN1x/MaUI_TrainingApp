namespace MauiTrainApp.Domain.ReadModels;

public sealed record WorkoutDetailsReadModel(
    Guid Id,
    DateOnly WorkoutDay,
    Guid? TrainingPlanId,
    string? TrainingPlanName,
    IReadOnlyCollection<ExerciseSetReadModel> ExerciseSets,
    TimeSpan? Duration,
    DateTimeOffset StartedAt)
{
    public double TotalVolume => ExerciseSets.Sum(x => x.CompletedVolume);

    public TimeSpan ElapsedAt(DateTimeOffset now)
    {
        if (Duration is { } duration)
        {
            return duration;
        }

        var elapsed = now - StartedAt;

        return elapsed < TimeSpan.Zero ? TimeSpan.Zero : elapsed;
    }

    public bool IsCompleted => ExerciseSets.Count > 0 && ExerciseSets.All(x => x.IsCompleted);
}
