using FullstackSoftwareEngineerTask.Application.IService;
using FullstackSoftwareEngineerTask.Domain.IRepositories;

namespace FullstackSoftwareEngineerTask.Application.Service;

public sealed class GenericService<TEntity>(IUnitOfWork unitOfWork) : IGenericService<TEntity>
    where TEntity : class
{
    private readonly IGenericRepository<TEntity> _repository = unitOfWork.Repository<TEntity>();

    public IQueryable<TEntity> Query() => _repository.Query();
    public ValueTask<TEntity?> GetByIdAsync(object id, CancellationToken cancellationToken = default) =>
        _repository.GetByIdAsync(id, cancellationToken);
    public async Task<TEntity> AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        await _repository.AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return entity;
    }
    public void Update(TEntity entity) => _repository.Update(entity);
    public void Remove(TEntity entity) => _repository.Remove(entity);
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        unitOfWork.SaveChangesAsync(cancellationToken);
}
