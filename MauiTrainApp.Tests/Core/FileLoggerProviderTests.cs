using MauiTrainApp.Core.Logging;
using Microsoft.Extensions.Logging;

namespace MauiTrainApp.Tests.Core;

public sealed class FileLoggerProviderTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "filelog-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_root))
        {
            Directory.Delete(_root, true);
        }
    }

    [Fact]
    public void Writes_LevelCategoryMessageAndException()
    {
        var path = Path.Combine(_root, "app.log");

        using (var provider = new FileLoggerProvider(path))
        {
            var logger = provider.CreateLogger("Cat");
            logger.LogError(new InvalidOperationException("x"), "failed {Id}", 5);
        }

        var text = File.ReadAllText(path);
        Assert.Contains("Error Cat: failed 5", text);
        Assert.Contains("InvalidOperationException: x", text);
    }

    [Fact]
    public void Rotates_WhenFileExceedsLimit()
    {
        var path = Path.Combine(_root, "app.log");

        using (var provider = new FileLoggerProvider(path, maxBytes: 200))
        {
            var logger = provider.CreateLogger("Cat");
            for (var i = 0; i < 10; i++)
            {
                logger.LogInformation("{Line}", new string('a', 50));
            }
        }

        Assert.True(File.Exists(path + ".1"));
        Assert.True(new FileInfo(path).Length < 200 + 150);
    }

    [Fact]
    public void CreatesMissingDirectory()
    {
        var path = Path.Combine(_root, "nested", "logs", "app.log");

        using (var provider = new FileLoggerProvider(path))
        {
            provider.CreateLogger("Cat").LogInformation("hello");
        }

        Assert.True(File.Exists(path));
    }
}
