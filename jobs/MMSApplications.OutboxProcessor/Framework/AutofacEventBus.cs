using Autofac;
using Framework.Application;
using Framework.Core;
using Framework.Domain;

namespace MMSApplications.OutboxProcessor.Framework;

public class AutofacEventBus : IEventBus
{
    private readonly ILifetimeScope _lifetimeScope;
    public AutofacEventBus(ILifetimeScope lifetimeScope)
    {
        _lifetimeScope = lifetimeScope;
    }

    public async Task Publish<T>(T eventToPublish) where T : IEvent
    {
        using var scope = _lifetimeScope.BeginLifetimeScope();

        scope.TryResolve
            (out IDomainEventHandler<T>? handler);

        if (handler != null)
            await handler.Handle(eventToPublish);
    }
}
