using MauiTrainApp.Navigation;
using MauiTrainApp.Views;

namespace MauiTrainApp;

public partial class AppShell : Shell
{
    static AppShell()
    {
        Routing.RegisterRoute(AppRoutes.Workout, typeof(WorkoutPage));
        Routing.RegisterRoute(AppRoutes.WorkoutDetails, typeof(WorkoutDetailPage));
        Routing.RegisterRoute(AppRoutes.PlanEditor, typeof(PlanEditorPage));
        Routing.RegisterRoute(AppRoutes.Exercises, typeof(ExercisesPage));
        Routing.RegisterRoute(AppRoutes.ExerciseDetails, typeof(ExerciseDetailPage));
        Routing.RegisterRoute(AppRoutes.Settings, typeof(SettingsPage));
    }

    public AppShell()
    {
        InitializeComponent();
    }
}
