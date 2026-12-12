using MauiTrainApp.Domain.Enums;
using MauiTrainApp.Localization;

namespace MauiTrainApp.Formatting;

public static class MuscleGroupText
{
    public static string Unknown => AppText.Get("MuscleOther");

    public static string ToName(MuscleGroup muscleGroup) => muscleGroup switch
    {
        MuscleGroup.Chest => AppText.Get("MuscleChest"),
        MuscleGroup.Back => AppText.Get("MuscleBack"),
        MuscleGroup.Legs => AppText.Get("MuscleLegs"),
        MuscleGroup.Shoulders => AppText.Get("MuscleShoulders"),
        MuscleGroup.Arms => AppText.Get("MuscleArms"),
        MuscleGroup.Core => AppText.Get("MuscleCore"),
        _ => Unknown
    };
}
