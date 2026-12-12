using Microsoft.EntityFrameworkCore;
using FullstackSoftwareEngineerTask.Domain.IRepositories;
using FullstackSoftwareEngineerTask.Infrastructure.Persistence;
namespace FullstackSoftwareEngineerTask.Infrastructure.Repositories.Base;
public class Repository<TEntity>(DBContext context) : IGenericRepository<TEntity> where TEntity : class
{
    protected IQueryable<TEntity> Query() => context.Set<TEntity>().AsNoTracking();
    public Task<List<TEntity>> GetAllAsync() => Query().ToListAsync();
    public ValueTask<TEntity?> GetByIdAsync(object id, CancellationToken cancellationToken = default) => context.Set<TEntity>().FindAsync([id], cancellationToken);
    public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default) => await context.Set<TEntity>().AddAsync(entity, cancellationToken);
    public void Update(TEntity entity) => context.Set<TEntity>().Update(entity);
    public void Remove(TEntity entity) => context.Set<TEntity>().Remove(entity);
}
