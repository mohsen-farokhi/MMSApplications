using Framework.Core;
using Newtonsoft.Json;

namespace Framework.Persistence;

public static class OutboxItemMapper
{
    public static IList<OutboxItem> Map
        (IEnumerable<IEvent> domainEvents)
    {
        var integrationEvents = domainEvents
            .Select(c => MapDomainEvent(c))
            .Where(c => c != null)
            .ToList();

        return integrationEvents;
    }

    private static OutboxItem MapDomainEvent
        (IEvent domainEvent)
    {
        var json =
            JsonConvert.SerializeObject(domainEvent);

        return
            new OutboxItem
            (domainEvent.EventId, domainEvent.GetType().Name, json);
    }
}
