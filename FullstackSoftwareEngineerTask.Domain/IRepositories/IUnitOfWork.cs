namespace FullstackSoftwareEngineerTask.Domain.IRepositories;

public interface IUnitOfWork : IDisposable
{
    IArtistRepository Artist { get; }
    ITrackRepository Track { get; }
    IDspRepository Dsp { get; }
    ITrackDistributionRepository TrackDistribution { get; }
    int Save();
    Task SaveAsync();
    bool HasActiveTransaction { get; }
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
