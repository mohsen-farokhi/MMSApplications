using Framework.Domain;
using Framework.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MMSApplications.Infrastructure.Persistence;

internal sealed class Repository<T, TContext> : IRepository<T>
    where T : class, IAggregateRoot
    where TContext : DbContextBase<TContext>
{
    internal Repository(DbContextBase<TContext> dbContext)
    {
        DbSet = dbContext.Set<T>();
        Context = dbContext;
        //Context.Database.EnsureCreated();
    }

    public DbContextBase<TContext> Context { get; }

    public DbSet<T> DbSet { get; }

    public IUnitOfWork UnitOfWork => Context;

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
            Context.Attach(entity);

        if (attachedEntity.State != EntityState.Modified)
            attachedEntity.State = EntityState.Modified;
    }

    public async Task<T> FindAsync
        (long id, CancellationToken cancellationToken = default)
    {
        var result = await DbSet.FindAsync
            (new object[] { id }, cancellationToken);

        return result;
    }
}
