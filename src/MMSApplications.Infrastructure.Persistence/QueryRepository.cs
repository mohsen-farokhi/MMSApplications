using Framework.Domain;
using Microsoft.EntityFrameworkCore;

namespace MMSApplications.Infrastructure.Persistence;

internal sealed class QueryRepository<TEntity>
    where TEntity : class, IEntity
{
    public QueryRepository(QueryDatabaseContext queryDatabaseContext)
    {
        DbSet = queryDatabaseContext.Set<TEntity>();
        DatabaseContext = queryDatabaseContext;
    }

    public DbSet<TEntity> DbSet { get; }

    public QueryDatabaseContext DatabaseContext { get; }
}
