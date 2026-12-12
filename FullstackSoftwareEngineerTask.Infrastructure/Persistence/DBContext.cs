using Microsoft.EntityFrameworkCore;
using FullstackSoftwareEngineerTask.Domain.Entities;
namespace FullstackSoftwareEngineerTask.Infrastructure.Persistence;
public class DBContext(DbContextOptions<DBContext> options) : DbContext(options)
{
    public DbSet<Artist> Artists => Set<Artist>();
    public DbSet<Track> Tracks => Set<Track>();
    public DbSet<Dsp> Dsps => Set<Dsp>();
    public DbSet<TrackDistribution> TrackDistributions => Set<TrackDistribution>();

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
        modelBuilder.Entity<Track>(entity =>
        {
            entity.ToTable("Tracks");
            entity.HasKey(track => track.Id);
            entity.Property(track => track.Title).IsRequired().HasMaxLength(200);
            entity.Property(track => track.Isrc).IsRequired().HasMaxLength(12);
            entity.Property(track => track.Genre).IsRequired().HasMaxLength(100);
            entity.Property(track => track.Status).IsRequired();
            entity.Property(track => track.CreatedAtUtc).IsRequired();
            entity.HasIndex(track => track.Isrc).IsUnique();
            entity.HasOne(track => track.Artist).WithMany().HasForeignKey(track => track.ArtistId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<Dsp>(entity =>
        {
            entity.ToTable("Dsps");
            entity.HasKey(dsp => dsp.Id);
            entity.Property(dsp => dsp.Name).IsRequired().HasMaxLength(100);
            entity.Property(dsp => dsp.CreatedAtUtc).IsRequired();
            entity.HasIndex(dsp => dsp.Name).IsUnique();
        });
        modelBuilder.Entity<TrackDistribution>(entity =>
        {
            entity.ToTable("TrackDistributions");
            entity.HasKey(distribution => distribution.Id);
            entity.Property(distribution => distribution.SubmittedAt).IsRequired();
            entity.Property(distribution => distribution.Status).IsRequired();
            entity.Property(distribution => distribution.CreatedAtUtc).IsRequired();
            entity.HasIndex(distribution => new { distribution.TrackId, distribution.DspId }).IsUnique();
            entity.HasOne(distribution => distribution.Track).WithMany().HasForeignKey(distribution => distribution.TrackId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(distribution => distribution.Dsp).WithMany().HasForeignKey(distribution => distribution.DspId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
