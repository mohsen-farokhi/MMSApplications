using Framework.Domain;
using Microsoft.EntityFrameworkCore;
using MMSApplications.Domain.Model.Contract;
using MMSApplications.Domain.Model.Terminal;
using MMSApplications.Infrastructure.Persistence.Mappings;

//https://github.com/HadiAhmadiAcademy/EFCore-DDD/blob/main/07-PersistingDomainEvents/PersistingDomainEvents/Persistence/AuctionDbContext.cs
namespace MMSApplications.Infrastructure.Persistence
{
    public class DatabaseContext : DbContext
    {
        public DbSet<Contract> Contracts { get; set; }
        public DbSet<Terminal> Terminals { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("");
            base.OnConfiguring(optionsBuilder);
        }

        private void OnSavingChanges(object sender, SavingChangesEventArgs e)
        {
            var aggregateRoots = ChangeTracker.Entries()
                .Where(a => a.State != EntityState.Unchanged)
                .Select(a => a.Entity)
                .OfType<IAggregateRoot>()
                .ToList();

            //var itemsToAddIntoOutbox = OutboxItemFactory.CreateOutboxItemsFromAggregateRoots(aggregateRoots);
            //itemsToAddIntoOutbox.ForEach(a => OutboxItems.Add(a));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ContractMapping).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}
