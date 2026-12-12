using MauiTrainApp.Domain.Enums;

namespace MauiTrainApp.Formatting;

public static class MuscleGroupText
{
    public const string Unknown = "Другое";

    private static readonly Dictionary<MuscleGroup, string> Names = new()
    {
        [MuscleGroup.Chest] = "Грудь",
        [MuscleGroup.Back] = "Спина",
        [MuscleGroup.Legs] = "Ноги",
        [MuscleGroup.Shoulders] = "Плечи",
        [MuscleGroup.Arms] = "Руки",
        [MuscleGroup.Core] = "Корпус",
        [MuscleGroup.Other] = Unknown
    };

    public static string ToName(MuscleGroup muscleGroup) =>
        Names.TryGetValue(muscleGroup, out var name) ? name : Unknown;
}
