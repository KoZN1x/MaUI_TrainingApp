using MauiTrainApp.Services.Interfaces;

namespace MauiTrainApp.Services
{
    public sealed class DataChangeTracker : IDataChangeTracker
    {
        private long _version;

        public long Version => Interlocked.Read(ref _version);

        public void NotifyChanged()
        {
            Interlocked.Increment(ref _version);
        }
    }
}
