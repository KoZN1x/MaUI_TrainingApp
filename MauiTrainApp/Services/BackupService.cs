using MauiTrainApp.Localization;
using MauiTrainApp.Infrastructure.DI;
using MauiTrainApp.Services.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using Microsoft.Maui.Storage;

namespace MauiTrainApp.Services
{
    internal sealed class BackupService : IBackupService
    {
        private const string BackupFolder = "backup";

        private static readonly string[] LogFiles = ["app.log", "app.log.1"];

        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<BackupService> _logger;

        public BackupService(IServiceProvider serviceProvider, ILogger<BackupService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        public async Task<string> ShareAsync(CancellationToken cancellationToken = default)
        {
            var path = await _serviceProvider.BackupDatabaseAsync(
                Path.Combine(FileSystem.CacheDirectory, BackupFolder),
                cancellationToken);

            var files = new List<ShareFile> { new(path) };
            var backupDirectory = Path.GetDirectoryName(path)!;

            // Share copies: the live log is being written to.
            foreach (var name in LogFiles)
            {
                var source = Path.Combine(FileSystem.AppDataDirectory, "logs", name);
                if (!File.Exists(source))
                {
                    continue;
                }

                var copy = Path.Combine(backupDirectory, name);

                try
                {
                    using (var input = new FileStream(source, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    using (var output = new FileStream(copy, FileMode.Create, FileAccess.Write))
                    {
                        await input.CopyToAsync(output, cancellationToken);
                    }
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    _logger.LogWarning(ex, "Could not copy log file {LogFile} for the backup", name);

                    continue;
                }

                files.Add(new ShareFile(copy));
            }

            await Share.Default.RequestAsync(new ShareMultipleFilesRequest
            {
                Title = AppText.BackupShareTitle,
                Files = files
            });

            return Path.GetFileName(path);
        }
    }
}
