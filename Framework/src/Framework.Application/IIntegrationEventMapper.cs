using Framework.Domain;

namespace Framework.Application;

public interface IIntegrationEventMapper
{
    public IIntegrationEventFactory Factory { get; }
    IList<OutboxIntegrationEvent> Map(IEnumerable<DomainEvent> domainEvents);
}
