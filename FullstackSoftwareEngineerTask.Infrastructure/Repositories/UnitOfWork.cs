using FullstackSoftwareEngineerTask.Domain.Entities;
using FullstackSoftwareEngineerTask.Domain.IRepositories;
using FullstackSoftwareEngineerTask.Infrastructure.Persistence;
using FullstackSoftwareEngineerTask.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore.Storage;

namespace FullstackSoftwareEngineerTask.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly DBContext _context;
    private readonly Dictionary<Type, object> _repositories = [];
    private IDbContextTransaction? _transaction;

    public UnitOfWork(DBContext context)
    {
        _context = context;
        Artist = new ArtistRepository(context);
        Track = new TrackRepository(context);
        Dsp = new DspRepository(context);
        TrackDistribution = new TrackDistributionRepository(context);
        _repositories[typeof(Artist)] = Artist;
        _repositories[typeof(Track)] = Track;
        _repositories[typeof(Dsp)] = Dsp;
        _repositories[typeof(TrackDistribution)] = TrackDistribution;
    }

    public IArtistRepository Artist { get; }
    public ITrackRepository Track { get; }
    public IDspRepository Dsp { get; }
    public ITrackDistributionRepository TrackDistribution { get; }
    public bool HasActiveTransaction => _transaction is not null;

    public IGenericRepository<TEntity> Repository<TEntity>() where TEntity : class
    {
        if (!_repositories.TryGetValue(typeof(TEntity), out var repository))
            _repositories[typeof(TEntity)] = repository = new Repository<TEntity>(_context);
        return (IGenericRepository<TEntity>)repository;
    }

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
