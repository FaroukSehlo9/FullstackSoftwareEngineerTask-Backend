using FullstackSoftwareEngineerTask.Domain.Entities;
using FullstackSoftwareEngineerTask.Domain.Helpers.CommonEnums;

namespace FullstackSoftwareEngineerTask.Domain.IRepositories;

public interface ITrackRepository : IGenericRepository<Track>
{
    Task<bool> IsrcExistsAsync(string isrc);
    Task<List<Track>> GetAllAsync(Guid? artistId, string? genre, TrackStatus? status);
}
