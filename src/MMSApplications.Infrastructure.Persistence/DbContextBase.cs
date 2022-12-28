using Framework.Domain;
using Microsoft.EntityFrameworkCore;
using MediatR;
using MMSApplications.Domain.Model.Contract.States;
using MMSApplications.Domain.Model.Contract.ValueObjects;
using Framework.Application;

namespace MMSApplications.Infrastructure.Persistence;

public abstract class DbContextBase<T> :
    DbContext, IUnitOfWork where T : DbContextBase<T>
{
    private static readonly Type[] _enumerationTypes =
    {
        typeof(Draft),
        typeof(NeedToBeCorrected),
        typeof(InitialConfirmation),
        typeof(WaitingForTheDefinition),
        typeof(Defined),
        typeof(SerialAssignment),
        typeof(Installed),
        typeof(Bank),
    };

    private readonly IMediator _mediator;
    public readonly IIntegrationEventMapper EventMapper;

    protected DbContextBase(DbContextOptions<T> options,
        IMediator mediator,
        IIntegrationEventMapper eventMapper) : base(options)
    {
        _mediator = mediator;
        EventMapper = eventMapper;
    }

    public DbSet<OutboxIntegrationEvent> OutboxIntegrationEvents { get; set; }

    public async Task<bool> CommitAsync
        (CancellationToken cancellationToken = default)
    {
        await _mediator.DispatchEventsAsync(this);
        await SaveChangesAsync(cancellationToken);

        return true;
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var enumerationEntries =
                ChangeTracker.Entries()
                .Where(current => _enumerationTypes.Contains(current.Entity.GetType()));

        foreach (var enumerationEntry in enumerationEntries)
        {
            enumerationEntry.State = EntityState.Unchanged;
        }

        return base.SaveChangesAsync(cancellationToken);
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        //modelBuilder.Ignore(typeof(AggregateRoot<>));
        //modelBuilder.Entity(typeof(AggregateRoot<>))
        //    .Ignore(propertyName: "DomainEvents");
    }
}
