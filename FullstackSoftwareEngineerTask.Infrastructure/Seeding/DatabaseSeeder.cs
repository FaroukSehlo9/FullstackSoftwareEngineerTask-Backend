using FullstackSoftwareEngineerTask.Domain.Entities;
using FullstackSoftwareEngineerTask.Domain.IRepositories;
using FullstackSoftwareEngineerTask.Domain.Helpers.CommonEnums;

namespace FullstackSoftwareEngineerTask.Infrastructure.Seeding;

public class DatabaseSeeder(IUnitOfWork unitOfWork)
{
    private static readonly Artist[] SeedArtists =
    [
        new()
        {
            Id = Guid.Parse("10000000-0000-0000-0000-000000000001"),
            Name = "Amal Al-Kuwari",
            Email = "amal.alkuwari@example.com",
            Country = "Qatar"
        },
        new()
        {
            Id = Guid.Parse("10000000-0000-0000-0000-000000000002"),
            Name = "Youssef Nassar",
            Email = "youssef.nassar@example.com",
            Country = "Egypt"
        },
        new()
        {
            Id = Guid.Parse("10000000-0000-0000-0000-000000000003"),
            Name = "Layla Haddad",
            Email = "layla.haddad@example.com",
            Country = "Jordan"
        }
    ];

    private static readonly Track[] SeedTracks =
    [
        new() { Id = Guid.Parse("20000000-0000-0000-0000-000000000001"), ArtistId = Guid.Parse("10000000-0000-0000-0000-000000000001"), Title = "Desert Lights", Isrc = "QZABC2600001", ReleaseDate = new DateOnly(2026, 1, 15), Genre = "Pop", Status = TrackStatus.Distributed },
        new() { Id = Guid.Parse("20000000-0000-0000-0000-000000000002"), ArtistId = Guid.Parse("10000000-0000-0000-0000-000000000002"), Title = "Nile Morning", Isrc = "QZABC2600002", ReleaseDate = new DateOnly(2026, 2, 10), Genre = "Jazz", Status = TrackStatus.Submitted },
        new() { Id = Guid.Parse("20000000-0000-0000-0000-000000000003"), ArtistId = Guid.Parse("10000000-0000-0000-0000-000000000003"), Title = "Olive Tree", Isrc = "QZABC2600003", ReleaseDate = new DateOnly(2026, 3, 5), Genre = "Pop", Status = TrackStatus.Draft },
        new() { Id = Guid.Parse("20000000-0000-0000-0000-000000000004"), ArtistId = Guid.Parse("10000000-0000-0000-0000-000000000001"), Title = "Cairo Afterglow", Isrc = "QZABC2600004", ReleaseDate = new DateOnly(2026, 4, 12), Genre = "Arabic Pop", Status = TrackStatus.Draft },
        new() { Id = Guid.Parse("20000000-0000-0000-0000-000000000005"), ArtistId = Guid.Parse("10000000-0000-0000-0000-000000000002"), Title = "Neon Courtyard", Isrc = "QZABC2600005", ReleaseDate = new DateOnly(2026, 5, 8), Genre = "Electronic", Status = TrackStatus.Submitted },
        new() { Id = Guid.Parse("20000000-0000-0000-0000-000000000006"), ArtistId = Guid.Parse("10000000-0000-0000-0000-000000000003"), Title = "Old City Cypher", Isrc = "QZABC2600006", ReleaseDate = new DateOnly(2026, 6, 19), Genre = "Hip-Hop", Status = TrackStatus.Distributed },
        new() { Id = Guid.Parse("20000000-0000-0000-0000-000000000007"), ArtistId = Guid.Parse("10000000-0000-0000-0000-000000000001"), Title = "Paper Moons", Isrc = "QZABC2600007", ReleaseDate = new DateOnly(2026, 7, 3), Genre = "Indie", Status = TrackStatus.Draft },
        new() { Id = Guid.Parse("20000000-0000-0000-0000-000000000008"), ArtistId = Guid.Parse("10000000-0000-0000-0000-000000000002"), Title = "Nile Strings", Isrc = "QZABC2600008", ReleaseDate = new DateOnly(2026, 8, 21), Genre = "Classical Fusion", Status = TrackStatus.Submitted },
        new() { Id = Guid.Parse("20000000-0000-0000-0000-000000000009"), ArtistId = Guid.Parse("10000000-0000-0000-0000-000000000003"), Title = "Saffron Sky", Isrc = "QZABC2600009", ReleaseDate = new DateOnly(2026, 9, 14), Genre = "Arabic Pop", Status = TrackStatus.Distributed }
    ];

    private static readonly Dsp[] SeedDsps =
    [
        new() { Id = Guid.Parse("30000000-0000-0000-0000-000000000001"), Name = "Spotify" },
        new() { Id = Guid.Parse("30000000-0000-0000-0000-000000000002"), Name = "Apple Music" },
        new() { Id = Guid.Parse("30000000-0000-0000-0000-000000000003"), Name = "YouTube" }
    ];

