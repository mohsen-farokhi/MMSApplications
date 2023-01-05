using Framework.Core;
using Framework.Domain;
using Newtonsoft.Json;

namespace Framework.Application;

public static class IntegrationEventMapper
{
    public static IList<OutboxIntegrationEvent> Map
        (IEnumerable<IEvent> domainEvents)
    {
        var integrationEvents = domainEvents
            .Select(c => MapDomainEvent(c))
            .Where(c => c != null)
            .ToList();

        return integrationEvents;
    }

    private static OutboxIntegrationEvent MapDomainEvent
        (IEvent domainEvent)
    {
        var json =
            JsonConvert.SerializeObject(domainEvent);

        return
            new OutboxIntegrationEvent
            (domainEvent.EventId, domainEvent.GetType().Name, json);
    }
}
