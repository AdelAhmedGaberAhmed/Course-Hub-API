using CourseHub.DataAccess.Context;
using CourseHub.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CourseHub.DataAccess.Repositories;

public class Repository<TEntity>(CourseHubDbContext context) : IRepository<TEntity> where TEntity : class
{
    protected CourseHubDbContext Context { get; } = context;

    public virtual async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default)
        => await Context.Set<TEntity>().AsNoTracking().ToListAsync(cancellationToken);

    // FindAsync returns a tracked entity, so changes to it are saved by SaveChangesAsync.
    public virtual async Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => await Context.Set<TEntity>().FindAsync([id], cancellationToken);

    public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
        => await Context.Set<TEntity>().AddAsync(entity, cancellationToken);

    public void Remove(TEntity entity) => Context.Set<TEntity>().Remove(entity);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        => Context.SaveChangesAsync(cancellationToken);
}
