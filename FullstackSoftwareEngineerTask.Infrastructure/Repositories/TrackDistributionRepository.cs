using FullstackSoftwareEngineerTask.Domain.Entities;
using FullstackSoftwareEngineerTask.Domain.IRepositories;
using FullstackSoftwareEngineerTask.Infrastructure.Persistence;
using FullstackSoftwareEngineerTask.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace FullstackSoftwareEngineerTask.Infrastructure.Repositories;

public class TrackDistributionRepository : Repository<TrackDistribution>, ITrackDistributionRepository
{
    private readonly DBContext _context;

    public TrackDistributionRepository(DBContext context) : base(context) => _context = context;

    public Task<List<TrackDistribution>> GetByTrackIdAsync(Guid trackId) =>
        _context.TrackDistributions.AsNoTracking().Include(distribution => distribution.Dsp)
            .Where(distribution => distribution.TrackId == trackId).ToListAsync();

    public Task<bool> ExistsAsync(Guid trackId, Guid dspId) =>
        _context.TrackDistributions.AnyAsync(distribution => distribution.TrackId == trackId && distribution.DspId == dspId);
}
