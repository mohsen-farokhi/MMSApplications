using Autofac;
using Framework.Application;

namespace MMSApplications.OutboxProcessor.Framework;

public class AutofacEventBus : IIntegrationEventBus
{
    private readonly ILifetimeScope _lifetimeScope;
    public AutofacEventBus(ILifetimeScope lifetimeScope)
    {
        _lifetimeScope = lifetimeScope;
    }

    public async Task Publish<T>(T eventToPublish) where T : IntegrationEvent
    {
        using var scope = _lifetimeScope.BeginLifetimeScope();

        scope.TryResolve
            (out IIntegrationEventHandler<T>? handler);

        if (handler != null)
            await handler.Handle(eventToPublish);
    }
}
