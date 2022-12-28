using Framework.Application;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MMSApplications.Domain.Model.Contract;
using MMSApplications.Infrastructure.Persistence.Mappings;

namespace MMSApplications.Infrastructure.Persistence;

public class DatabaseContext : DbContextBase<DatabaseContext>
{
    public DatabaseContext
        (DbContextOptions<DatabaseContext> options,
        IMediator mediator,
        IIntegrationEventMapper eventMapper) : 
        base(options, mediator, eventMapper)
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
