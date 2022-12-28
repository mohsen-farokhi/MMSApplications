using Framework.Domain;
using MediatR;

namespace Framework.Application;

public interface IDomainEventHandler<T> where T : DomainEvent
{
    Task Handle(T @event);
}

public abstract class DomainEventHandler<T> : 
    IDomainEventHandler<T>, INotificationHandler<T> where T : DomainEvent
{
    public async Task Handle
        (T notification, CancellationToken cancellationToken)
    {
        await Handle(notification);
    }

    public abstract Task Handle(T @event);
}
