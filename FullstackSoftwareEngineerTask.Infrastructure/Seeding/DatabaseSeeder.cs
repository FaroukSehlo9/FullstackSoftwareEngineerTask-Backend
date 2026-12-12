using FullstackSoftwareEngineerTask.Domain.Entities;
using FullstackSoftwareEngineerTask.Domain.IRepositories;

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

        return insertedCount;
    }
}
