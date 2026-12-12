using MauiTrainApp.Controls;
using MauiTrainApp.Domain.ReadModels;
using MauiTrainApp.Formatting;
using MauiTrainApp.Localization;

namespace MauiTrainApp.ViewModels.Items;

public sealed record WorkoutRowViewModel(
    Guid Id,
    string Title,
    string DayText,
    string DayShortText,
    string MetaText,
    string TagText,
    TagChipKind TagKind) : ICardRow
{
    string? ICardRow.LeadingText => DayShortText;

    string ICardRow.Subtitle => MetaText;

    string ICardRow.ChipText => TagText;

    TagChipKind ICardRow.ChipKind => TagKind;

    public static WorkoutRowViewModel From(WorkoutListItemReadModel workout)
    {
        var meta = workout.Duration is null
            ? VolumeText.ToText(workout.TotalVolume)
            : $"{VolumeText.ToText(workout.TotalVolume)} · {DurationText.ToText(workout.Duration)}";

        var weekday = WorkoutDayText.ToWeekday(workout.WorkoutDay);

        return new WorkoutRowViewModel(
            workout.Id,
            workout.TrainingPlanName ?? AppText.WorkoutDefaultTitle,
            $"{WorkoutDayText.ToText(workout.WorkoutDay)}, {weekday}",
            $"{workout.WorkoutDay.Day} {weekday}",
            meta,
            workout.IsCompleted ? AppText.WorkoutStatusCompleted : AppText.WorkoutStatusPartial,
            workout.IsCompleted ? TagChipKind.Accent : TagChipKind.Outline);
    }
}
