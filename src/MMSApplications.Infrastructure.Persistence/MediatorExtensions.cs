using Framework.Domain;
using MediatR;

namespace MMSApplications.Infrastructure.Persistence;

public static class MediatorExtensions
{
    public static async Task DispatchEventsAsync<T>
        (this IMediator mediator, DbContextBase<T> context) where T : DbContextBase<T>
    {
        var aggregateRoots = context.ChangeTracker
            .Entries<IAggregateRoot>()
            .Where(c => c.Entity.GetDomainEvents() != null &&
                        c.Entity.GetDomainEvents().Any())
            .Select(c => c.Entity)
            .ToList();

        var domainEvents = aggregateRoots
            .SelectMany(c => c.GetDomainEvents())
            .ToList();

        await mediator.DispatchDomainEventsAsync(domainEvents);
        await DispatchIntegrationEventsAsync(domainEvents, context);

        ClearDomainEvents(aggregateRoots);
    }

    private static async Task DispatchDomainEventsAsync
        (this IMediator mediator, List<DomainEvent> domainEvents)
    {
        foreach (var domainEvent in domainEvents)
        {
            await mediator.Publish(domainEvent);
        }
    }

    private static async Task DispatchIntegrationEventsAsync<T>
        (IEnumerable<DomainEvent> domainEvents, DbContextBase<T> context) where T : DbContextBase<T>
    {
        var integrationEvents = context.EventMapper.Map(domainEvents);
        if (integrationEvents != null)
        {
            await context.OutboxIntegrationEvents.AddRangeAsync
                (integrationEvents);
        }
    }

    private static void ClearDomainEvents
        (List<IAggregateRoot> aggregateRoots)
    {
        aggregateRoots.ForEach
            (aggregate => aggregate.ClearDomainEvents());
    }
}
