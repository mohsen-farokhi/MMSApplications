using Framework.Domain;

namespace Framework.Application;

public interface IIntegrationEventFactory
{
    IntegrationEvent Create(OutboxIntegrationEvent integrationEvent);
}
