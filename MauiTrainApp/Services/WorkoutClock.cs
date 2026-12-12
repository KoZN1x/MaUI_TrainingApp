using MauiTrainApp.Services.Interfaces;

namespace MauiTrainApp.Services;

internal sealed class WorkoutClock : IWorkoutClock
{
    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(1);

    private IDispatcherTimer? _timer;

    // Invariant: Stop/Dispose win over a Start still queued on the dispatcher.
    // Start may be called off the UI thread, so the intent is volatile.
    private volatile bool _wantsRunning;
    private volatile bool _disposed;

    public event EventHandler? Ticked;

    public bool IsRunning => _timer?.IsRunning ?? false;

    public void Start()
    {
        if (_disposed)
        {
            return;
        }

        _wantsRunning = true;

        var dispatcher = GetDispatcher();

        if (dispatcher is { IsDispatchRequired: true })
        {
            dispatcher.Dispatch(StartCore);

            return;
        }

        StartCore();
    }

    public void Stop()
    {
        _wantsRunning = false;
        _timer?.Stop();
    }

    public void Dispose()
    {
        _disposed = true;
        Stop();

        if (_timer is not null)
        {
            _timer.Tick -= OnTick;
            _timer = null;
        }
    }

    private static IDispatcher? GetDispatcher()
    {
        return Microsoft.Maui.Controls.Application.Current?.Dispatcher
            ?? Dispatcher.GetForCurrentThread();
    }

    private void StartCore()
    {
        if (!_wantsRunning || _disposed || IsRunning)
        {
            return;
        }

        _timer ??= CreateTimer();
        _timer?.Start();

        Ticked?.Invoke(this, EventArgs.Empty);
    }

    private IDispatcherTimer? CreateTimer()
    {
        var dispatcher = GetDispatcher();

        if (dispatcher is null)
        {
            return null;
        }

        var timer = dispatcher.CreateTimer();
        timer.Interval = Interval;
        timer.IsRepeating = true;
        timer.Tick += OnTick;

        return timer;
    }

    private void OnTick(object? sender, EventArgs e)
    {
        Ticked?.Invoke(this, EventArgs.Empty);
    }
}
