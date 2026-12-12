using MauiTrainApp.Domain.Enums;

namespace MauiTrainApp.Infrastructure.Database.Seeding
{
    /// <param name="Since">Catalog version that introduced the exercise.</param>
    /// <param name="Aliases">Other spellings of the same exercise: former catalog names or names users type by hand.</param>
    internal sealed record SeedExercise(
        string Name,
        string? Description,
        MuscleGroup MuscleGroup,
        int Since = 1,
        IReadOnlyCollection<string>? Aliases = null)
    {
        public IEnumerable<string> AllNames => Aliases is null ? [Name] : [Name, .. Aliases];
    }
}
