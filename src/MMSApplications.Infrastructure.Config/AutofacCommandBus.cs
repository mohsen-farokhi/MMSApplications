using Autofac;
using FluentResults;
using Framework.Application;

namespace MMSApplications.Infrastructure.Config;

public class AutofacCommandBus : ICommandBus
{
    private readonly ILifetimeScope _scope;
    public AutofacCommandBus(ILifetimeScope scope)
    {
        _scope = scope;
    }

    public async Task<Result> Dispatch<T>(T command) where T : ICommand
    {
        using var scope = _scope.BeginLifetimeScope();
        var handler = scope.Resolve<ICommandHandler<T>>();

        return await handler.Handle(command);
    }

    public async Task<Result<TValue>> Dispatch<TCommand, TValue>
        (TCommand command) where TCommand : ICommand<TValue>
    {
        using var scope = _scope.BeginLifetimeScope();
        var handler = scope.Resolve<ICommandHandler<TCommand, TValue>>();

        return await handler.Handle(command);
    }
}
