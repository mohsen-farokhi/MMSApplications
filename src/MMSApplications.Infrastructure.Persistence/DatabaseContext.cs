using Framework.Domain;
using Microsoft.EntityFrameworkCore;
using MMSApplications.Domain;
using MMSApplications.Domain.Model.Contract;
using MMSApplications.Domain.Model.Terminal;
using MMSApplications.Infrastructure.Persistence.Mappings;

//https://github.com/HadiAhmadiAcademy/EFCore-DDD/blob/main/07-PersistingDomainEvents/PersistingDomainEvents/Persistence/AuctionDbContext.cs
namespace MMSApplications.Infrastructure.Persistence
{
    public class DatabaseContext : DbContext
    {
        public DbSet<Contract> Contracts { get; set; }

        public DbSet<IntegrationEventOutbox> IntegrationEventOutboxes { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("");
            base.OnConfiguring(optionsBuilder);
        }

        public override async Task<int> SaveChangesAsync
            (CancellationToken cancellationToken = default)
        {
            await using var transaction = await base.Database.BeginTransactionAsync(cancellationToken);

            var affectedRows =
                await base.SaveChangesAsync(cancellationToken: cancellationToken);

            if (affectedRows > 0)
            {
                var aggregateRoot =
                    ChangeTracker.Entries()
                        .Where(current => current.Entity is IAggregateRoot)
                        .Select(current => current.Entity as IAggregateRoot)
                        .First();

                foreach (var domainEvent in aggregateRoot.GetChanges())
                {
                    var data =
                        System.Text.Json.JsonSerializer.Serialize((dynamic)domainEvent);

                    var type = domainEvent.GetType().Name;

                    IntegrationEventOutboxes.Add
                        (new IntegrationEventOutbox(domainEvent.EventId, type, data));
                }

                await base.SaveChangesAsync(cancellationToken);

                aggregateRoot.ClearChanges();
            }

            await transaction.CommitAsync(cancellationToken);

            return affectedRows;
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ContractMapping).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}
