namespace MauiTrainApp.Services.Interfaces
{
    public interface IDataChangeTracker
    {
        long Version { get; }

        void NotifyChanged();
    }
}
