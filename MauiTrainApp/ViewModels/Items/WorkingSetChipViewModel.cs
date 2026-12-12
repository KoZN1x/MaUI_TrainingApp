using MauiTrainApp.Controls;
using MauiTrainApp.Domain.ReadModels;
using MauiTrainApp.Formatting;

namespace MauiTrainApp.ViewModels.Items
{
    public sealed record WorkingSetChipViewModel(string Text, TagChipKind Kind)
    {
        public static WorkingSetChipViewModel From(WorkingSetReadModel workingSet)
        {
            var weight = WeightText.Format(workingSet.Weight);

            return new WorkingSetChipViewModel(
                $"{workingSet.Reps}×{weight}",
                workingSet.IsCompleted ? TagChipKind.Accent : TagChipKind.Outline);
        }
    }
}
