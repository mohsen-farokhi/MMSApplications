using Framework.Application;
using Framework.Core;
using Framework.Domain;
using Newtonsoft.Json;

namespace MMSApplications.Application.Contracts.IntegrationEvents;

public abstract class IntegrationEventMapper :
    IIntegrationEventMapper
{
    public IntegrationEventMapper()
    {
        Factory = new IntegrationEventFactory
            (GetType().Assembly);
    }

    public IIntegrationEventFactory Factory { get; }

    public IList<OutboxIntegrationEvent> Map
        (IEnumerable<IEvent> domainEvents)
    {
        var integrationEvents = domainEvents
            .Select(c => MapDomainEvent(c))
            .Where(c => c != null)
            .ToList();

        return integrationEvents;
    }

    private OutboxIntegrationEvent MapDomainEvent
        (IEvent domainEvent)
    {
        var json =
            JsonConvert.SerializeObject(domainEvent);

        return
            new OutboxIntegrationEvent
            (domainEvent.EventId, domainEvent.GetType().Name, json);
    }
}
