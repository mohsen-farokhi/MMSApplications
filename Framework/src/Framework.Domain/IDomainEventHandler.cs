using Framework.Core;

namespace Framework.Domain;

public interface IDomainEventHandler<T> where T : IEvent
{
    Task Handle(T @event, CancellationToken cancellationToken = default);
}
