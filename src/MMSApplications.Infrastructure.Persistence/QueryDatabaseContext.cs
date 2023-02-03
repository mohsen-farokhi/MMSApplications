using Microsoft.EntityFrameworkCore;
using MMSApplications.Domain.Model.Contract;
using System.Reflection;

namespace MMSApplications.Infrastructure.Persistence;

public class QueryDatabaseContext : DbContext
{
    public QueryDatabaseContext
            (DbContextOptions<QueryDatabaseContext> options) : base(options)
    {
    }

    public DbSet<Contract> Contracts { get; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly
              (Assembly.GetExecutingAssembly());

        #region QueryFilters
        #endregion
    }

    public override int SaveChanges()
    {
        throw new Exception("Connot save via query dbContext");
    }

    public override Task<int> SaveChangesAsync
        (CancellationToken cancellationToken = default)
    {
        throw new Exception("Connot save via query dbContext");
    }
}