namespace MauiTrainApp.Services.Interfaces
{
    public interface IWorkoutClock : IDisposable
    {
        event EventHandler? Ticked;

        bool IsRunning { get; }

        void Start();

        void Stop();
    }
}
