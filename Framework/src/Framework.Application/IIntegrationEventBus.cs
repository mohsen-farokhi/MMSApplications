namespace Framework.Application
{
    public interface IIntegrationEventBus
    {
        Task Publish<T>(T @event) where T : IntegrationEvent;
    }
}