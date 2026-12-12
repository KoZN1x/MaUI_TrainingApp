using MauiTrainApp.Services.Interfaces;
using Microsoft.Maui.Dispatching;

namespace MauiTrainApp.Services
{
    internal sealed class WorkoutClock : IWorkoutClock
    {
        private static readonly TimeSpan Interval = TimeSpan.FromSeconds(1);

        private IDispatcherTimer? _timer;

        public event EventHandler? Ticked;

        public bool IsRunning => _timer?.IsRunning ?? false;

        public void Start()
        {
            if (IsRunning)
            {
                return;
            }

            _timer ??= CreateTimer();
            _timer?.Start();

            Ticked?.Invoke(this, EventArgs.Empty);
        }

        public void Stop()
        {
            _timer?.Stop();
        }

        public void Dispose()
        {
            Stop();

            if (_timer is not null)
            {
                _timer.Tick -= OnTick;
                _timer = null;
            }
        }

        private IDispatcherTimer? CreateTimer()
        {
            var dispatcher = Microsoft.Maui.Controls.Application.Current?.Dispatcher
                ?? Dispatcher.GetForCurrentThread();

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
}
