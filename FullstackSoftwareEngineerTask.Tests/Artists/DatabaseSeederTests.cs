using FullstackSoftwareEngineerTask.Domain.Entities;
using FullstackSoftwareEngineerTask.Domain.IRepositories;
using FullstackSoftwareEngineerTask.Infrastructure.Seeding;

namespace FullstackSoftwareEngineerTask.Tests.Artists;

public class DatabaseSeederTests
{
    [Fact]
    public async Task SeedAsync_WhenRunRepeatedly_DoesNotDuplicateArtists()
    {
        var repository = new FakeArtistRepository();
        var unitOfWork = new FakeUnitOfWork(repository);
        var seeder = new DatabaseSeeder(unitOfWork);

        var firstInsertedCount = await seeder.SeedAsync();
        var secondInsertedCount = await seeder.SeedAsync();

        Assert.Equal(3, firstInsertedCount);
        Assert.Equal(0, secondInsertedCount);
        Assert.Equal(3, repository.Artists.Count);
        Assert.Equal(1, unitOfWork.SaveChangesCalls);
    }

    private class FakeArtistRepository : IArtistRepository
    {
        public List<Artist> Artists { get; } = [];
        public IQueryable<Artist> Query() => Artists.AsQueryable();
        public Task<List<Artist>> GetAllAsync() => Task.FromResult(Artists.ToList());

        public ValueTask<Artist?> GetByIdAsync(object id, CancellationToken cancellationToken = default) =>
            ValueTask.FromResult(Artists.FirstOrDefault(artist => artist.Id.Equals(id)));

        public Task AddAsync(Artist entity, CancellationToken cancellationToken = default)
        {
            Artists.Add(entity);
            return Task.CompletedTask;
        }

        public void Update(Artist entity)
        {
            var index = Artists.FindIndex(artist => artist.Id == entity.Id);
            if (index >= 0)
                Artists[index] = entity;
        }

        public void Remove(Artist entity) => Artists.Remove(entity);

        public Task<bool> EmailExistsAsync(string email) =>
            Task.FromResult(Artists.Any(artist => string.Equals(artist.Email.Trim(), email.Trim(), StringComparison.OrdinalIgnoreCase)));
    }

    private class FakeUnitOfWork(FakeArtistRepository artists) : IUnitOfWork
    {
        public IArtistRepository Artist => artists;
        public int SaveChangesCalls { get; private set; }
        public bool HasActiveTransaction => false;

        public int Save() => artists.Artists.Count;
        public Task SaveAsync() => SaveChangesAsync();

        public IGenericRepository<TEntity> Repository<TEntity>() where TEntity : class =>
            throw new NotSupportedException("The seeder only uses the Artist repository.");

        public Task SaveChangesAsync()
        {
            SaveChangesCalls++;
            return Task.CompletedTask;
        }

        public Task BeginTransactionAsync() => throw new NotSupportedException();
        public Task CommitTransactionAsync() => throw new NotSupportedException();
        public Task RollbackTransactionAsync() => throw new NotSupportedException();

        public void Dispose() { }
    }
}
