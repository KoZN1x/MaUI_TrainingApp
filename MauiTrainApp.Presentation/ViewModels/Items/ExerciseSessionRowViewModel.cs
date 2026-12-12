using MauiTrainApp.Domain.ReadModels;
using MauiTrainApp.Formatting;

namespace MauiTrainApp.ViewModels.Items;

public sealed record ExerciseSessionRowViewModel(string DayText, string SetsText, string VolumeText)
{
    public static ExerciseSessionRowViewModel From(ExerciseSessionReadModel session) =>
        new(
            $"{WorkoutDayText.ToText(session.WorkoutDay)}, {WorkoutDayText.ToWeekday(session.WorkoutDay)}",
            string.Join(" · ", session.WorkingSets.Select(ToSetText)),
            Formatting.VolumeText.ToText(session.Volume));

    private static string ToSetText(WorkingSetReadModel workingSet)
    {
        var weight = WeightText.Format(workingSet.Weight);

        return $"{workingSet.Reps}×{weight}";
    }
}
