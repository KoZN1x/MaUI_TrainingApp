using CommunityToolkit.Mvvm.ComponentModel;
using MauiTrainApp.Core.CQRS.Interfaces;
using MauiTrainApp.Domain.Exceptions;
using Microsoft.Extensions.DependencyInjection;

namespace MauiTrainApp.ViewModels.Base
{
    public abstract partial class ViewModelBase : ObservableObject
    {
        private readonly ViewModelServices _services;
        private (long Version, DateOnly Day)? _loadedStamp;
        private readonly SemaphoreSlim _gate = new(1, 1);
        private int _pending; // touched only on the UI thread: RunAsync is called from it and continuations return to it

        [ObservableProperty]
        private bool _isBusy;

        [ObservableProperty]
        private bool _isRefreshing;

        protected ViewModelBase(ViewModelServices services)
        {
            _services = services;
        }

        protected static DateOnly Today => DateOnly.FromDateTime(DateTime.Now);

        protected bool IsStale => _loadedStamp != CaptureStamp();

        public virtual Task AppearingAsync(CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }

        public virtual Task DisappearingAsync()
        {
            return Task.CompletedTask;
        }

        protected (long Version, DateOnly Day) CaptureStamp() => (_services.Changes.Version, Today);

        protected void MarkLoaded((long Version, DateOnly Day) stamp) => _loadedStamp = stamp;

        protected async Task RunAsync(Func<CancellationToken, Task> operation, CancellationToken cancellationToken = default)
        {
            _pending++;
            IsBusy = true;

            var acquired = false;

            try
            {
                await _gate.WaitAsync(cancellationToken);
                acquired = true;

                await operation(cancellationToken);
            }
            catch (OperationCanceledException)
            {
            }
            catch (AppException exception)
            {
                await _services.ExceptionPresenter.PresentAsync(exception);
            }
            finally
            {
                if (acquired)
                {
                    _gate.Release();
                }

                _pending--;

                if (_pending == 0)
                {
                    IsBusy = false;
                    IsRefreshing = false;
                }
            }
        }

        protected async Task<TResult> SendAsync<TResult>(ICommand<TResult> command, CancellationToken cancellationToken = default)
        {
            var result = await Task.Run(async () =>
            {
                await using var scope = _services.ScopeFactory.CreateAsyncScope();

                return await scope.ServiceProvider
                    .GetRequiredService<ISender>()
                    .SendAsync(command, cancellationToken);
            }, cancellationToken);

            _services.Changes.NotifyChanged();

            return result;
        }

        protected Task<TResult> QueryAsync<TResult>(IQuery<TResult> query, CancellationToken cancellationToken = default)
        {
            return Task.Run(async () =>
            {
                await using var scope = _services.ScopeFactory.CreateAsyncScope();

                return await scope.ServiceProvider
                    .GetRequiredService<ISender>()
                    .QueryAsync(query, cancellationToken);
            }, cancellationToken);
        }
    }
}
