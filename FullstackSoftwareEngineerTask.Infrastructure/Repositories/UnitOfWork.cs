using FullstackSoftwareEngineerTask.Domain.Entities;
using FullstackSoftwareEngineerTask.Domain.IRepositories;
using FullstackSoftwareEngineerTask.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Storage;

namespace FullstackSoftwareEngineerTask.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly DBContext _context;
    private IDbContextTransaction? _transaction;

    public UnitOfWork(DBContext context, IArtistRepository artist, ITrackRepository track,
        IDspRepository dsp, ITrackDistributionRepository trackDistribution)
    {
        _context = context;
        Artist = artist;
        Track = track;
        Dsp = dsp;
        TrackDistribution = trackDistribution;
    }

    public IArtistRepository Artist { get; }
    public ITrackRepository Track { get; }
    public IDspRepository Dsp { get; }
    public ITrackDistributionRepository TrackDistribution { get; }
    public bool HasActiveTransaction => _transaction is not null;

    public int Save() => _context.SaveChanges();

    public async Task SaveAsync() => await _context.SaveChangesAsync();

    public async Task BeginTransactionAsync()
    {
        if (HasActiveTransaction)
            throw new InvalidOperationException("A transaction is already active.");

        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        if (_transaction is null)
            throw new InvalidOperationException("There is no active transaction to commit.");

        try
        {
            await _transaction.CommitAsync();
        }
        finally
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync()
    {
        if (_transaction is null)
            throw new InvalidOperationException("There is no active transaction to roll back.");

        try
        {
            await _transaction.RollbackAsync();
        }
        finally
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
