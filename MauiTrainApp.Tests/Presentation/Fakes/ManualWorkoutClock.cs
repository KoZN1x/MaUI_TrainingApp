using MauiTrainApp.Services.Interfaces;

namespace MauiTrainApp.Tests.Presentation.Fakes;

public sealed class ManualWorkoutClock : IWorkoutClock
{
    public event EventHandler? Ticked;

    public bool IsRunning { get; private set; }

    public int StartCount { get; private set; }

    public int StopCount { get; private set; }

    public void Start()
    {
        StartCount++;
        IsRunning = true;
    }

    public void Stop()
    {
        StopCount++;
        IsRunning = false;
    }

    public void Tick() => Ticked?.Invoke(this, EventArgs.Empty);

    public void Dispose()
    {
    }
}
