namespace MauiTrainApp.ViewModels.Items
{
    public sealed class WorkoutMonthViewModel : List<WorkoutRowViewModel>
    {
        public WorkoutMonthViewModel(string title, string summaryText, IEnumerable<WorkoutRowViewModel> workouts)
            : base(workouts)
        {
            Title = title;
            SummaryText = summaryText;
        }

        public string Title { get; }

        public string SummaryText { get; }
    }
}
