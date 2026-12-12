using FullstackSoftwareEngineerTask.Domain.Entities;

namespace FullstackSoftwareEngineerTask.Domain.IRepositories;

public interface IArtistRepository : IGenericRepository<Artist>
{
    Task<bool> EmailExistsAsync(string email);
    Task<(List<Artist> Items, int TotalCount)> GetPageAsync(int page, int pageSize);
}
