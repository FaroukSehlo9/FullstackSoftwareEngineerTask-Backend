using FullstackSoftwareEngineerTask.Domain.Entities;
using FullstackSoftwareEngineerTask.Domain.IRepositories;
using FullstackSoftwareEngineerTask.Infrastructure.Persistence;
using FullstackSoftwareEngineerTask.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace FullstackSoftwareEngineerTask.Infrastructure.Repositories;

public class DspRepository : Repository<Dsp>, IDspRepository
{
    private readonly DBContext _context;

    public DspRepository(DBContext context) : base(context) => _context = context;

    public Task<List<Dsp>> GetByIdsAsync(IEnumerable<Guid> ids)
    {
        var dspIds = ids.Distinct().ToList();
        return _context.Dsps.Where(dsp => dspIds.Contains(dsp.Id)).ToListAsync();
    }

    public async Task<(List<Dsp> Items, int TotalCount)> GetPageAsync(int page, int pageSize)
    {
        var query = _context.Dsps.AsNoTracking().OrderBy(dsp => dsp.Name);
        var totalCount = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return (items, totalCount);
    }
}
