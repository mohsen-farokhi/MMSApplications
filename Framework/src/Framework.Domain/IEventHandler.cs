using Framework.Core;

namespace Framework.Domain
{
    public interface IEventHandler<T> where T : IEvent
    {
        Task Handle(T @event);
    }
}