    private static readonly (Guid Id, string TrackIsrc, string DspName)[] SeedDistributions =
    [
        (Guid.Parse("40000000-0000-0000-0000-000000000001"), "QZABC2600001", "Spotify"),
        (Guid.Parse("40000000-0000-0000-0000-000000000002"), "QZABC2600006", "Spotify"),
        (Guid.Parse("40000000-0000-0000-0000-000000000003"), "QZABC2600009", "Apple Music")
    ];

    public async Task<DatabaseSeedCounts> SeedAsync()
    {
        var artists = await unitOfWork.Artist.GetAllAsync();
        var artistIds = new Dictionary<Guid, Guid>();
        var artistCount = 0;

        foreach (var artist in SeedArtists)
        {
            var email = Normalize(artist.Email);
            var existing = artists.FirstOrDefault(item => Normalize(item.Email) == email);
            if (existing is not null)
            {
                if (Normalize(existing.Email) == email)
                    artistIds[artist.Id] = existing.Id;
                continue;
            }
            if (artists.Any(item => item.Id == artist.Id))
                continue;

            var seeded = new Artist { Id = artist.Id, Name = artist.Name, Email = artist.Email, Country = artist.Country, CreatedAtUtc = DateTime.UtcNow };
            await unitOfWork.Artist.AddAsync(seeded);
            artists.Add(seeded);
            artistIds[artist.Id] = seeded.Id;
            artistCount++;
        }

        if (artistCount > 0)
            await unitOfWork.SaveAsync();

        var tracks = await unitOfWork.Track.GetAllAsync();
        var trackIdsByIsrc = new Dictionary<string, Guid>(StringComparer.OrdinalIgnoreCase);
        var trackCount = 0;
        foreach (var track in SeedTracks)
        {
            var existing = tracks.FirstOrDefault(item => string.Equals(item.Isrc, track.Isrc, StringComparison.OrdinalIgnoreCase));
            if (existing is not null)
            {
                if (string.Equals(existing.Isrc, track.Isrc, StringComparison.OrdinalIgnoreCase))
                    trackIdsByIsrc[track.Isrc] = existing.Id;
                continue;
            }
            if (tracks.Any(item => item.Id == track.Id))
                continue;
            if (!artistIds.TryGetValue(track.ArtistId, out var artistId))
                continue;
            var seeded = new Track
            {
                Id = track.Id, ArtistId = artistId, Title = track.Title, Isrc = track.Isrc,
                ReleaseDate = track.ReleaseDate, Genre = track.Genre, Status = track.Status,
                CreatedAtUtc = DateTime.UtcNow
            };
            await unitOfWork.Track.AddAsync(seeded);
            tracks.Add(seeded);
            trackIdsByIsrc[track.Isrc] = seeded.Id;
            trackCount++;
        }

        if (trackCount > 0)
            await unitOfWork.SaveAsync();

        var dsps = await unitOfWork.Dsp.GetAllAsync();
        var dspIdsByName = new Dictionary<string, Guid>(StringComparer.OrdinalIgnoreCase);
        var dspCount = 0;
        foreach (var dsp in SeedDsps)
        {
            var existing = dsps.FirstOrDefault(item => Normalize(item.Name) == Normalize(dsp.Name));
            if (existing is not null)
            {
                if (Normalize(existing.Name) == Normalize(dsp.Name))
                    dspIdsByName[dsp.Name] = existing.Id;
                continue;
            }
            if (dsps.Any(item => item.Id == dsp.Id))
                continue;
            var seeded = new Dsp { Id = dsp.Id, Name = dsp.Name, CreatedAtUtc = DateTime.UtcNow };
            await unitOfWork.Dsp.AddAsync(seeded);
            dsps.Add(seeded);
            dspIdsByName[dsp.Name] = seeded.Id;
            dspCount++;
        }

        if (dspCount > 0)
            await unitOfWork.SaveAsync();

        var distributions = await unitOfWork.TrackDistribution.GetAllAsync();
        var distributionCount = 0;
        foreach (var seededDistribution in SeedDistributions)
        {
            if (!trackIdsByIsrc.TryGetValue(seededDistribution.TrackIsrc, out var trackId) ||
                !dspIdsByName.TryGetValue(seededDistribution.DspName, out var dspId))
                continue;
            if (distributions.Any(item => item.Id == seededDistribution.Id || item.TrackId == trackId && item.DspId == dspId))
                continue;
            var now = DateTime.UtcNow;
            var distribution = new TrackDistribution
            {
                Id = seededDistribution.Id, TrackId = trackId, DspId = dspId, SubmittedAt = now,
                Status = DistributionStatus.Live, CreatedAtUtc = now
            };
            await unitOfWork.TrackDistribution.AddAsync(distribution);
            distributions.Add(distribution);
            distributionCount++;
        }
        if (distributionCount > 0)
            await unitOfWork.SaveAsync();

        return new DatabaseSeedCounts(artistCount, trackCount, dspCount, distributionCount);
    }

    private static string Normalize(string value) => value.Trim().ToUpperInvariant();
}

public record DatabaseSeedCounts(int Artists, int Tracks, int Dsps, int Distributions);
