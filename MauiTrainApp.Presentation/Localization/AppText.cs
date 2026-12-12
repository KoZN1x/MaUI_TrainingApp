using System.Globalization;
using System.Resources;

namespace MauiTrainApp.Localization;

public static class AppText
{
    private static readonly ResourceManager Resources =
        new("MauiTrainApp.Resources.Strings.AppStrings", typeof(AppText).Assembly);

    public static string ErrorDialogTitle => Get(nameof(ErrorDialogTitle));

    public static string ErrorDialogAccept => Get(nameof(ErrorDialogAccept));

    public static string ConfirmAccept => Get(nameof(ConfirmAccept));

    public static string ConfirmCancel => Get(nameof(ConfirmCancel));

    public static string DeleteAction => Get(nameof(DeleteAction));

    public static string RemoveAction => Get(nameof(RemoveAction));

    public static string DeleteExerciseTitle => Get(nameof(DeleteExerciseTitle));

    public static string DeletePlanTitle => Get(nameof(DeletePlanTitle));

    public static string DeletePlanMessage => Get(nameof(DeletePlanMessage));

    public static string DeleteWorkoutTitle => Get(nameof(DeleteWorkoutTitle));

    public static string DeleteWorkoutMessage => Get(nameof(DeleteWorkoutMessage));

    public static string RemoveWorkoutExerciseMessage => Get(nameof(RemoveWorkoutExerciseMessage));

    public static string CancelWorkoutTitle => Get(nameof(CancelWorkoutTitle));

    public static string CancelWorkoutMessage => Get(nameof(CancelWorkoutMessage));

    public static string BackupShareTitle => Get(nameof(BackupShareTitle));

    public static string DeleteExerciseMessage(string name) => Get(nameof(DeleteExerciseMessage), name);

    public static string RemoveWorkoutExerciseTitle(string name) => Get(nameof(RemoveWorkoutExerciseTitle), name);

    public static string PlansCreate => Get(nameof(PlansCreate));

    public static string CommonSave => Get(nameof(CommonSave));

    public static string ExerciseDetailNoPlans => Get(nameof(ExerciseDetailNoPlans));

    public static string ExercisesFilterAll => Get(nameof(ExercisesFilterAll));

    public static string ExerciseRowNotPerformed => Get(nameof(ExerciseRowNotPerformed));

    public static string WorkoutDefaultTitle => Get(nameof(WorkoutDefaultTitle));

    public static string WorkoutStatusCompleted => Get(nameof(WorkoutStatusCompleted));

    public static string WorkoutStatusPartial => Get(nameof(WorkoutStatusPartial));

    public static string PlanEditorScheduleHint => Get(nameof(PlanEditorScheduleHint));

    public static string PlanEditorAddExercisesHint => Get(nameof(PlanEditorAddExercisesHint));

    public static string TodayHeroActiveKicker => Get(nameof(TodayHeroActiveKicker));

    public static string TodayHeroContinue => Get(nameof(TodayHeroContinue));

    public static string TodayHeroToday => Get(nameof(TodayHeroToday));

    public static string TodayHeroTomorrow => Get(nameof(TodayHeroTomorrow));

    public static string TodayHeroNextInTurn => Get(nameof(TodayHeroNextInTurn));

    public static string TodayHeroStart => Get(nameof(TodayHeroStart));

    public static string TodayHeroEmptyKicker => Get(nameof(TodayHeroEmptyKicker));

    public static string TodayHeroEmptyTitle => Get(nameof(TodayHeroEmptyTitle));

    public static string TodayHeroEmptySubtitle => Get(nameof(TodayHeroEmptySubtitle));

    public static string WorkoutFinish => Get(nameof(WorkoutFinish));

    public static string LanguageNameRussian => Get(nameof(LanguageNameRussian));

    public static string LanguageNameEnglish => Get(nameof(LanguageNameEnglish));

    public static string ExerciseDetailInPlans(string plans) => Get(nameof(ExerciseDetailInPlans), plans);

    public static string ExerciseRowBest(int reps, string weight) => Get(nameof(ExerciseRowBest), reps, weight);

    public static string PlanRowEstimatedMinutes(int minutes) => Get(nameof(PlanRowEstimatedMinutes), minutes);

    public static string WorkoutSetsProgress(int completed, int total) =>
        Get(nameof(WorkoutSetsProgress), completed, total);

    public static string TodayHeroNextOnDay(string weekday) => Get(nameof(TodayHeroNextOnDay), weekday);

    public static string WorkoutProgressFormat(int completed, int total) =>
        Get(nameof(WorkoutProgressFormat), completed, total);

    public static string WorkoutFinishCountedFormat(int completed, int total) =>
        Get(nameof(WorkoutFinishCountedFormat), completed, total);

    public static string UnitKgFormat(string value) => Get(nameof(UnitKgFormat), value);

    public static string[] GetList(string key) => Get(key).Split(',');

    public static string Get(string key)
    {
        return Resources.GetString(key, CultureInfo.CurrentUICulture) ?? key;
    }

    public static string Get(string key, params object[] arguments)
    {
        var template = Resources.GetString(key, CultureInfo.CurrentUICulture);

        return template is null
            ? key
            : string.Format(CultureInfo.CurrentUICulture, template, arguments);
    }
}
