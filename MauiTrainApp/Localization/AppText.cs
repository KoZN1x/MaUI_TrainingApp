using System.Globalization;
using System.Resources;

namespace MauiTrainApp.Localization;

internal static class AppText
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

    private static string Get(string key, params object[] arguments)
    {
        var template = Resources.GetString(key, CultureInfo.CurrentUICulture);

        return template is null
            ? key
            : string.Format(CultureInfo.CurrentUICulture, template, arguments);
    }
}
