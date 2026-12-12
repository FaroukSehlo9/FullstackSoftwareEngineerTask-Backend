using FullstackSoftwareEngineerTask.Domain.IRepositories;
using FullstackSoftwareEngineerTask.Infrastructure.Persistence;
using FullstackSoftwareEngineerTask.Infrastructure.Repositories.Base;
namespace FullstackSoftwareEngineerTask.Infrastructure.Repositories;
public sealed class UnitOfWork(DBContext context) : IUnitOfWork
{
    private readonly Dictionary<Type, object> _repositories = [];
    public IGenericRepository<TEntity> Repository<TEntity>() where TEntity : class
    {
        if (!_repositories.TryGetValue(typeof(TEntity), out var repository))
            _repositories[typeof(TEntity)] = repository = new Repository<TEntity>(context);
        return (IGenericRepository<TEntity>)repository;
    }
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => context.SaveChangesAsync(cancellationToken);
    public void Dispose() => context.Dispose();
}
