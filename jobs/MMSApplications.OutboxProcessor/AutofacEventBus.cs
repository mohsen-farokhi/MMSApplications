using Autofac;
using Framework.Core;
using System.Collections.Generic;

namespace MMSApplications.OutboxProcessor;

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
            (out IEnumerable<IIntegrationEventHandler<T>>? handlers);

        if (handlers != null)
            foreach (var item in handlers)
                await item.Handle(eventToPublish);
    }
}
