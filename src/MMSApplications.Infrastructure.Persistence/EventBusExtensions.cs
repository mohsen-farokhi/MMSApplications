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
            IntegrationEventMapper.Map(domainEvents);

        if (domainEvents != null)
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
