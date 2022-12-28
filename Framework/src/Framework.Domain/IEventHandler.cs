using Framework.Core;
using MediatR;

namespace Framework.Domain
{
    public interface IEventHandler<T> where T : INotification
    {
        Task Handle(T @event);
    }
}
