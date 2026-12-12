using MauiTrainApp.Converters;
using MauiTrainApp.Domain.Enums;
using MauiTrainApp.Domain.ReadModels;
using MauiTrainApp.Formatting;

namespace MauiTrainApp.ViewModels.Items
{
    public sealed record ExerciseRowViewModel(
        Guid Id,
        string Name,
        string MuscleName,
        MuscleGroup MuscleGroup,
        string BestResultText)
    {
        public static ExerciseRowViewModel From(ExerciseReadModel exercise)
        {
            var weight = WeightText.Format(exercise.BestWeight);

            return new ExerciseRowViewModel(
                exercise.Id,
                exercise.Name,
                MuscleGroupConverter.ToName(exercise.MuscleGroup),
                exercise.MuscleGroup,
                exercise.HasResult ? $"Лучший: {exercise.BestWeightReps}×{weight}" : "Ещё не выполнялось");
        }
    }
}
