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

    public Task<Track?> GetByIdWithArtistAsync(Guid id) =>
        _context.Tracks.Include(track => track.Artist).FirstOrDefaultAsync(track => track.Id == id);

    public Task<Track?> GetFullDetailsByIdAsync(Guid id) =>
        _context.Tracks
            .Include(track => track.Artist)
            .FirstOrDefaultAsync(track => track.Id == id);

    public async Task<List<Track>> GetAllAsync(Guid? artistId, string? genre, TrackStatus? status)
    {
        IQueryable<Track> query = Query().Include(track => track.Artist);
        if (artistId.HasValue)
            query = query.Where(track => track.ArtistId == artistId.Value);
        if (!string.IsNullOrWhiteSpace(genre))
            query = query.Where(track => track.Genre.ToLower() == genre.Trim().ToLower());
        if (status.HasValue)
            query = query.Where(track => track.Status == status.Value);
        return await query.ToListAsync();
    }

    public async Task<(List<Track> Items, int TotalCount)> GetPageAsync(Guid? artistId, string? genre, TrackStatus? status, int page, int pageSize)
    {
        IQueryable<Track> query = _context.Tracks.AsNoTracking().Include(track => track.Artist);
        if (artistId.HasValue)
            query = query.Where(track => track.ArtistId == artistId.Value);
        if (!string.IsNullOrWhiteSpace(genre))
        {
            var normalizedGenre = genre.Trim().ToLower();
            query = query.Where(track => track.Genre.ToLower() == normalizedGenre);
        }
        if (status.HasValue)
            query = query.Where(track => track.Status == status.Value);
        var totalCount = await query.CountAsync();
        var items = await query.OrderBy(track => track.Title)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return (items, totalCount);
    }
}
