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

    public async Task<int> SeedAsync()
    {
        var existingEmails = unitOfWork.Artist.Query()
            .Select(artist => artist.Email.Trim().ToUpper())
            .ToHashSet(StringComparer.Ordinal);
        var insertedCount = 0;

        foreach (var artist in SeedArtists)
        {
            if (!existingEmails.Add(artist.Email.Trim().ToUpperInvariant()))
                continue;

            if (artist.CreatedAtUtc == default)
                artist.CreatedAtUtc = DateTime.UtcNow;

            await unitOfWork.Artist.AddAsync(artist);
            insertedCount++;
        }

        if (insertedCount > 0)
            await unitOfWork.SaveAsync();

        var existingIsrcs = unitOfWork.Track.Query().Select(track => track.Isrc).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var seededTracks = 0;
        foreach (var track in SeedTracks)
        {
            if (!existingIsrcs.Add(track.Isrc))
                continue;
            if (track.CreatedAtUtc == default)
                track.CreatedAtUtc = DateTime.UtcNow;
            await unitOfWork.Track.AddAsync(track);
            seededTracks++;
        }

        if (seededTracks > 0)
            await unitOfWork.SaveAsync();

        var existingDspNames = unitOfWork.Dsp.Query().Select(dsp => dsp.Name.Trim().ToUpperInvariant()).ToHashSet(StringComparer.Ordinal);
        var seededDsps = 0;
        foreach (var dsp in SeedDsps)
        {
            if (!existingDspNames.Add(dsp.Name.Trim().ToUpperInvariant()))
                continue;
            if (dsp.CreatedAtUtc == default)
                dsp.CreatedAtUtc = DateTime.UtcNow;
            await unitOfWork.Dsp.AddAsync(dsp);
            seededDsps++;
        }

        if (seededDsps > 0)
            await unitOfWork.SaveAsync();

        return insertedCount + seededTracks + seededDsps;
    }
}
