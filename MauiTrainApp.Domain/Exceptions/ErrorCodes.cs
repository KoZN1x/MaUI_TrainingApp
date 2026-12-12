namespace MauiTrainApp.Domain.Exceptions;

public static class ErrorCodes
{
    public const string ExerciseSetAlreadyAdded = nameof(ExerciseSetAlreadyAdded);
    public const string ExerciseSetDuplicated = nameof(ExerciseSetDuplicated);
    public const string ExerciseSetIndexOutOfRange = nameof(ExerciseSetIndexOutOfRange);
    public const string ExerciseSetNotFound = nameof(ExerciseSetNotFound);
    public const string ExerciseNameEmpty = nameof(ExerciseNameEmpty);
    public const string ExerciseSetHasNoWorkingSets = nameof(ExerciseSetHasNoWorkingSets);
    public const string WorkingSetIndexOutOfRange = nameof(WorkingSetIndexOutOfRange);
    public const string TrainingPlanEmpty = nameof(TrainingPlanEmpty);
    public const string PreviousWorkoutFromAnotherPlan = nameof(PreviousWorkoutFromAnotherPlan);
    public const string TrainingPlanNameEmpty = nameof(TrainingPlanNameEmpty);
    public const string WorkoutCompleted = nameof(WorkoutCompleted);
    public const string WorkoutCompletedBeforeStart = nameof(WorkoutCompletedBeforeStart);
    public const string WorkoutDurationNegative = nameof(WorkoutDurationNegative);
    public const string RepsZero = nameof(RepsZero);
    public const string WeightNegative = nameof(WeightNegative);
    public const string WeekScheduleMaskOutOfRange = nameof(WeekScheduleMaskOutOfRange);
    public const string DayOfWeekUnsupported = nameof(DayOfWeekUnsupported);
    public const string SetsCountOutOfRange = nameof(SetsCountOutOfRange);
    public const string ExerciseAlreadyInWorkout = nameof(ExerciseAlreadyInWorkout);
    public const string PlannedExerciseHasNoWorkingSets = nameof(PlannedExerciseHasNoWorkingSets);
    public const string ExerciseAlreadyInPlan = nameof(ExerciseAlreadyInPlan);
    public const string RepsAndWeightTogether = nameof(RepsAndWeightTogether);
    public const string WorkoutHasNoCompletedSets = nameof(WorkoutHasNoCompletedSets);
    public const string ExerciseAlreadyExists = nameof(ExerciseAlreadyExists);
    public const string ExerciseInUse = nameof(ExerciseInUse);
    public const string PeriodEndBeforeStart = nameof(PeriodEndBeforeStart);
    public const string NotFound = nameof(NotFound);
    public const string Unexpected = nameof(Unexpected);
}
