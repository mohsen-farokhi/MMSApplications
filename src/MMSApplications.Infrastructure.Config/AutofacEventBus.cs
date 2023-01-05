using Autofac;
using Framework.Application;
using Framework.Core;
using Framework.Domain;

namespace MMSApplications.Infrastructure.Config;

public class AutofacEventBus : IEventBus
{
    private readonly ILifetimeScope _scope;
    public AutofacEventBus(ILifetimeScope scope)
    {
        _scope = scope;
    }

    public async Task Publish<T>(T @event) where T : IEvent
    {
        using var scope = _scope.BeginLifetimeScope();

        scope.TryResolve(out IEventHandler<T>? handler);

        if (handler != null)
            await handler.Handle(@event);
    }
}
