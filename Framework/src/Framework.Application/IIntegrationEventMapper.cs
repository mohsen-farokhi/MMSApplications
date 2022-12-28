using Framework.Domain;

namespace Framework.Application;

public interface IIntegrationEventMapper
{
    public IIntegrationEventFactory Factory { get; }
    List<OutboxIntegrationEvent> Map(IEnumerable<DomainEvent> domainEvents);
}
