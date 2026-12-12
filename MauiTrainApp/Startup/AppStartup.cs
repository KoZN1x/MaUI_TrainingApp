using MauiTrainApp.Application.CQRS.Commands.CloseAbandonedWorkouts;
using MauiTrainApp.Core.CQRS.Interfaces;
using MauiTrainApp.Infrastructure.DI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace MauiTrainApp.Startup
{
    public sealed class AppStartup
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<AppStartup> _logger;
        private readonly Lazy<Task> _ready;

        public AppStartup(IServiceProvider serviceProvider, ILogger<AppStartup> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
            _ready = new Lazy<Task>(() => Task.Run(InitializeAsync));
        }

        public Task EnsureReadyAsync() => _ready.Value;

        private async Task InitializeAsync()
        {
            try
            {
                await _serviceProvider.MigrateDatabaseAsync();
                await _serviceProvider.SeedDatabaseAsync();

                _logger.LogInformation("Database is ready");
            }
            catch (Exception exception)
            {
                _logger.LogCritical(exception, "Database initialization failed");

                throw;
            }

            await CloseAbandonedWorkoutsAsync();
        }

        private async Task CloseAbandonedWorkoutsAsync()
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();

                var sender = scope.ServiceProvider.GetRequiredService<ISender>();

                var result = await sender.SendAsync(new CloseAbandonedWorkoutsCommand(DateTimeOffset.UtcNow));

                _logger.LogInformation(
                    "Abandoned workouts: {Closed} closed, {Deleted} deleted",
                    result.Closed,
                    result.Deleted);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Closing abandoned workouts failed");
            }
        }
    }
}
