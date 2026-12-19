using CourseHub.DataAccess.Context;
using CourseHub.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CourseHub.DataAccess.Repositories;

public class Repository<TEntity>(
    CourseHubDbContext context,
    ILogger logger) : IRepository<TEntity> where TEntity : class
{
    protected CourseHubDbContext Context { get; } = context;
    protected ILogger Logger { get; } = logger;

    public virtual async Task<IReadOnlyList<TEntity>> GetAllAsync(short PageNumber = 1, short PageSize =10 ,CancellationToken cancellationToken = default)
    {
        try
        {
            return await Context.Set<TEntity>().AsNoTracking().Skip((PageNumber-1)*PageSize).Take(PageSize).ToListAsync(cancellationToken);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception exception)
        {
            Logger.LogError(exception, "Failed to query all {EntityType} records", typeof(TEntity).Name);
            throw;
        }
    }

    // FindAsync returns a tracked entity, so changes to it are saved by SaveChangesAsync.
    public virtual async Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            return await Context.Set<TEntity>().FindAsync([id], cancellationToken);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception exception)
        {
            Logger.LogError(exception, "Failed to query {EntityType} with ID {EntityId}", typeof(TEntity).Name, id);
            throw;
        }
    }

    public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        try
        {
            await Context.Set<TEntity>().AddAsync(entity, cancellationToken);
        }
        catch (Exception exception)
        {
            Logger.LogError(exception, "Failed to track a new {EntityType} record", typeof(TEntity).Name);
            throw;
        }
    }

    public void Remove(TEntity entity) => Context.Set<TEntity>().Remove(entity);

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await Context.SaveChangesAsync(cancellationToken);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (DbUpdateException exception)
        {
            Logger.LogError(exception, "Database update failed for {EntityType}", typeof(TEntity).Name);
            throw;
        }
        catch (Exception exception)
        {
            Logger.LogError(exception, "Unexpected database persistence failure for {EntityType}", typeof(TEntity).Name);
            throw;
        }
    }
}
