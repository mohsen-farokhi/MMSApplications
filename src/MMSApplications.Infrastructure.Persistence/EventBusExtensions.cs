using Framework.Application;
using Framework.Core;
using Framework.Domain;

namespace MMSApplications.Infrastructure.Persistence;

public static class EventBusExtensions
{
    public static async Task DispatchEventsAsync<T>
        (this IEventBus eventBus, DbContextBase<T> context) 
        where T : DbContextBase<T>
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

        await eventBus.DispatchDomainEventsAsync(domainEvents);
        await DispatchIntegrationEventsAsync(domainEvents, context);

        ClearDomainEvents(aggregateRoots);
    }

    private static async Task DispatchDomainEventsAsync
        (this IEventBus eventBus, IList<IEvent> domainEvents)
    {
        foreach (var domainEvent in domainEvents)
            await eventBus.Publish((dynamic)domainEvent);
    }

    private static async Task DispatchIntegrationEventsAsync<T>
        (IEnumerable<IEvent> domainEvents, 
        DbContextBase<T> context) where T : DbContextBase<T>
    {
        var integrationEvents = 
            context.EventMapper.Map(domainEvents);

        if (integrationEvents != null)
            await context.OutboxIntegrationEvents.AddRangeAsync
                (integrationEvents);
    }

    private static void ClearDomainEvents
        (IList<IAggregateRoot> aggregateRoots)
    {
        foreach (var aggregate in aggregateRoots)
            aggregate.ClearDomainEvents();
    }
}
