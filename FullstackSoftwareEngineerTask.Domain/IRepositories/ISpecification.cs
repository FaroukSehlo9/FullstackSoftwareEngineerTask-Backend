using System.Linq.Expressions;

namespace FullstackSoftwareEngineerTask.Domain.IRepositories;

public interface ISpecification<TEntity>
{
    Expression<Func<TEntity, bool>>? Criteria { get; }
}
