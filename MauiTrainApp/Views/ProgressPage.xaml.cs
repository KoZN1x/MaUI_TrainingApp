using MauiTrainApp.ViewModels;
using MauiTrainApp.Views.Base;

namespace MauiTrainApp.Views;

public partial class ProgressPage : ContentPageBase
{
    public ProgressPage(ProgressViewModel viewModel)
        : base(viewModel)
    {
        InitializeComponent();
    }
}
