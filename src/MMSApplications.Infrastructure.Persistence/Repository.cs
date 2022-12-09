using Framework.Domain;
using Microsoft.EntityFrameworkCore;

namespace MMSApplications.Infrastructure.Persistence;

internal sealed class Repository<T> where T : class, IAggregateRoot
{
    internal Repository(DatabaseContext databaseContext)
    {
        DbSet = databaseContext.Set<T>();
        DatabaseContext = databaseContext;
    }

    public DbSet<T> DbSet { get; }
    public DatabaseContext DatabaseContext { get; }

    public async Task<T> AddAsync
        (T entity, CancellationToken cancellationToken = default)
    {
        if (entity == null)
            throw new ArgumentNullException(paramName: nameof(entity));

        var result =
            await DbSet.AddAsync(entity, cancellationToken);

        return result.Entity;
    }

    public async Task AddRangeAsync
        (IEnumerable<T> entities, CancellationToken cancellationToken = default)
    {
        if (entities == null)
            throw new ArgumentNullException(paramName: nameof(entities));

        await DbSet.AddRangeAsync
            (entities, cancellationToken);
    }

    public void Update(T entity)
    {
        var attachedEntity =
            DatabaseContext.Attach(entity);

        if (attachedEntity.State != EntityState.Modified)
            attachedEntity.State = EntityState.Modified;
    }

    public async Task<IEnumerable<T>> SelectAsync
        (System.Linq.Expressions.Expression<Func<T, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        var result = await DbSet
            .Where(predicate)
            .ToListAsync(cancellationToken);

        return result;
    }

    public async Task<T> FindAsync
        (long id, CancellationToken cancellationToken = default)
    {
        var result = await DbSet
            .FindAsync(new object[] { id }, cancellationToken);

        return result;
    }

    public async Task<int> SaveAsync
        (CancellationToken cancellationToken = default)
    {
        var result =
            await DatabaseContext.SaveChangesAsync(cancellationToken);

        return result;
    }
}
