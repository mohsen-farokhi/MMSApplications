using Framework.Core;
using Framework.Domain;
using Framework.Persistence;

namespace MMSApplications.Infrastructure.Persistence;

public static class EventBusExtensions
{
    public static async Task DispatchEventsAsync<T>
        (this IEventBus eventBus, DbContextBase<T> context)
        where T : DbContextBase<T>
    {
        var aggregateRoots = context.ChangeTracker
            .Entries<IAggregateRoot>()
            .Where(c => c.Entity.UncommittedEvents() != null &&
                        c.Entity.UncommittedEvents().Any())
            .Select(c => c.Entity)
            .ToList();

        var domainEvents = aggregateRoots
            .SelectMany(c => c.UncommittedEvents())
            .ToList();

        await eventBus.DispatchDomainEventsAsync(domainEvents, context);

        ClearDomainEvents(aggregateRoots);
    }

    private static async Task DispatchDomainEventsAsync<T>
        (this IEventBus eventBus, IList<IEvent> domainEvents, 
        DbContextBase<T> context) where T : DbContextBase<T>
    {
        foreach (var domainEvent in domainEvents)
            await eventBus.Publish((dynamic)domainEvent);

        var integrationEvents =
            OutboxItemMapper.Map(domainEvents);

        if (domainEvents != null)
            await context.OutboxItems.AddRangeAsync
                (integrationEvents);
    }

    private static void ClearDomainEvents
        (IList<IAggregateRoot> aggregateRoots)
    {
        foreach (var aggregate in aggregateRoots)
            aggregate.ClearDomainEvents();
    }
}
