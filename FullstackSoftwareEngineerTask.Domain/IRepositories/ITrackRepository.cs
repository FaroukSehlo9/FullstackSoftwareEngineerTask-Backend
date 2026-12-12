using FullstackSoftwareEngineerTask.Domain.Entities;
using FullstackSoftwareEngineerTask.Domain.Helpers.CommonEnums;

namespace FullstackSoftwareEngineerTask.Domain.IRepositories;

public interface ITrackRepository : IGenericRepository<Track>
{
    Task<bool> IsrcExistsAsync(string isrc);
    Task<List<Track>> GetAllAsync(Guid? artistId, string? genre, TrackStatus? status);
    Task<Track?> GetByIdWithArtistAsync(Guid id);
    Task<Track?> GetFullDetailsByIdAsync(Guid id);
    Task<(List<Track> Items, int TotalCount)> GetPageAsync(Guid? artistId, string? genre, TrackStatus? status, int page, int pageSize);
}
