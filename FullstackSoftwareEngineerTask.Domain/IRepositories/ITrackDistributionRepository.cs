using FullstackSoftwareEngineerTask.Domain.Entities;

namespace FullstackSoftwareEngineerTask.Domain.IRepositories;

public interface ITrackDistributionRepository : IGenericRepository<TrackDistribution>
{
    Task<List<TrackDistribution>> GetByTrackIdAsync(Guid trackId);
    Task<bool> ExistsAsync(Guid trackId, Guid dspId);
}
