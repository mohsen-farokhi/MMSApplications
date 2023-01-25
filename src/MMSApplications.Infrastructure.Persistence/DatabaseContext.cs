using Framework.Core;
using Microsoft.EntityFrameworkCore;
using MMSApplications.Domain.Model.Contract;
using MMSApplications.Infrastructure.Persistence.Mappings;

namespace MMSApplications.Infrastructure.Persistence;

public class DatabaseContext : DbContextBase<DatabaseContext>
{
    public DatabaseContext
        (DbContextOptions<DatabaseContext> options,
        IEventBus eventBus) : 
        base(options, eventBus)
    {
        //Database.EnsureCreated();
    }

    public DbSet<Contract> Contracts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly
            (typeof(ContractMapping).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}
