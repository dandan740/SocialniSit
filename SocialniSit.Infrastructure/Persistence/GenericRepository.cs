using Microsoft.EntityFrameworkCore;
using SocialniSit.Contracts.Repositories;

namespace SocialniSit.Infrastructure.Persistence;

public abstract class GenericRepository<TEntity, TKey>(PostDbContext dbContext) : IRepository<TEntity, TKey>
    where TEntity : class
    where TKey : notnull
{
    protected DbSet<TEntity> Entities => dbContext.Set<TEntity>();

    public virtual async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await Entities.AsNoTracking().ToListAsync(cancellationToken);
    }

    public virtual async Task<TEntity?> GetByIdAsync(TKey id, CancellationToken cancellationToken = default)
    {
        return await Entities.FindAsync([id], cancellationToken);
    }

    public virtual async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        await Entities.AddAsync(entity, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public virtual async Task UpdateAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        Entities.Update(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public virtual async Task DeleteAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        Entities.Remove(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
