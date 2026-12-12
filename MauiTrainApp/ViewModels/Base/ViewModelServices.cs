using MauiTrainApp.ExceptionHandler.Interfaces;
using MauiTrainApp.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace MauiTrainApp.ViewModels.Base
{
    public sealed record ViewModelServices(
        IServiceScopeFactory ScopeFactory,
        IExceptionPresenter ExceptionPresenter,
        IDataChangeTracker Changes);
}
