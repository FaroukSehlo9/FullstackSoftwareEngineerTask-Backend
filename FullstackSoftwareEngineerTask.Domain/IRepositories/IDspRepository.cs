using FullstackSoftwareEngineerTask.Domain.Entities;

namespace FullstackSoftwareEngineerTask.Domain.IRepositories;

public interface IDspRepository : IGenericRepository<Dsp>
{
    Task<List<Dsp>> GetByIdsAsync(IEnumerable<Guid> ids);
}
