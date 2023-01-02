using Framework.Application;
using Framework.Core;
using Framework.Domain;
using Newtonsoft.Json;

namespace MMSApplications.Application.Services;

public abstract class IntegrationEventMapper :
    IIntegrationEventMapper
{
    public IntegrationEventMapper()
    {
        Factory = new IntegrationEventFactory
            (this.GetType().Assembly);
    }

    public IIntegrationEventFactory Factory { get; }

    public IList<OutboxIntegrationEvent> Map
        (IEnumerable<IEvent> domainEvents)
    {
        var integrationEvents = domainEvents
            .Select(c => MapDomainEvent(c))
            .Where(c => c != null)
            .ToList();

        return integrationEvents.Select
            (c => MapIntegrationEvent(c)).ToList();
    }

    protected abstract IntegrationEvent MapDomainEvent<T>
        (T domainEvent) where T : IEvent;

    private OutboxIntegrationEvent MapIntegrationEvent
        (IntegrationEvent integrationEvent)
    {
        var json =
            JsonConvert.SerializeObject(integrationEvent);

        return
            new OutboxIntegrationEvent
            (integrationEvent.GetType().Name, json);
    }
}
