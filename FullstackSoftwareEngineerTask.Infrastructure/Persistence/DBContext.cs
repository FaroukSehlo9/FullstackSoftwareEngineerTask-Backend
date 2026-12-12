using Microsoft.EntityFrameworkCore;
using FullstackSoftwareEngineerTask.Domain.Entities;
namespace FullstackSoftwareEngineerTask.Infrastructure.Persistence;
public class DBContext(DbContextOptions<DBContext> options) : DbContext(options)
{
    public DbSet<Artist> Artists => Set<Artist>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Artist>(entity =>
        {
            entity.ToTable("Artists");
            entity.HasKey(artist => artist.Id);
            entity.Property(artist => artist.Name).IsRequired().HasMaxLength(200);
            entity.Property(artist => artist.Email).IsRequired().HasMaxLength(320);
            entity.Property(artist => artist.Country).IsRequired().HasMaxLength(100);
            entity.Property(artist => artist.CreatedBy);
            entity.Property(artist => artist.CreatedAtUtc).IsRequired();
            entity.HasIndex(artist => artist.Email).IsUnique();
        });
    }
}
