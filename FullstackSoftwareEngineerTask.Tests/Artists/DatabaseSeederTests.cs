using FullstackSoftwareEngineerTask.Domain.Entities;
using FullstackSoftwareEngineerTask.Domain.IRepositories;
using FullstackSoftwareEngineerTask.Domain.Helpers.CommonEnums;
using FullstackSoftwareEngineerTask.Infrastructure.Seeding;

namespace FullstackSoftwareEngineerTask.Tests.Artists;

public class DatabaseSeederTests
{
    [Fact]
    public async Task SeedAsync_WhenRunRepeatedly_DoesNotDuplicateArtists()
    {
        var repository = new FakeArtistRepository();
        var trackRepository = new FakeTrackRepository();
        var unitOfWork = new FakeUnitOfWork(repository, trackRepository);
        var seeder = new DatabaseSeeder(unitOfWork);

        var firstInsertedCount = await seeder.SeedAsync();
        var secondInsertedCount = await seeder.SeedAsync();

        Assert.Equal(12, firstInsertedCount);
        Assert.Equal(0, secondInsertedCount);
        Assert.Equal(3, repository.Artists.Count);
        Assert.Equal(9, trackRepository.Tracks.Count);
        Assert.Equal(2, unitOfWork.SaveChangesCalls);
        Assert.All(trackRepository.Tracks, track => Assert.Contains(repository.Artists, artist => artist.Id == track.ArtistId));
        Assert.All(trackRepository.Tracks, track => Assert.NotEqual(default, track.CreatedAtUtc));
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

    private class FakeTrackRepository : ITrackRepository
    {
        public List<Track> Tracks { get; } = [];
        public IQueryable<Track> Query() => Tracks.AsQueryable();
        public Task<List<Track>> GetAllAsync() => Task.FromResult(Tracks.ToList());
        public ValueTask<Track?> GetByIdAsync(object id, CancellationToken cancellationToken = default) => ValueTask.FromResult(Tracks.FirstOrDefault(track => track.Id.Equals(id)));
        public Task AddAsync(Track entity, CancellationToken cancellationToken = default) { Tracks.Add(entity); return Task.CompletedTask; }
        public void Update(Track entity) { }
        public void Remove(Track entity) => Tracks.Remove(entity);
        public Task<bool> IsrcExistsAsync(string isrc) => Task.FromResult(Tracks.Any(track => track.Isrc == isrc));
        public Task<List<Track>> GetAllAsync(Guid? artistId, string? genre, TrackStatus? status) => Task.FromResult(Tracks.ToList());
    }

    private class FakeUnitOfWork(FakeArtistRepository artists, FakeTrackRepository tracks) : IUnitOfWork
    {
        public IArtistRepository Artist => artists;
        public ITrackRepository Track => tracks;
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
