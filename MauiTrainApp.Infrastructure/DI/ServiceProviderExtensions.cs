using MauiTrainApp.Infrastructure.Database;
using MauiTrainApp.Infrastructure.Database.Seeding;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace MauiTrainApp.Infrastructure.DI
{
    public static class ServiceProviderExtensions
    {
        extension(IServiceProvider serviceProvider)
        {
            public async Task MigrateDatabaseAsync(CancellationToken cancellationToken = default)
            {
                await using var scope = serviceProvider.CreateAsyncScope();

                var dbContext = scope.ServiceProvider.GetRequiredService<MauiTrainAppDbContext>();

                await dbContext.Database.MigrateAsync(cancellationToken);
            }

            public async Task<string> BackupDatabaseAsync(
                string targetDirectory,
                CancellationToken cancellationToken = default)
            {
                ArgumentException.ThrowIfNullOrWhiteSpace(targetDirectory);

                string connectionString;

                await using (var scope = serviceProvider.CreateAsyncScope())
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<MauiTrainAppDbContext>();

                    connectionString = dbContext.Database.GetConnectionString()!;
                }

                Directory.CreateDirectory(targetDirectory);

                var target = Path.Combine(
                    targetDirectory,
                    $"mauitrain-{DateTime.Now:yyyy-MM-dd-HHmm}.db");

                // Without pooling, disposing the destination closes the file, so the copy is never left locked.
                var targetConnectionString = new SqliteConnectionStringBuilder
                {
                    DataSource = target,
                    Pooling = false
                }.ToString();

                await Task.Run(() =>
                {
                    using var source = new SqliteConnection(connectionString);
                    using var destination = new SqliteConnection(targetConnectionString);

                    source.Open();
                    destination.Open();
                    source.BackupDatabase(destination);
                }, cancellationToken);

                return target;
            }

            public async Task SeedDatabaseAsync(CancellationToken cancellationToken = default)
            {
                await using var scope = serviceProvider.CreateAsyncScope();

                var seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();

                await seeder.SeedAsync(cancellationToken);
            }
        }
    }
}
