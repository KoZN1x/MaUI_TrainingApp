using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace MauiTrainApp.Core.Logging;

public static class FileLoggingExtensions
{
    extension(ILoggingBuilder builder)
    {
        public ILoggingBuilder AddFile(string path)
        {
            builder.AddFilter<FileLoggerProvider>("Microsoft.EntityFrameworkCore", LogLevel.Warning);
            builder.AddFilter<FileLoggerProvider>(null, LogLevel.Information);
            builder.Services.AddSingleton<ILoggerProvider>(new FileLoggerProvider(path));

            return builder;
        }
    }
}
