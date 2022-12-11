using Autofac;
using Framework.Application;

namespace MMSApplications.Infrastructure.Config;

public class AutofacCommandBus : ICommandBus
{
    private readonly ILifetimeScope _scope;
    public AutofacCommandBus(ILifetimeScope scope)
    {
        _scope = scope;
    }

    public async Task Dispatch<T>(T command) where T : ICommand
    {
        var handler = _scope.Resolve<ICommandHandler<T>>();
        await handler.Handle(command);
    }
}
