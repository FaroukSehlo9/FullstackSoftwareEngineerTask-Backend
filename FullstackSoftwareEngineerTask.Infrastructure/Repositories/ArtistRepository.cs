using FullstackSoftwareEngineerTask.Domain.Entities;
using FullstackSoftwareEngineerTask.Domain.IRepositories;
using FullstackSoftwareEngineerTask.Infrastructure.Persistence;
using FullstackSoftwareEngineerTask.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace FullstackSoftwareEngineerTask.Infrastructure.Repositories;

public class ArtistRepository : Repository<Artist>, IArtistRepository
{
    private readonly DBContext _context;

    public ArtistRepository(DBContext context) : base(context) => _context = context;

    public Task<bool> EmailExistsAsync(string email)
    {
        var emailForComparison = email.Trim().ToUpperInvariant();
        return _context.Artists.AnyAsync(
            artist => artist.Email.Trim().ToUpper() == emailForComparison);
    }

    public async Task<(List<Artist> Items, int TotalCount)> GetPageAsync(int page, int pageSize)
    {
        var query = _context.Artists.AsNoTracking().OrderBy(artist => artist.Name);
        var totalCount = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return (items, totalCount);
    }
}
