using FullstackSoftwareEngineerTask.Domain.Entities;
using FullstackSoftwareEngineerTask.Domain.IRepositories;
using FullstackSoftwareEngineerTask.Domain.Helpers.CommonEnums;
using FullstackSoftwareEngineerTask.Infrastructure.Seeding;

namespace FullstackSoftwareEngineerTask.Tests.Artists;

public class DatabaseSeederTests
{
    [Fact]
    public async Task SeedAsync_WhenRunRepeatedly_SeedsCleanBaselineAndDoesNotDuplicateRows()
    {
        var repository = new FakeArtistRepository();
        var trackRepository = new FakeTrackRepository();
        var dspRepository = new FakeDspRepository();
        var distributionRepository = new FakeTrackDistributionRepository();
        var unitOfWork = new FakeUnitOfWork(repository, trackRepository, dspRepository, distributionRepository);
        var seeder = new DatabaseSeeder(unitOfWork);

        var firstCounts = await seeder.SeedAsync();
        var secondCounts = await seeder.SeedAsync();

        Assert.Equal(new DatabaseSeedCounts(3, 9, 3, 3), firstCounts);
        Assert.Equal(new DatabaseSeedCounts(0, 0, 0, 0), secondCounts);
        Assert.Equal(3, repository.Artists.Count);
        Assert.Equal(9, trackRepository.Tracks.Count);
        Assert.Equal(3, dspRepository.Dsps.Count);
        Assert.Equal(4, unitOfWork.SaveChangesCalls);
        Assert.All(trackRepository.Tracks, track => Assert.Contains(repository.Artists, artist => artist.Id == track.ArtistId));
        Assert.All(trackRepository.Tracks, track => Assert.NotEqual(default, track.CreatedAtUtc));
        Assert.All(dspRepository.Dsps, dsp => Assert.NotEqual(default, dsp.CreatedAtUtc));
        Assert.Equal(3, distributionRepository.Distributions.Count);
        Assert.All(distributionRepository.Distributions, distribution => Assert.Equal(DistributionStatus.Live, distribution.Status));
        Assert.All(trackRepository.Tracks.Where(track => track.Status == TrackStatus.Distributed), track =>
            Assert.Contains(distributionRepository.Distributions, distribution => distribution.TrackId == track.Id));
    }

    private class FakeArtistRepository : IArtistRepository
    {
        public List<Artist> Artists { get; } = [];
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
        public Task<(List<Artist> Items, int TotalCount)> GetPageAsync(int page, int pageSize) =>
            Task.FromResult((Artists.Skip((page - 1) * pageSize).Take(pageSize).ToList(), Artists.Count));
    }

    private class FakeTrackRepository : ITrackRepository
    {
        public List<Track> Tracks { get; } = [];
        public Task<List<Track>> GetAllAsync() => Task.FromResult(Tracks.ToList());
        public ValueTask<Track?> GetByIdAsync(object id, CancellationToken cancellationToken = default) => ValueTask.FromResult(Tracks.FirstOrDefault(track => track.Id.Equals(id)));
        public Task AddAsync(Track entity, CancellationToken cancellationToken = default) { Tracks.Add(entity); return Task.CompletedTask; }
        public void Update(Track entity) { }
        public void Remove(Track entity) => Tracks.Remove(entity);
        public Task<bool> IsrcExistsAsync(string isrc) => Task.FromResult(Tracks.Any(track => track.Isrc == isrc));
        public Task<List<Track>> GetAllAsync(Guid? artistId, string? genre, TrackStatus? status) => Task.FromResult(Tracks.ToList());
        public Task<Track?> GetByIdWithArtistAsync(Guid id) => Task.FromResult(Tracks.FirstOrDefault(track => track.Id == id));
        public Task<Track?> GetFullDetailsByIdAsync(Guid id) => Task.FromResult(Tracks.FirstOrDefault(track => track.Id == id));
        public Task<(List<Track> Items, int TotalCount)> GetPageAsync(Guid? artistId, string? genre, TrackStatus? status, int page, int pageSize)
        {
            var items = Tracks.AsEnumerable();
            if (artistId.HasValue) items = items.Where(track => track.ArtistId == artistId.Value);
            if (!string.IsNullOrWhiteSpace(genre)) items = items.Where(track => track.Genre.Equals(genre, StringComparison.OrdinalIgnoreCase));
            if (status.HasValue) items = items.Where(track => track.Status == status.Value);
            var result = items.ToList();
            return Task.FromResult((result.Skip((page - 1) * pageSize).Take(pageSize).ToList(), result.Count));
        }
    }

    private class FakeDspRepository : IDspRepository
    {
        public List<Dsp> Dsps { get; } = [];
        public Task<List<Dsp>> GetAllAsync() => Task.FromResult(Dsps.ToList());
        public Task<(List<Dsp> Items, int TotalCount)> GetPageAsync(int page, int pageSize) =>
            Task.FromResult((Dsps.OrderBy(dsp => dsp.Name).Skip((page - 1) * pageSize).Take(pageSize).ToList(), Dsps.Count));
        public ValueTask<Dsp?> GetByIdAsync(object id, CancellationToken cancellationToken = default) => ValueTask.FromResult(Dsps.FirstOrDefault(dsp => dsp.Id.Equals(id)));
        public Task AddAsync(Dsp entity, CancellationToken cancellationToken = default) { Dsps.Add(entity); return Task.CompletedTask; }
        public void Update(Dsp entity) { }
        public void Remove(Dsp entity) => Dsps.Remove(entity);
        public Task<List<Dsp>> GetByIdsAsync(IEnumerable<Guid> ids) => Task.FromResult(Dsps.Where(dsp => ids.Contains(dsp.Id)).ToList());
    }

    private class FakeTrackDistributionRepository : ITrackDistributionRepository
    {
        public List<TrackDistribution> Distributions { get; } = [];
        public Task<List<TrackDistribution>> GetAllAsync() => Task.FromResult(Distributions.ToList());
        public ValueTask<TrackDistribution?> GetByIdAsync(object id, CancellationToken cancellationToken = default) => ValueTask.FromResult(Distributions.FirstOrDefault(distribution => distribution.Id.Equals(id)));
        public Task AddAsync(TrackDistribution entity, CancellationToken cancellationToken = default) { Distributions.Add(entity); return Task.CompletedTask; }
        public void Update(TrackDistribution entity) { }
        public void Remove(TrackDistribution entity) => Distributions.Remove(entity);
        public Task<List<TrackDistribution>> GetByTrackIdAsync(Guid trackId) => Task.FromResult(Distributions.Where(distribution => distribution.TrackId == trackId).ToList());
        public Task<bool> ExistsAsync(Guid trackId, Guid dspId) => Task.FromResult(Distributions.Any(distribution => distribution.TrackId == trackId && distribution.DspId == dspId));
    }

    private class FakeUnitOfWork(FakeArtistRepository artists, FakeTrackRepository tracks, FakeDspRepository dsps, FakeTrackDistributionRepository distributions) : IUnitOfWork
    {
        public IArtistRepository Artist => artists;
        public ITrackRepository Track => tracks;
        public IDspRepository Dsp => dsps;
        public ITrackDistributionRepository TrackDistribution => distributions;
        public int SaveChangesCalls { get; private set; }
        public bool HasActiveTransaction => false;

        public int Save() => artists.Artists.Count;
        public Task SaveAsync() => SaveChangesAsync();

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
