using Framework.Application;
using Microsoft.EntityFrameworkCore;
using MMSApplications.Domain.Model.Contract;
using MMSApplications.Infrastructure.Persistence.Mappings;

namespace MMSApplications.Infrastructure.Persistence;

public class DatabaseContext : DbContextBase<DatabaseContext>
{
    public DatabaseContext
        (DbContextOptions<DatabaseContext> options,
        IEventBus eventBus,
        IIntegrationEventMapper eventMapper) : 
        base(options, eventBus, eventMapper)
    {
    }

    public DbSet<Contract> Contracts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly
            (typeof(ContractMapping).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}
