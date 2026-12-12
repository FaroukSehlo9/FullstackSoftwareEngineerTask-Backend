using FullstackSoftwareEngineerTask.Domain.Entities;
using FullstackSoftwareEngineerTask.Domain.IRepositories;
using FullstackSoftwareEngineerTask.Domain.Helpers.CommonEnums;
using FullstackSoftwareEngineerTask.Infrastructure.Persistence;
using FullstackSoftwareEngineerTask.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace FullstackSoftwareEngineerTask.Infrastructure.Repositories;

public class TrackRepository : Repository<Track>, ITrackRepository
{
    private readonly DBContext _context;

    public TrackRepository(DBContext context) : base(context) => _context = context;

    public Task<bool> IsrcExistsAsync(string isrc) =>
        _context.Tracks.AnyAsync(track => track.Isrc == isrc);

    public async Task<List<Track>> GetAllAsync(Guid? artistId, string? genre, TrackStatus? status)
    {
        var query = Query();
        if (artistId.HasValue)
            query = query.Where(track => track.ArtistId == artistId.Value);
        if (!string.IsNullOrWhiteSpace(genre))
            query = query.Where(track => track.Genre.ToLower() == genre.Trim().ToLower());
        if (status.HasValue)
            query = query.Where(track => track.Status == status.Value);
        return await query.ToListAsync();
    }
}
