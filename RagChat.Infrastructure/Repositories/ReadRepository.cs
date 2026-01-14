using Microsoft.EntityFrameworkCore;
using RagChat.Application.Interfaces.Repositories;
using RagChat.Domain.Common;
using RagChat.Infrastructure.Persistence;
using System.Linq.Expressions;

namespace RagChat.Infrastructure.Repositories;

public class ReadRepository<TEntity, TId> : IReadRepository<TEntity, TId>
    where TEntity : class, IEntity<TId>
    where TId : notnull
{
    protected readonly RagChatDbContext _context;
    protected readonly DbSet<TEntity> _dbSet;

    public ReadRepository(RagChatDbContext context)
    {
        _context = context;
        _dbSet = context.Set<TEntity>();
    }

    public async Task<TEntity?> GetByIdAsync(TId id, bool tracking = false, CancellationToken cancellationToken = default)
    {
        var query = _dbSet.AsQueryable();
        if (!tracking) query = query.AsNoTracking();

        return await query.FirstOrDefaultAsync(e => e.Id.Equals(id), cancellationToken);
    }

    public async Task<TEntity?> GetAsync(Expression<Func<TEntity, bool>> predicate, bool tracking = false, CancellationToken cancellationToken = default)
    {
        var query = _dbSet.AsQueryable();
        if (!tracking) query = query.AsNoTracking();

        return await query.FirstOrDefaultAsync(predicate, cancellationToken);
    }

    public async Task<List<TEntity>> GetAllAsync(Expression<Func<TEntity, bool>>? predicate = null, bool tracking = false, CancellationToken cancellationToken = default)
    {
        var query = _dbSet.AsQueryable();
        if (!tracking) query = query.AsNoTracking();
        
        if (predicate != null) 
            query = query.Where(predicate);

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _dbSet.AsNoTracking().AnyAsync(predicate, cancellationToken);
    }

    public async Task<int> CountAsync(Expression<Func<TEntity, bool>>? predicate = null, CancellationToken cancellationToken = default)
    {
        var query = _dbSet.AsNoTracking();
        if (predicate != null) query = query.Where(predicate);
        
        return await query.CountAsync(cancellationToken);
    }

    public IQueryable<TEntity> Query()
    {
        return _dbSet.AsQueryable();
    }
}