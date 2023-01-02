using Framework.Core;
using Framework.Domain;

namespace Framework.Application
{
    public interface IEventHandler<T> where T : IEvent
    {
        Task Handle(T @event, CancellationToken cancellationToken = default);
    }
}
